using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;
using Aethernia;
public static class ArtAutonomy
{
    public const string Source="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity";
    public const string ScenePath="Assets/01_Scenes/02_SUPPORT/Aethernia_Art_Autonomy_01.unity";
    public const string Root="Assets/Art/Environments/Aethernia/ArtAutonomy01";
    const string Evidence="Logs/ArtAutonomy";
    static readonly Vector3 Focus=new Vector3(-18,0,-5);
    static void Check(bool b,string s){if(!b)throw new InvalidOperationException(s);}
    static void Workspace(){Check(Application.dataPath.Replace('\\','/')=="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets","Wrong project");}
    static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var i=p.LastIndexOf('/');Folder(p.Substring(0,i));AssetDatabase.CreateFolder(p.Substring(0,i),p.Substring(i+1));}
    static T[] Objects<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static object bridgeStatus;
    public static object Connections()
    {
        Workspace();
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Tripo3D.UnityBridge.Editor.TripoWebSocketWindow")).FirstOrDefault(t=>t!=null);
        if(type!=null)
        {
            var window=EditorWindow.GetWindow(type,false,"Tripo Bridge",false);
            var f=BindingFlags.Instance|BindingFlags.NonPublic;
            var server=type.GetField("_server",f)?.GetValue(window);
            bridgeStatus=new{installed=true,serverRunning=(bool?)(server?.GetType().GetProperty("IsRunning")?.GetValue(server))??false,studioConnected=(bool?)(type.GetField("_isConnected",f)?.GetValue(window))??false};
        }
        else bridgeStatus=new{installed=false};
        var agent=UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages().Where(p=>p.name.Contains("assistant")||p.name.Contains("agent")).Select(p=>new{p.name,p.version}).ToArray();
        Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/connections.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{bridge=bridgeStatus,agentPackages=agent},Newtonsoft.Json.Formatting.Indented));
        return new{bridge=bridgeStatus,agentPackages=agent};
    }
    public static object Copy()
    {
        Workspace();Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Leave Play before authoring");
        for(int i=0;i<SceneManager.sceneCount;i++)Check(!SceneManager.GetSceneAt(i).isDirty,"Unsaved scene");
        Check(!File.Exists(ScenePath),"Do not regenerate saved scene");Check(AssetDatabase.CopyAsset(Source,ScenePath),"Scene copy failed");
        EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
        Folder(Root+"/Grade");Directory.CreateDirectory(Evidence);
        return new{scene=ScenePath,sourcePreserved=true};
    }
    public static object Targets()
    {
        Workspace();var camera=Camera.main;Check(camera!=null,"Main camera missing");var urp=UniversalRenderPipeline.asset;Check(urp!=null&&urp.supportsHDR,"URP HDR prerequisite failed");
        var area=new Bounds(Focus,new Vector3(29,25,29));
        var renderers=Objects<Renderer>().Where(r=>r.gameObject.activeInHierarchy&&r.bounds.Intersects(area)).ToArray();
        var textures=new Dictionary<string,string>();
        foreach(var r in renderers)foreach(var material in r.sharedMaterials.Where(m=>m!=null))
            foreach(var property in new[]{"_BaseMap","_BumpMap","_MetallicGlossMap","_OcclusionMap"})
            {
                if(!material.HasProperty(property)||!(material.GetTexture(property) is Texture2D tex))continue;
                var path=AssetDatabase.GetAssetPath(tex);
                if(!path.StartsWith("Assets/06_Environment/")&&!path.StartsWith("Assets/ThirdParty/VisualWorld06/")&&!path.StartsWith("Assets/Art/Environments/")&&!path.StartsWith("Assets/LocalOnly/TripoEnvironment/A01/"))continue;
                textures[path]=property=="_BumpMap"?"normal":property=="_BaseMap"?"color":"linear";
            }
        foreach(var t in Objects<Terrain>().Where(t=>t.gameObject.activeInHierarchy))
            foreach(var layer in t.terrainData.terrainLayers)
            {if(layer.diffuseTexture!=null)textures[AssetDatabase.GetAssetPath(layer.diffuseTexture)]="color";if(layer.normalMapTexture!=null)textures[AssetDatabase.GetAssetPath(layer.normalMapTexture)]="normal";}
        var details=textures.Where(p=>AssetImporter.GetAtPath(p.Key) is TextureImporter).Select(p=>{
            var i=(TextureImporter)AssetImporter.GetAtPath(p.Key);i.GetSourceTextureWidthAndHeight(out int w,out int h);
            var t=AssetDatabase.LoadAssetAtPath<Texture2D>(p.Key);
            return new{path=p.Key,role=p.Value,sourceWidth=w,sourceHeight=h,width=t.width,height=t.height,i.anisoLevel,filter=i.filterMode.ToString(),i.mipmapEnabled,type=i.textureType.ToString(),i.sRGBTexture,i.maxTextureSize,i.textureCompression};
        }).ToArray();
        File.WriteAllText(Evidence+"/texture-targets.json",Newtonsoft.Json.JsonConvert.SerializeObject(details,Newtonsoft.Json.Formatting.Indented));
        var v=Objects<Volume>().Where(v=>v.enabled&&v.gameObject.activeInHierarchy&&v.sharedProfile!=null).OrderByDescending(v=>v.priority).First();
        var profile=v.sharedProfile;profile.TryGet<ColorAdjustments>(out var c);profile.TryGet<Bloom>(out var b);profile.TryGet<WhiteBalance>(out var w);profile.TryGet<Vignette>(out var vignette);
        return new{textures=details.Length,cameraAa=camera.GetComponent<UniversalAdditionalCameraData>().antialiasing.ToString(),grade=new{profile=AssetDatabase.GetAssetPath(profile),exposure=c?.postExposure.value,contrast=c?.contrast.value,saturation=c?.saturation.value,bloom=b?.intensity.value,temperature=w?.temperature.value,vignette=vignette?.intensity.value}};
    }
    public static object Apply()
    {
        Workspace();Check(!Application.isPlaying&&SceneManager.GetActiveScene().path==ScenePath,"Wrong authoring state");
        Check(!File.Exists(Root+"/Grade/ClearWarm.asset"),"Already applied; use a scoped revision");
        var json=File.ReadAllText(Evidence+"/texture-targets.json");
        var targets=Newtonsoft.Json.Linq.JArray.Parse(json);var changed=new List<object>();
        // Metadata backups, source pixels remain unchanged. No read of keys/cookies or downloaded resources.
        var backup=Path.GetFullPath("../LocalBackups/ArtAutonomy-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var token in targets)
        {
            var path=(string)token["path"];var importer=(TextureImporter)AssetImporter.GetAtPath(path);var role=(string)token["role"];
            if(importer==null)continue;
            var before=new{path,importer.anisoLevel,filter=importer.filterMode.ToString(),importer.mipmapEnabled,type=importer.textureType.ToString(),importer.sRGBTexture};
            var need=importer.anisoLevel<8||importer.filterMode!=FilterMode.Trilinear||!importer.mipmapEnabled||(role=="normal"&&importer.textureType!=TextureImporterType.NormalMap)||(role=="linear"&&importer.sRGBTexture);
            if(!need)continue;
            var meta=path+".meta";var destination=Path.Combine(backup,meta.Replace('/','_'));File.Copy(meta,destination,false);
            importer.anisoLevel=8;importer.filterMode=FilterMode.Trilinear;importer.mipmapEnabled=true;
            if(role=="normal")importer.textureType=TextureImporterType.NormalMap;
            if(role=="linear")importer.sRGBTexture=false;
            // Do not increase resolution, remove compression, disable mipmaps, or touch original source pixels.
            importer.SaveAndReimport();changed.Add(before);
        }
        var medium=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/13_AlphaCandidate/Graphics/Medio.asset");
        Check(medium!=null,"Medium graphics asset absent");
        // Existing camera stands 45 m from focus: a 40 m shadow range excludes ground near the player.
        var previousShadowDistance=medium.shadowDistance;medium.shadowDistance=70;EditorUtility.SetDirty(medium);
        File.WriteAllText(Evidence+"/shadow-range.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{cameraDistance=45,before=previousShadowDistance,after=medium.shadowDistance,asset=AssetDatabase.GetAssetPath(medium)}));
        var volume=Objects<Volume>().Where(v=>v.enabled&&v.gameObject.activeInHierarchy&&v.sharedProfile!=null).OrderByDescending(v=>v.priority).First();
        var copy=Object.Instantiate(volume.sharedProfile);copy.name="Aethernia clear warm grade";
        // Deep-copy all override components so no shared source profile is edited.
        copy.components=volume.sharedProfile.components.Select(c=>Object.Instantiate(c)).ToList();
        AssetDatabase.CreateAsset(copy,Root+"/Grade/ClearWarm.asset");foreach(var component in copy.components)AssetDatabase.AddObjectToAsset(component,copy);
        T Effect<T>()where T:VolumeComponent{if(!copy.TryGet<T>(out var c)){c=copy.Add<T>();AssetDatabase.AddObjectToAsset(c,copy);}return c;}
        var colors=Effect<ColorAdjustments>();colors.postExposure.Override(.24f);colors.contrast.Override(10);colors.saturation.Override(4);colors.colorFilter.Override(new Color(1,.99f,.97f));
        var bloom=Effect<Bloom>();bloom.intensity.Override(.055f);bloom.threshold.Override(1.2f);bloom.scatter.Override(.45f);bloom.highQualityFiltering.Override(true);
        Effect<Vignette>().intensity.Override(.065f);Effect<WhiteBalance>().temperature.Override(5);Effect<Tonemapping>().mode.Override(TonemappingMode.ACES);
        Effect<DepthOfField>().mode.Override(DepthOfFieldMode.Off);Effect<MotionBlur>().intensity.Override(0);
        Effect<FilmGrain>().intensity.Override(0);Effect<ChromaticAberration>().intensity.Override(0);
        volume.sharedProfile=copy;
        var camera=Camera.main;var data=camera.GetComponent<UniversalAdditionalCameraData>();Check(data!=null&&data.renderPostProcessing,"Camera post processing must be active");
        Check((data.volumeLayerMask.value&(1<<volume.gameObject.layer))!=0,"Camera volume layer mismatch");
        data.antialiasing=AntialiasingMode.None;data.antialiasingQuality=AntialiasingQuality.High;
        EditorUtility.SetDirty(copy);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        File.WriteAllText(Evidence+"/changes.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{backup,changed,scene=ScenePath,profile=Root+"/Grade/ClearWarm.asset",texturesUpscaled=0},Newtonsoft.Json.Formatting.Indented));
        return new{changedTextures=changed.Count,scene=ScenePath,texturesUpscaled=0,backup};
    }
    public static Task<object> Before()=>Probe("before");
    public static Task<object> After()=>Probe("after");
    public static Task<object> Main()=>Probe("main");
    static async Task<object> Probe(string label)
    {
        Workspace();Check(Application.isPlaying&&SceneManager.GetActiveScene().path==(label=="main"?"Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity":ScenePath),"Play the expected scene");
        var f=Object.FindAnyObjectByType<DemoFlow>();Check(f!=null,"DemoFlow missing");
        if(label=="main")
        {
            var checks=new List<object>();
            foreach(var id in new[]{"warrior","mage","monk"})
            {
                f.SlotPath=Path.GetFullPath(Evidence+"/main-"+id+"-qa.json");f.Director.SavePathOverride=f.SlotPath;
                Check(f.StartNew("Revisión "+id,id,"human"),"Class selection failed "+id);f.CompleteIntro();await Task.Delay(200);
                Check(f.Director.Hero.GetComponentInChildren<HumanoidVisualRig>()?.IsUsable==true,"Rig failed "+id);
                Check(UnityEngine.AI.NavMesh.SamplePosition(new Vector3(-12,0,-12),out var start,2,UnityEngine.AI.NavMesh.AllAreas)&&f.Director.Hero.Warp(start.position),"Class entry failed "+id);
                Check(UnityEngine.AI.NavMesh.SamplePosition(new Vector3(-13,0,-12),out var destination,2,UnityEngine.AI.NavMesh.AllAreas)&&f.Director.Hero.TryMoveTo(destination.position),"Movement failed "+id);
                var until=Time.realtimeSinceStartup+12;while(Vector3.Distance(f.Director.Hero.transform.position,destination.position)>.45f&&Time.realtimeSinceStartup<until)await Task.Delay(75);
                Check(Vector3.Distance(f.Director.Hero.transform.position,destination.position)<.65f,"Did not walk "+id);
                var state=f.Session.State;var stock=new[]{state.Gold,state.Wood,state.Food};
                Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"Save/load failed "+id);
                Check(f.Session.State.ClassId==id&&stock.SequenceEqual(new[]{f.Session.State.Gold,f.Session.State.Wood,f.Session.State.Food}),"Load changed class/resources "+id);
                checks.Add(new{classId=id,rig=true,movement=true,saveLoad=true});
            }
            File.WriteAllText(Evidence+"/main-classes.json",Newtonsoft.Json.JsonConvert.SerializeObject(checks,Newtonsoft.Json.Formatting.Indented));
        }
        f.SlotPath=Path.GetFullPath(Evidence+"/"+label+"-qa.json");f.Director.SavePathOverride=f.SlotPath;
        Check(f.StartNew("Claridad medieval","warrior","human"),"Isolated game failed");f.CompleteIntro();
        Check(UnityEngine.AI.NavMesh.SamplePosition(new Vector3(-12,0,-12),out var nav,2,UnityEngine.AI.NavMesh.AllAreas)&&f.Director.Hero.Warp(nav.position),"Hero entry failed");
        if(label=="main")
        {
            foreach(var point in new[]{new Vector3(-23,0,-12),new Vector3(-23,0,-6),new Vector3(-23,1,2),new Vector3(-12,0,-12)})
            {
                Check(UnityEngine.AI.NavMesh.SamplePosition(point,out var target,2,UnityEngine.AI.NavMesh.AllAreas)&&f.Director.Hero.TryMoveTo(target.position),"Western farm route missing");
                var until=Time.realtimeSinceStartup+20;while(Vector3.Distance(f.Director.Hero.transform.position,target.position)>.6f&&Time.realtimeSinceStartup<until)await Task.Delay(75);
                Check(Vector3.Distance(f.Director.Hero.transform.position,target.position)<.8f,"Western farm waypoint not reached");
            }
            Check(Physics.CheckBox(new Vector3(-15,1,-7),new Vector3(.2f,.4f,.2f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore),"House collision lost");
            Check(!UnityEngine.AI.NavMesh.SamplePosition(new Vector3(-15,0,-7),out var inside,.2f,UnityEngine.AI.NavMesh.AllAreas),"House interior became walkable");
            File.WriteAllText(Evidence+"/main-route.txt","PASS bridge/terrace/return and house collision/nav exclusion in production scene");
        }
        var frame=Time.frameCount;var deadline=Time.realtimeSinceStartup+15;while(Time.frameCount<frame+10&&Time.realtimeSinceStartup<deadline)await Task.Delay(75);
        Check(Time.frameCount>=frame+10,"Game does not advance");
        f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(Vector3.zero);f.CameraRig.FocusOn(Focus);f.CameraRig.SetZoom(10.5f);await Task.Delay(1000);
        async Task Capture(string name)
        {
            bool done=false;IEnumerator Save(){yield return DemoPlayerCapture.Save(Evidence+"/"+label+"-"+name+".png",1920,1080);done=true;}
            f.StartCoroutine(Save());var end=Time.realtimeSinceStartup+20;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(100);Check(done,"Capture failed");
        }
        await Capture("game");f.CameraRig.SetZoom(5.2f);f.CameraRig.FocusOn(new Vector3(-15,0,-7));await Task.Delay(600);await Capture("near");
        f.CameraRig.SetZoom(10.5f);f.CameraRig.FocusOn(Focus);await Task.Delay(1000);
        var list=new List<object>();var timings=new FrameTiming[1];
        using var batchCounter=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Batches Count",1);
        var texPaths=Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(Evidence+"/texture-targets.json")).Select(t=>(string)t["path"]);
        var textureBytes=texPaths.Select(AssetDatabase.LoadAssetAtPath<Texture2D>).Where(t=>t!=null).Distinct().Sum(t=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t));
        for(int n=0;n<45;n++){FrameTimingManager.CaptureFrameTimings();await Task.Delay(35);var count=FrameTimingManager.GetLatestTimings(1,timings);list.Add(new{frame=Time.frameCount,cpu=count>0?timings[0].cpuFrameTime:0,gpu=count>0?timings[0].gpuFrameTime:0,drawCalls=UnityStats.drawCalls,triangles=UnityStats.triangles,batches=batchCounter.Valid&&batchCounter.Count>0?batchCounter.LastValue:-1,targetTextureBytes=textureBytes});}
        File.WriteAllText(Evidence+"/"+label+"-timings.json",Newtonsoft.Json.JsonConvert.SerializeObject(list,Newtonsoft.Json.Formatting.Indented));
        var data=Camera.main.GetComponent<UniversalAdditionalCameraData>();var stack=VolumeManager.instance.stack;var grading=stack.GetComponent<ColorAdjustments>();
        File.WriteAllText(Evidence+"/"+label+"-effective.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{aa=data.antialiasing.ToString(),grade=new{grading.contrast.value,saturation=grading.saturation.value,exposure=grading.postExposure.value},frames=Time.frameCount-frame},Newtonsoft.Json.Formatting.Indented));
        return new{label,realFrames=Time.frameCount-frame,editorOnly=true,physicalKeyboard=false};
    }
}