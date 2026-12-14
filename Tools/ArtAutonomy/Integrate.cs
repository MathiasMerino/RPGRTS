using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.AI.Navigation;
using Object=UnityEngine.Object;
public static class ArtAutonomyIntegrate
{
    const string Candidate="Assets/01_Scenes/02_SUPPORT/Aethernia_Art_Autonomy_01.unity";
    const string Main="Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity";
    const string Root="Assets/Art/Environments/Aethernia/ArtAutonomy01";
    const string Log="Logs/ArtAutonomy";
    static void Check(bool b,string s){if(!b)throw new InvalidOperationException(s);}
    static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var i=p.LastIndexOf('/');Folder(p.Substring(0,i));AssetDatabase.CreateFolder(p.Substring(0,i),p.Substring(i+1));}
    static T[] Objects<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static ulong Id(Object value)=>GlobalObjectId.GetGlobalObjectIdSlow(value).targetObjectId;
    static bool Inside(Vector3 p)=>p.x>=-30&&p.x<=-2&&p.z>=-19&&p.z<=9;
    public static object Run()
    {
        Check(Application.dataPath.Replace('\\','/')=="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets","Wrong project");
        Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit owned Play before integration");
        for(int i=0;i<SceneManager.sceneCount;i++)Check(!SceneManager.GetSceneAt(i).isDirty,"Unsaved scene");
        Check(!File.Exists(Log+"/main-integrated.json"),"Already integrated, do not repeat");
        var backup=Path.GetFullPath("../LocalBackups/ArtAutonomyMain-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var p in new[]{Main,Main+".meta"})File.Copy(p,Path.Combine(backup,Path.GetFileName(p)),false);
        EditorSceneManager.OpenScene(Candidate,OpenSceneMode.Single);
        var sourceSector=GameObject.Find("VT10 | authored 28 x 28 m | west cottage and farm");Check(sourceSector!=null,"Validated sector missing");
        Folder(Root+"/Prefabs");Folder(Root+"/Terrain");Folder(Root+"/Navigation");
        var assembly=PrefabUtility.SaveAsPrefabAsset(sourceSector,Root+"/Prefabs/WesternFarm28m.prefab");
        var sourceTerrain=Objects<Terrain>().Single(t=>AssetDatabase.GetAssetPath(t.terrainData).Contains("PictorialSlice10/Terrain/"));
        var terrainId=Id(sourceTerrain);
        var terrainCopy=Object.Instantiate(sourceTerrain.terrainData);AssetDatabase.CreateAsset(terrainCopy,Root+"/Terrain/MainVillage.asset");
        var nav=Objects<NavMeshSurface>().Where(s=>s.enabled&&s.navMeshData!=null).ToDictionary(s=>Id(s),s=>{
            var copy=Object.Instantiate(s.navMeshData);AssetDatabase.CreateAsset(copy,Root+"/Navigation/Main_"+Id(s)+".asset");return copy;});
        var muted=new List<(string,Vector3)>();
        var seen=new HashSet<GameObject>();
        foreach(var r in Objects<Renderer>())
        {
            var p=PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject);
            if(p==null||p.transform.IsChildOf(sourceSector.transform)||!Inside(p.transform.position)||p.activeInHierarchy||!seen.Add(p))continue;
            var n=p.name.ToLowerInvariant();
            if(n.Contains("tree01")||n.Contains("tree03")||n.Contains("broadleaf")||n.Contains("slender"))muted.Add((p.name,p.transform.position));
        }
        var sky=RenderSettings.ambientSkyColor;var equator=RenderSettings.ambientEquatorColor;var floor=RenderSettings.ambientGroundColor;var ambientMode=RenderSettings.ambientMode;
        var fog=RenderSettings.fog;var fogMode=RenderSettings.fogMode;var fogColor=RenderSettings.fogColor;var fogStart=RenderSettings.fogStartDistance;var fogEnd=RenderSettings.fogEndDistance;
        var sourceLight=Objects<Light>().First(l=>l.type==LightType.Directional);var sunRotation=sourceLight.transform.rotation;var sunColor=sourceLight.color;var sunIntensity=sourceLight.intensity;
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Main,OpenSceneMode.Single);
        var core=Objects<MonoBehaviour>().Where(m=>m!=null&&m.GetType().Namespace!=null&&m.GetType().Namespace.StartsWith("Aethernia")).ToDictionary(m=>m,m=>EditorJsonUtility.ToJson(m));
        var mainTerrain=Objects<Terrain>().Single(t=>Id(t)==terrainId);
        var terrainPose=mainTerrain.transform.position;
        mainTerrain.terrainData=terrainCopy;mainTerrain.GetComponent<TerrainCollider>().terrainData=terrainCopy;
        var added=(GameObject)PrefabUtility.InstantiatePrefab(assembly);added.name="Art Autonomy 01 | validated western farm";
        int changedTrees=0;
        var roots=Objects<Renderer>().Select(r=>PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject)).Where(p=>p!=null&&!p.transform.IsChildOf(added.transform)).Distinct().ToArray();
        foreach(var entry in muted)
        {
            var found=roots.Where(r=>r.name==entry.Item1&&Vector3.Distance(r.transform.position,entry.Item2)<.02f).ToArray();
            foreach(var p in found){if(p.activeSelf)changedTrees++;p.SetActive(false);}
        }
        int navCount=0;
        foreach(var surface in Objects<NavMeshSurface>())
        {
            if(!nav.TryGetValue(Id(surface),out var data))continue;
            surface.RemoveData();var so=new SerializedObject(surface);var property=so.FindProperty("m_NavMeshData");Check(property!=null,"Navigation property changed");
            property.objectReferenceValue=data;so.ApplyModifiedPropertiesWithoutUndo();surface.AddData();navCount++;
        }
        var volume=Objects<Volume>().Where(v=>v.enabled&&v.gameObject.activeInHierarchy&&v.sharedProfile!=null).OrderByDescending(v=>v.priority).First();
        volume.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Root+"/Grade/ClearWarm.asset");
        var camera=Camera.main.GetComponent<UniversalAdditionalCameraData>();camera.antialiasing=AntialiasingMode.None;camera.antialiasingQuality=AntialiasingQuality.High;
        RenderSettings.ambientMode=ambientMode;RenderSettings.ambientSkyColor=sky;RenderSettings.ambientEquatorColor=equator;RenderSettings.ambientGroundColor=floor;
        RenderSettings.fog=fog;RenderSettings.fogMode=fogMode;RenderSettings.fogColor=fogColor;RenderSettings.fogStartDistance=fogStart;RenderSettings.fogEndDistance=fogEnd;
        foreach(var light in Objects<Light>().Where(l=>l.type==LightType.Directional)){light.transform.rotation=sunRotation;light.color=sunColor;light.intensity=sunIntensity;light.shadows=LightShadows.Soft;}
        foreach(var item in core)Check(item.Value==EditorJsonUtility.ToJson(item.Key),"Gameplay component changed: "+item.Key.GetType().Name);
        Check(mainTerrain.transform.position==terrainPose,"Terrain origin moved");
        Check(navCount==nav.Count,"Navigation surfaces not matched");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        var result=new{scene=Main,sectorMetres=28,protectedGameplayComponents=core.Count,treesRecomposed=changedTrees,navigationSurfaces=navCount,backup,sourceSceneMetaPreserved=true};
        File.WriteAllText(Log+"/main-integrated.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));
        return result;
    }
}
