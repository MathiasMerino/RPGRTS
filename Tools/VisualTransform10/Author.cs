// Unity CLI script run, outside Assets. Never auto-runs on import or game startup.
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.AI.Navigation;
using Aethernia;
using Object=UnityEngine.Object;

public static class VisualTransform10
{
    public const string Source="Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity";
    public const string ScenePath="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity";
    public const string Root="Assets/Art/Environments/Aethernia/PictorialSlice10";
    const string Old="Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/";
    const string Nature="Assets/Art/Environments/Aethernia/VisualIntegration07/Prefabs/";
    const string Evidence="Logs/VisualTransform10";
    static readonly Vector3 Focus=new Vector3(-18,0,-5);
    static Terrain ground;
    static TerrainData prior;
    static readonly Dictionary<string,GameObject> pieces=new Dictionary<string,GameObject>();
    static readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
    static readonly Dictionary<Material,Material> foliage=new Dictionary<Material,Material>();
    static GameObject sector;
    static string Hash(string path)
    {using(var s=File.OpenRead(path))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant();}
    static void Check(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
    static void Workspace()
    {
        Check(Application.dataPath.Replace('\\','/')=="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets","Wrong Unity project");
        Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode without discarding your session before authoring");
        for(int i=0;i<SceneManager.sceneCount;i++)Check(!SceneManager.GetSceneAt(i).isDirty,"Unsaved scene; save your changes before running this author");
    }
    static T[] InScene<T>()where T:Component
    {return SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();}
    static void Folder(string path)
    {if(AssetDatabase.IsValidFolder(path))return;var parent=path.Substring(0,path.LastIndexOf('/'));Folder(parent);AssetDatabase.CreateFolder(parent,path.Substring(path.LastIndexOf('/')+1));}
    public static object CreateBaseline()
    {
        Workspace();Check(!File.Exists(ScenePath),"Validation scene already exists; do not regenerate");
        Directory.CreateDirectory(Evidence);
        var backup=Path.GetFullPath("../LocalBackups/VisualTransform10-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);
        foreach(var p in new[]{Source,Source+".meta"})
            File.Copy(p,Path.Combine(backup,Path.GetFileName(p)),false);
        File.WriteAllText(Evidence+"/source-sha256.txt",Hash(Source));
        Check(AssetDatabase.CopyAsset(Source,ScenePath),"Copy of campaign scene failed");
        EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
        // Scene gets the complete existing RPG/RTS controllers; only a local art sector will change.
        return new{scene=ScenePath,stage="BASELINE_COPY",sourceUnchanged=Hash(Source)==File.ReadAllText(Evidence+"/source-sha256.txt")};
    }
    static Material Material(string id,Color color)
    {
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="VT10 "+id,enableInstancing=true};
        m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.08f);
        var donor=AssetDatabase.FindAssets("t:Material",new[]{"Assets/06_Environment/ArtEnv01"})
            .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>)
            .FirstOrDefault(x=>x!=null&&x.name.ToLowerInvariant().Contains(id=="stone"?"stone":id=="wood"?"wood":"__no_donor__"));
        if(donor!=null&&donor.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",donor.GetTexture("_BaseMap"));
        AssetDatabase.CreateAsset(m,Root+"/Materials/"+id+".mat");materials[id]=m;return m;
    }
    static void ImportModules()
    {
        var staged=Path.GetFullPath("../Tools/VisualTransform10/Staging/Models");
        foreach(var file in Directory.GetFiles(staged))
        {var dest=Root+"/Models/"+Path.GetFileName(file);Check(!File.Exists(dest),"Staged destination exists");File.Copy(file,dest,false);}
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Material("stone",new Color(.61f,.58f,.46f));Material("wood",new Color(.48f,.31f,.15f));
        Material("soil",new Color(.32f,.23f,.13f));Material("crop",new Color(.24f,.43f,.10f));
        Material("crop_light",new Color(.40f,.59f,.17f));Material("water",new Color(.16f,.32f,.29f));
        foreach(var name in new[]{"RetainingWall_2m","TimberFootbridge_3m","PathBorder_1m","LeafCrop_45cm","RaisedCropBed_4x3m"})
        {
            var path=Root+"/Models/"+name+".obj";var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.globalScale=1;importer.importAnimation=false;importer.SaveAndReimport();
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(path);Check(source!=null,"Missing imported model "+name);
            var instance=Object.Instantiate(source);instance.name=name;
            foreach(var r in instance.GetComponentsInChildren<Renderer>(true))
            {r.sharedMaterials=r.sharedMaterials.Select(m=>m!=null&&materials.ContainsKey(m.name)?materials[m.name]:materials[name.StartsWith("Leaf")?"crop":name.StartsWith("Raised")?"soil":name.StartsWith("Timber")?"wood":"stone"]).ToArray();}
            if(name.StartsWith("Retaining")||name.StartsWith("Timber"))
                foreach(var f in instance.GetComponentsInChildren<MeshFilter>())f.gameObject.AddComponent<MeshCollider>().sharedMesh=f.sharedMesh;
            pieces[name]=PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/"+name+".prefab");Object.DestroyImmediate(instance);
        }
    }
    static float OldHeight(float x,float z)
    {var p=ground.transform.position;return p.y+prior.GetInterpolatedHeight((x-p.x)/prior.size.x,(z-p.z)/prior.size.z);}
    static float Height(float x,float z)=>ground.SampleHeight(new Vector3(x,0,z))+ground.transform.position.y;
    static float Smooth(float v)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(v));
    static bool Inside(float x,float z)=>x>=-30&&x<=-2&&z>=-19&&z<=9;
    static void TerrainCopy()
    {
        ground=InScene<Terrain>().First(t=>t.gameObject.activeInHierarchy&&t.transform.position.x<=Focus.x&&t.transform.position.z<=Focus.z&&
            t.transform.position.x+t.terrainData.size.x>Focus.x&&t.transform.position.z+t.terrainData.size.z>Focus.z);
        prior=ground.terrainData;
        var copy=Object.Instantiate(prior);copy.name="VT10 local terraces, original routes retained";
        // Create first: avoids resetting painted terrain data when registering the asset later.
        AssetDatabase.CreateAsset(copy,Root+"/Terrain/SectorTerrain.asset");
        ground.terrainData=copy;ground.GetComponent<TerrainCollider>().terrainData=copy;
        var n=copy.heightmapResolution;var heights=copy.GetHeights(0,0,n,n);var origin=ground.transform.position;
        for(int z=0;z<n;z++)for(int x=0;x<n;x++)
        {
            var wx=origin.x+x*copy.size.x/(n-1);var wz=origin.z+z*copy.size.z/(n-1);if(!Inside(wx,wz))continue;
            var west=Smooth((-wx-19)/2);var entry=Smooth((wz+7)/4);var north=Smooth((8-wz)/2);
            var plateau=.90f*west*entry*north;
            var hill=.55f*Smooth((-wx-25)/3)*Smooth((wz+15)/3)*Smooth((9-wz)/3);
            var ditch=.44f*Smooth((-wx-19.5f)/1.5f)*Smooth((wx+29)/1.5f)*Mathf.Exp(-Mathf.Pow((wz+9)/.52f,2));
            heights[z,x]=Mathf.Clamp01(heights[z,x]+(plateau+hill-ditch)/copy.size.y);
        }
        copy.SetHeights(0,0,heights);
        var layers=copy.terrainLayers;
        for(int i=0;i<layers.Length;i++)
        {var clone=Object.Instantiate(layers[i]);clone.name="VT10 "+layers[i].name;AssetDatabase.CreateAsset(clone,Root+"/Terrain/Layer"+i+".terrainlayer");layers[i]=clone;}
        copy.terrainLayers=layers;
        var alpha=copy.GetAlphamaps(0,0,copy.alphamapWidth,copy.alphamapHeight);
        int soil=Math.Min(1,copy.alphamapLayers-1);
        for(int z=0;z<copy.alphamapHeight;z++)for(int x=0;x<copy.alphamapWidth;x++)
        {
            var wx=origin.x+x*copy.size.x/(copy.alphamapWidth-1);var wz=origin.z+z*copy.size.z/(copy.alphamapHeight-1);if(!Inside(wx,wz))continue;
            float path=Distance(new Vector2(wx,wz),new Vector2(-11,-12),new Vector2(-23,-12));
            path=Mathf.Min(path,Distance(new Vector2(wx,wz),new Vector2(-23,-12),new Vector2(-23,2)));
            var border=1.03f+.12f*Mathf.Sin(wx*1.3f+wz*.7f);var weight=1-Smooth((path-border)/.55f);
            for(int l=0;l<copy.alphamapLayers;l++)alpha[z,x,l]*=1-weight;
            alpha[z,x,soil]+=weight;
        }
        copy.SetAlphamaps(0,0,alpha);
    }
    static float Distance(Vector2 p,Vector2 a,Vector2 b){var v=b-a;return Vector2.Distance(p,a+v*Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude));}
    static GameObject Put(GameObject prefab,float x,float z,float yaw=0,float scale=1,float? y=null)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(sector.transform,false);go.transform.position=new Vector3(x,y??Height(x,z),z);go.transform.rotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=Vector3.one*scale;
        return go;
    }
    static GameObject Existing(string id)=>AssetDatabase.LoadAssetAtPath<GameObject>(Old+id+".prefab");
    static void Dressing()
    {
        foreach(var point in new[]{new Vector2(-23.7f,1.2f),new Vector2(-23.7f,5.1f)})
        {
            Put(pieces["RaisedCropBed_4x3m"],point.x,point.y);
            for(int row=0;row<4;row++)for(int column=0;column<7;column++)
            {var x=point.x-1.5f+column*.5f;var z=point.y-1+row*.65f;Put(pieces["LeafCrop_45cm"],x,z,(row*29+column*47)%360,.90f+(column%3)*.07f,y:Height(x,z)+.10f);}
        }
        for(int i=0;i<5;i++)Put(pieces["RetainingWall_2m"],-19.7f,-2+i*2,90,y:OldHeight(-19.7f,-2+i*2));
        Put(pieces["TimberFootbridge_3m"],-23,-9,y:OldHeight(-23,-9)+.015f);
        // Deliberate forest masses, not random scattering. Keep the house footprint and access open.
        var trees=new[]{new Vector2(-28,-15),new Vector2(-26,-17),new Vector2(-29,-10),new Vector2(-28,-5),
            new Vector2(-28,0),new Vector2(-27,6),new Vector2(-24,8),new Vector2(-20,8),new Vector2(-30,8),new Vector2(-8,-18)};
        for(int i=0;i<trees.Length;i++)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Nature+(i%3==0?"tree03":"tree01")+".prefab");Check(prefab!=null,"Native tree absent");
            var go=Put(prefab,trees[i].x,trees[i].y,i*37);
            var renderers=go.GetComponentsInChildren<Renderer>();var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);
            go.transform.localScale*=((i%3==0?5.5f:7f)/Mathf.Max(.1f,b.size.y));
            b=go.GetComponentsInChildren<Renderer>()[0].bounds;foreach(var r in go.GetComponentsInChildren<Renderer>())b.Encapsulate(r.bounds);
            go.transform.position+=Vector3.up*(Height(trees[i].x,trees[i].y)-b.min.y);
            foreach(var r in go.GetComponentsInChildren<Renderer>())
                r.sharedMaterials=r.sharedMaterials.Select(m=>{
                    if(!foliage.TryGetValue(m,out var replacement))
                    {
                        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m,out string guid,out long local);
                        replacement=new Material(m){name="VT10 foliage "+m.name,enableInstancing=true};
                        if(replacement.HasProperty("_BaseColor"))replacement.SetColor("_BaseColor",new Color(.92f,1f,.80f));
                        AssetDatabase.CreateAsset(replacement,Root+"/Materials/Foliage_"+guid+"_"+local+".mat");foliage[m]=replacement;
                    }return replacement;
                }).ToArray();
        }
        var props=new[]{("barrel",-17.7f,-11.2f,0f),("logpile",-18.3f,-5f,90f),("wheelbarrow",-21f,-3.4f,30f),("fence",-22f,7f,0f)};
        foreach(var p in props){var asset=Existing(p.Item1);if(asset!=null)Put(asset,p.Item2,p.Item3,p.Item4);}
        var bushes=new[]{new Vector2(-27,-13),new Vector2(-25,-16),new Vector2(-28,2),new Vector2(-27,5),new Vector2(-19.5f,7),new Vector2(-7,-17)};
        foreach(var p in bushes)
        {var bush=AssetDatabase.LoadAssetAtPath<GameObject>(Nature+"bush01.prefab");if(bush!=null)Put(bush,p.x,p.y);}
        for(int i=0;i<22;i++)
        {var p=new Vector2(-28+(i%3)*.65f,-14+(i/3)*2.6f);var item=Existing(i%3==0?"fern":i%3==1?"grass":"flower");if(item!=null)Put(item,p.x,p.y,i*41,.8f);}
    }
    static void Navigation()
    {
        int index=0;
        foreach(var surface in InScene<NavMeshSurface>().Where(s=>s.enabled&&s.gameObject.activeInHierarchy))
        {
            surface.BuildNavMesh();
            if(surface.navMeshData!=null)
            {Check(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(surface.navMeshData)),"Bake must create new data, never overwrite a shared source");AssetDatabase.CreateAsset(surface.navMeshData,Root+"/Navigation/Surface"+index+++".asset");}
        }
        Check(index>0,"No navigation surface rebuilt");
    }
    public static object Apply()
    {
        Workspace();Check(SceneManager.GetActiveScene().path==ScenePath,"Open the validation copy first");
        Check(Hash(Source)==File.ReadAllText(Evidence+"/source-sha256.txt"),"Source campaign changed; review before authoring");
        Check(!AssetDatabase.IsValidFolder(Root),"Resources already exist; do not repeat authoring");
        foreach(var name in new[]{"Models","Materials","Prefabs","Terrain","Navigation"})Folder(Root+"/"+name);
        ImportModules();sector=new GameObject("VT10 | authored 28 x 28 m | west cottage and farm");TerrainCopy();Dressing();
        foreach(var light in InScene<Light>().Where(l=>l.type==LightType.Directional))
        {light.transform.rotation=Quaternion.Euler(47,-32,0);light.color=new Color(1,.91f,.76f);light.intensity=1.25f;light.shadows=LightShadows.Soft;}
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.64f,.72f,.79f);RenderSettings.ambientEquatorColor=new Color(.40f,.46f,.34f);RenderSettings.ambientGroundColor=new Color(.23f,.24f,.18f);
        RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.56f,.62f,.49f);RenderSettings.fogStartDistance=45;RenderSettings.fogEndDistance=130;
        Navigation();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Check(Hash(Source)==File.ReadAllText(Evidence+"/source-sha256.txt"),"Original scene altered");
        return new{scene=ScenePath,sectorMetres=28,newModels=5,sourceUnchanged=true,playModeVerified=false};
    }
    public static Task<object> ProbeBefore()=>Probe("before");
    public static Task<object> ProbeAfter()=>Probe("after");
    public static async Task<object> Probe(string label)
    {
        Check(Application.isPlaying,"Start Play Mode first");Check(SceneManager.GetActiveScene().path==ScenePath,"Wrong scene");
        Check(label=="before"||label=="after","Bad evidence label");Directory.CreateDirectory(Evidence);
        var f=Object.FindAnyObjectByType<DemoFlow>();Check(f!=null,"Existing gameplay root missing");
        f.SlotPath=Path.GetFullPath(Evidence+"/"+label+"-qa.json");f.Director.SavePathOverride=f.SlotPath;
        Check(f.StartNew("Sector pictórico","warrior","human"),"New isolated QA game failed");f.CompleteIntro();
        var at=new Vector3(-12,0,-12);Check(NavMesh.SamplePosition(at,out var nav,3,NavMesh.AllAreas),"Walkable entry absent");Check(f.Director.Hero.Warp(nav.position),"Hero warp failed");
        var initial=Time.frameCount;var frameDeadline=Time.realtimeSinceStartup+15;while(Time.frameCount<initial+10&&Time.realtimeSinceStartup<frameDeadline)await Task.Delay(50);Check(Time.frameCount>=initial+10,"Game frames are not advancing");
        f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(Vector3.zero);f.CameraRig.SetZoom(10.5f);f.CameraRig.FocusOn(Focus);await Task.Delay(700);
        bool arrival=false;
        IEnumerator Arrival(){yield return DemoPlayerCapture.Save(Evidence+"/"+label+"-arrival.png",1920,1080);arrival=true;}
        f.StartCoroutine(Arrival());var arrivalEnd=Time.realtimeSinceStartup+20;while(!arrival&&Time.realtimeSinceStartup<arrivalEnd)await Task.Delay(100);Check(arrival,"Arrival capture missing");
        var route=label=="after"?new[]{new Vector3(-23,0,-12),new Vector3(-23,0,-6),new Vector3(-23,1,2),at}:new[]{new Vector3(-11,0,-12),at};
        foreach(var p in route)
        {
            Check(NavMesh.SamplePosition(p,out var target,2,NavMesh.AllAreas),"No NavMesh at route checkpoint");
            Check(f.Director.Hero.TryMoveTo(target.position),"Walking rejected");
            var deadline=Time.realtimeSinceStartup+20;
            while(Vector3.Distance(f.Director.Hero.transform.position,target.position)>.7f&&Time.realtimeSinceStartup<deadline)await Task.Delay(100);
            Check(Vector3.Distance(f.Director.Hero.transform.position,target.position)<.8f,"Hero did not reach route checkpoint");
        }
        f.Session.Paused=true;await Task.Delay(200);
        bool captured=false;
        IEnumerator Save(){yield return DemoPlayerCapture.Save(Evidence+"/"+label+"-1920.png",1920,1080);captured=true;}
        f.StartCoroutine(Save());
        var end=Time.realtimeSinceStartup+20;while(!captured&&Time.realtimeSinceStartup<end)await Task.Delay(100);
        Check(captured,"Capture did not complete");
        var meshes=Object.FindObjectsByType<MeshFilter>().Where(m=>m.gameObject.activeInHierarchy&&m.sharedMesh!=null).ToArray();
        var timings=new List<string>{"frame,cpu_ms,gpu_ms,draw_calls,triangles,context"};
        var sample=new FrameTiming[1];
        for(int i=0;i<30;i++)
        {
            FrameTimingManager.CaptureFrameTimings();await Task.Delay(35);var count=FrameTimingManager.GetLatestTimings(1,sample);
            timings.Add($"{Time.frameCount},{(count>0?sample[0].cpuFrameTime:0)},{(count>0?sample[0].gpuFrameTime:0)},{UnityStats.drawCalls},{UnityStats.triangles},Editor paused scene; zero GPU means unavailable");
        }
        File.WriteAllLines(Evidence+"/"+label+"-performance.csv",timings);
        File.WriteAllText(Evidence+"/"+label+"-result.txt",$"PASS isolated entry/walking/capture; meshes={meshes.Length}; triangles_geometry={meshes.Sum(m=>(long)Enumerable.Range(0,m.sharedMesh.subMeshCount).Sum(i=>(long)m.sharedMesh.GetIndexCount(i)/3))}; frame_advanced={Time.frameCount-initial}; no physical keyboard/human art approval");
        return new{label,scene=ScenePath,capture=Evidence+"/"+label+"-1920.png",walk=true,physicalKeyboard=false,humanApproval=false};
    }
}
