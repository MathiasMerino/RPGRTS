using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Aethernia;using UnityEditor.Build.Profile;
public static class AuthorWorldV10
{
    const string Root="Assets/06_Environment/WorldV10";
    static readonly System.Random Rng=new(10310);
    static Material stone,wood,earth;
    static Dictionary<string,GameObject> kit=new();
    static Transform parent;static Scene current;
    const string Env="Assets/06_Environment/ArtEnv01/Prefabs/";
    const string Nature="Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/";
    static T Load<T>(string p)where T:UnityEngine.Object{var a=AssetDatabase.LoadAssetAtPath<T>(p);if(a==null)throw new Exception("Missing "+p);return a;}
    static GameObject Node(string name,Transform into=null){var g=new GameObject(name);if(into!=null)g.transform.SetParent(into,false);else SceneManager.MoveGameObjectToScene(g,current);return g;}
    static GameObject Piece(string id,Vector3 at,float yaw=0,float scale=1)
    {
        var g=(GameObject)PrefabUtility.InstantiatePrefab(kit[id],current);g.transform.SetParent(parent,false);g.transform.position=at;g.transform.rotation=Quaternion.Euler(0,yaw,0);g.transform.localScale=Vector3.one*scale;
        if(id=="DeadTree_5m"){var c=g.AddComponent<CapsuleCollider>();c.radius=.3f;c.height=2.4f;c.center=new Vector3(0,1.2f,0);}
        else if(id=="Statue"||id=="Altar"||id=="Sarcophagus"||id=="Pillar_3m")
        {var c=g.AddComponent<BoxCollider>();var renderers=g.GetComponentsInChildren<Renderer>();var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);c.center=g.transform.InverseTransformPoint(b.center);c.size=new Vector3(Mathf.Min(1.2f,b.size.x/scale),b.size.y/scale,Mathf.Min(1.6f,b.size.z/scale));var obstacle=g.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.center=c.center;obstacle.size=c.size;obstacle.carving=true;}
        return g;
    }
    static GameObject Prop(string path,Vector3 at,float width,float yaw=0)
    {
        var g=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(path),current);g.transform.SetParent(parent,false);g.transform.position=Vector3.zero;g.transform.rotation=Quaternion.identity;
        foreach(var c in g.GetComponentsInChildren<Collider>())UnityEngine.Object.DestroyImmediate(c);
        var rs=g.GetComponentsInChildren<Renderer>();if(rs.Length==0)throw new Exception("No renderers "+path);
        var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);var f=width/Mathf.Max(.1f,b.size.x);g.transform.localScale*=f;
        g.transform.position=at-new Vector3(b.center.x,b.min.y,b.center.z)*f;g.transform.RotateAround(at,Vector3.up,yaw);return g;
    }
    static void Point(string id,string title,Vector3 at,string action="Examinar")
    {
        var g=Node(title,parent);g.transform.position=at;var c=g.AddComponent<SphereCollider>();c.radius=.25f;c.isTrigger=true;
        var p=g.AddComponent<InteractionPoint>();p.Configure("v10:"+id,title);p.ConfigureContextAction(action);
    }
    static void Lamp(Vector3 at,Color color,float power=2,float range=5)
    {var g=Node("Luz de brasero",parent);g.transform.position=at;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=power;l.range=range;l.shadows=LightShadows.None;}
    static void Ground(Vector3 center,float width,float depth,bool relief=false)
    {
        int n=relief?40:12;var vs=new Vector3[(n+1)*(n+1)];var uv=new Vector2[vs.Length];var tris=new int[n*n*6];int q=0;
        for(int z=0;z<=n;z++)for(int x=0;x<=n;x++){float px=(float)x/n*width-width/2,pz=(float)z/n*depth-depth/2;
            float h=relief&&Mathf.Abs(px)>3?.05f+Mathf.PerlinNoise(px*.15f+30,pz*.15f+60)*.38f:0;
            vs[z*(n+1)+x]=new Vector3(px,h-.015f,pz);uv[z*(n+1)+x]=new Vector2(px*.25f,pz*.25f);}
        for(int z=0;z<n;z++)for(int x=0;x<n;x++){int a=z*(n+1)+x;tris[q++]=a;tris[q++]=a+n+1;tris[q++]=a+1;tris[q++]=a+1;tris[q++]=a+n+1;tris[q++]=a+n+2;}
        var mesh=new Mesh{name="Terrain "+current.name};mesh.vertices=vs;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateNormals();mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,Root+"/Meshes/"+current.name+".asset");
        var g=Node("Suelo continuo",parent);g.transform.position=center;g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=current.name.Contains("Bosque")?earth:stone;g.AddComponent<MeshCollider>().sharedMesh=mesh;
    }
    static void Kit()
    {
        foreach(var dir in new[]{"Prefabs","Meshes","Materials"})Directory.CreateDirectory(Root+"/"+dir);
        var fbx=Load<GameObject>(Root+"/Models/WorldV10_Kit.fbx");
        foreach(Transform t in fbx.transform)
        {
            var saved=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+t.name+".prefab");if(saved!=null){kit[t.name]=saved;continue;}
            var g=UnityEngine.Object.Instantiate(t.gameObject);g.name=t.name;g.transform.position=Vector3.zero;g.transform.rotation=t.localRotation;g.transform.localScale=t.localScale;
            foreach(var r in g.GetComponentsInChildren<Renderer>())r.sharedMaterials=Enumerable.Repeat(t.name.StartsWith("Dead")?wood:stone,r.sharedMaterials.Length).ToArray();
            kit[t.name]=PrefabUtility.SaveAsPrefabAsset(g,Root+"/Prefabs/"+t.name+".prefab");UnityEngine.Object.DestroyImmediate(g);
        }
    }
    static void Tripo()
    {
        foreach(var name in new[]{"Portal","Statue"})
        {
            var dir="Assets/LocalOnly/TripoEnvironment/WorldV10/"+name;var fbx=Load<GameObject>(dir+"/"+name+".fbx");
            var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/"+name+".mat")??new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+" PBR"};
            string Tex(string part)=>AssetDatabase.FindAssets(part+" t:Texture2D",new[]{dir}).Select(AssetDatabase.GUIDToAssetPath).First(p=>Path.GetFileNameWithoutExtension(p).EndsWith("_"+part));
            material.SetTexture("_BaseMap",Load<Texture2D>(Tex("basecolor")));
            var normalPath=Tex("normal");var ti=(TextureImporter)AssetImporter.GetAtPath(normalPath);ti.textureType=TextureImporterType.NormalMap;ti.SaveAndReimport();
            material.SetTexture("_BumpMap",Load<Texture2D>(normalPath));material.EnableKeyword("_NORMALMAP");
            var packed=dir+"/MetalSmooth.png";var pi=(TextureImporter)AssetImporter.GetAtPath(packed);pi.sRGBTexture=false;pi.SaveAndReimport();
            material.SetTexture("_MetallicGlossMap",Load<Texture2D>(packed));material.EnableKeyword("_METALLICSPECGLOSSMAP");material.SetFloat("_Smoothness",1);
            if(!AssetDatabase.Contains(material))AssetDatabase.CreateAsset(material,Root+"/Materials/"+name+".mat");else EditorUtility.SetDirty(material);
            var g=UnityEngine.Object.Instantiate(fbx);g.name="V10_"+name;var rs=g.GetComponentsInChildren<Renderer>();foreach(var r in rs)r.sharedMaterial=material;
            var lod=g.GetComponent<LODGroup>()??g.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.18f,rs.Where(r=>r.name.Contains("LOD0")).ToArray()),new LOD(.055f,rs.Where(r=>r.name.Contains("LOD1")).ToArray()),new LOD(.008f,rs.Where(r=>r.name.Contains("LOD2")).ToArray())});lod.RecalculateBounds();
            kit[name]=PrefabUtility.SaveAsPrefabAsset(g,Root+"/Prefabs/"+name+".prefab");UnityEngine.Object.DestroyImmediate(g);
        }
    }
    static void PathRibbon()
    {
        var mesh=new Mesh{name="Sendero serpenteante"};var v=new Vector3[22];var uv=new Vector2[22];var triangles=new int[60];
        for(int i=0;i<11;i++){float z=52+i*2.6f,x=Mathf.Sin(i*.55f)*.6f;v[i*2]=new Vector3(x-1.35f,.006f,z);v[i*2+1]=new Vector3(x+1.35f,.006f,z);uv[i*2]=new Vector2(0,i*.6f);uv[i*2+1]=new Vector2(1,i*.6f);if(i<10){int a=i*2,b=i*6;triangles[b]=a;triangles[b+1]=a+2;triangles[b+2]=a+1;triangles[b+3]=a+1;triangles[b+4]=a+2;triangles[b+5]=a+3;}}
        mesh.vertices=v;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,Root+"/Meshes/Sendero.asset");var g=Node("Sendero de tierra",parent);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=Load<Material>("Assets/06_Environment/VillageE07/Materials/Earth.mat");
    }
    static void Forest()
    {
        Ground(new Vector3(0,0,65),28,28,true);PathRibbon();
        for(int i=0;i<36;i++){float z=53+(float)Rng.NextDouble()*24;float x=(i%2==0?-1:1)*(5+(float)Rng.NextDouble()*7);
            Piece("DeadTree_5m",new Vector3(x,0,z),(float)Rng.NextDouble()*360,.65f+(float)Rng.NextDouble()*.65f);
            if(i%3==0)Prop(Nature+"rock.prefab",new Vector3(x,0,z+.7f),1.2f);}
        for(int i=0;i<20;i++)Prop(Nature+"fern.prefab",new Vector3((i%2==0?-1:1)*(3.8f+(float)Rng.NextDouble()*7),0,54+(float)Rng.NextDouble()*22),.7f);
        for(int i=0;i<8;i++)Prop(Nature+"rock-small.prefab",new Vector3((i%2==0?-1:1)*2.8f,0,54+i*3),.55f);
        Piece("Arch_3m",new Vector3(0,0,53),0,.8f);
        Piece("Altar",new Vector3(5,0,69),0,.65f);Piece("Statue",new Vector3(-5,0,74),15,.7f);
        Point("forest-exit","Volver a la aldea",new Vector3(0,.5f,54),"Viajar");
        Point("forest:tracks","Huellas junto al sendero",new Vector3(1,.15f,59));
        Prop(Nature+"flower.prefab",new Vector3(2,0,65),.8f);Point("forest:herbs","Hierbas del claro",new Vector3(2,.3f,65),"Recoger");
        Point("forest:watch","Mojón del norte",new Vector3(4,.5f,70));Lamp(new Vector3(5,1.3f,69),new Color(.25f,.6f,.75f),1,6);
    }
    static void Frontier()
    {
        for(int i=0;i<9;i++){Prop(Nature+"fence.prefab",new Vector3(-219+i*4,0,17),3.5f);if(i<6)Prop(Nature+"barrel.prefab",new Vector3(-218+i*6,0,18.5f),.7f);}
        Prop(Env+"Campamento_Tienda_De_Guardia.prefab",new Vector3(-222,0,10),5,90);Prop(Nature+"logpile.prefab",new Vector3(-222,0,2),3);
        Piece("Altar",new Vector3(-217,0,-12),0,.55f);Point("water","Compuerta del canal",new Vector3(-217,.5f,-12),"Activar");
        for(int i=0;i<12;i++)Prop(Nature+"rock-small.prefab",new Vector3(-218+i*2.8f,0,-16),.65f);
    }
    static void Perimeter(bool broken)
    {
        Ground(new Vector3(80,0,0),23.5f,15.5f);
        for(int x=70;x<=90;x+=4){if(x==78)continue;Piece("Wall_4m",new Vector3(x,0,7.8f),0,broken?.7f:1);Piece("Wall_4m",new Vector3(x,0,-7.8f),0,broken?.65f:1);}
        for(int z=-6;z<=6;z+=4){Piece("Wall_4m",new Vector3(68.1f,0,z),90,broken?.7f:1);Piece("Wall_4m",new Vector3(91.9f,0,z),90,broken?.7f:1);}
        foreach(float x in new[]{74f,82f})foreach(float z in new[]{-5.5f,5.5f})Piece("Wall_4m",new Vector3(x,0,z),90,.9f);
        foreach(float x in new[]{78f,86f})foreach(float z in new[]{-4.7f,4.7f})Piece("Pillar_3m",new Vector3(x,0,z));
    }
    static void Crypt()
    {
        Perimeter(false);Piece("Arch_3m",new Vector3(74,0,0),90,.85f);Piece("Arch_3m",new Vector3(82,0,0),90,.85f);
        foreach(float x in new[]{70f,77f,85f,90f})Piece("Sarcophagus",new Vector3(x,0,6),90,.65f);
        Piece("Statue",new Vector3(89,0,-5),0,.8f);
        Piece("Altar",new Vector3(71,0,2),0,.6f);Point("crypt:sun","Sello del alba",new Vector3(71,.6f,2),"Activar");
        Piece("Altar",new Vector3(79,0,3),0,.6f);Point("crypt:moon","Sello de la noche",new Vector3(79,.6f,3),"Activar");
        var chamber=Piece("Wall_4m",new Vector3(88,0,6.7f),90,.6f);
        var cc=chamber.AddComponent<BoxCollider>();cc.center=new Vector3(0,1.2f,0);cc.size=new Vector3(4,2.4f,.5f);
        var cn=chamber.AddComponent<NavMeshObstacle>();cn.shape=NavMeshObstacleShape.Box;cn.center=cc.center;cn.size=cc.size;cn.carving=true;
        var south=Piece("Wall_4m",new Vector3(90,0,2.5f),0,.8f);var sc=south.AddComponent<BoxCollider>();sc.center=new Vector3(0,1.2f,0);sc.size=new Vector3(4,2.4f,.5f);var sn=south.AddComponent<NavMeshObstacle>();sn.shape=NavMeshObstacleShape.Box;sn.center=sc.center;sn.size=sc.size;sn.carving=true;
        var door=Piece("Wall_4m",new Vector3(88,0,4),90,.55f);door.name="Sello de cámara lateral";
        var col=door.AddComponent<BoxCollider>();col.center=new Vector3(0,1.3f,0);col.size=new Vector3(4,2.6f,.5f);
        var ob=door.AddComponent<NavMeshObstacle>();ob.shape=NavMeshObstacleShape.Box;ob.center=col.center;ob.size=col.size;ob.carving=true;
        Piece("Altar",new Vector3(90,0,6),0,.45f);Point("crypt:relic","Reliquia de la cámara",new Vector3(90,.5f,6),"Recoger");
        foreach(float x in new[]{70f,78f,86f,90f}){Lamp(new Vector3(x,1.8f,-6),new Color(1,.52f,.2f),2.6f,6);Lamp(new Vector3(x,1.8f,6),new Color(.3f,.6f,1),1.8f,6);}
    }
    static void Fortress()
    {
        Perimeter(true);Prop(Nature+"house-pagan.prefab",new Vector3(71,0,-11),7,10);Prop(Nature+"house-viking.prefab",new Vector3(86,0,11),9,185);
        Piece("Arch_3m",new Vector3(89,0,0),90,1.1f);
        for(int i=0;i<4;i++){Piece("DeadTree_5m",new Vector3(66,0,-9+i*6),30*i,.7f);Prop(Nature+"barrel.prefab",new Vector3(70+i*6,0,6.6f),.8f);}
        Prop(Env+"Campamento_Tienda_De_Guardia.prefab",new Vector3(93,0,-6),5,270);
        Piece("Altar",new Vector3(71,0,2),0,.5f);Point("fort:evidence","Registro del bastión",new Vector3(71,.5f,2),"Recoger");
        Piece("Statue",new Vector3(90,0,6),180,.7f);Point("fort:report","Reconocimiento del acceso",new Vector3(89,.5f,4));
        Lamp(new Vector3(86,1.5f,-6),new Color(1,.36f,.12f),3,8);
    }
    static void Sanctuary()
    {
        Ground(new Vector3(80,0,0),23.5f,15.5f);
        for(int i=0;i<6;i++){Piece("Pillar_3m",new Vector3(70+i*4,0,-6),0,1.2f);Piece("Pillar_3m",new Vector3(70+i*4,0,6),0,1.2f);}
        Piece("Portal",new Vector3(90,0,0),90,1.2f);
        Piece("Statue",new Vector3(87,0,-5),20,1);Piece("Statue",new Vector3(87,0,5),160,1);
        for(int i=0;i<3;i++){float x=72+i*7;Piece("Altar",new Vector3(x,0,3),0,.6f);Point("sanctum:stone"+(i+1),"Inscripción "+(i+1),new Vector3(x,.5f,3));Lamp(new Vector3(x,1.5f,3),new Color(.55f,.35f,1),2.5f,7);}
        Piece("Stairs_1m",new Vector3(90,0,-7),0,.7f);
    }
    public static object Run()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Preserve current state: authoring needs clean Edit Mode");
        foreach(var i in Enumerable.Range(0,5))if(File.Exists(WorldV10.ScenePath(i)))throw new Exception("Preserve authored regions; do not rerun");
        foreach(var temp in SceneManager.GetActiveScene().GetRootGameObjects().Where(g=>g.name=="V10_Portal"))UnityEngine.Object.DestroyImmediate(temp);
        stone=Load<Material>("Assets/06_Environment/VillageE07/Materials/GreyStone.mat");wood=Load<Material>("Assets/06_Environment/VillageE07/Materials/DarkOak.mat");earth=Load<Material>("Assets/06_Environment/VillageE07/Materials/ForestFloor.mat");Kit();Tripo();
        Directory.CreateDirectory("Assets/01_Scenes/01_GAMEPLAY/WorldV10");
        for(int i=0;i<5;i++)
        {
            current=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);current.name=WorldV10.SceneNames[i];SceneManager.SetActiveScene(current);
            var root=Node("V10 · "+WorldV10.Titles[i+1]);var region=root.AddComponent<WorldRegionScene>();region.Region=i+1;parent=Node("Entorno",root.transform).transform;region.Visuals=parent.gameObject;
            if(i==0)Forest();else if(i==1)Frontier();else if(i==2)Crypt();else if(i==3)Fortress();else Sanctuary();
            if(i==0){var surface=root.AddComponent<NavMeshSurface>();surface.collectObjects=CollectObjects.Children;surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;surface.BuildNavMesh();AssetDatabase.CreateAsset(surface.navMeshData,Root+"/Meshes/BosqueNavMesh.asset");}
            EditorSceneManager.SaveScene(current,WorldV10.ScenePath(i));EditorSceneManager.CloseScene(current,true);
        }
        var main=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath,OpenSceneMode.Single);current=main;
        var flow=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();var runtime=flow.GetComponent<WorldV10>()??flow.gameObject.AddComponent<WorldV10>();runtime.Flow=flow;runtime.Library=Load<AudioLibrary>("Assets/23_Production2/Audio/AudioLibrary.asset");
        parent=Node("Acceso al Bosque de las Cenizas").transform;
        Prop(Nature+"pillar.prefab",new Vector3(17,0,14.5f),.7f);Point("forest-entry","Sendero del Bosque de las Cenizas",new Vector3(17,.6f,14.5f),"Viajar");
        EditorSceneManager.MarkSceneDirty(main);EditorSceneManager.SaveScene(main);
        var paths=new[]{Chapter01Flow.ScenePath,PlayerSettlementTravel.ScenePath}.Concat(Enumerable.Range(0,5).Select(WorldV10.ScenePath)).Distinct().Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
        EditorBuildSettings.scenes=paths;
        foreach(var profile in BuildProfile.GetAllBuildProfiles().Where(p=>p.name.Contains("Aethernia")&&p.GetScenesForBuild().Any(s=>s.path==Chapter01Flow.ScenePath)))
        {profile.overrideGlobalScenes=true;profile.scenes=paths;EditorUtility.SetDirty(profile);AssetDatabase.SaveAssetIfDirty(profile);}
        AssetDatabase.SaveAssets();return new{regions=WorldV10.SceneNames,modules=kit.Keys.ToArray(),main=main.path};
    }
}