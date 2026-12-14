using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static partial class VisualWorld06Author
    {
        public static void CreateComparison()
        {
            BuildLibrary();EnvironmentMaterials.Folder("Assets/01_Scenes/02_SUPPORT");
            if(File.Exists(Comparison))throw new InvalidOperationException("Comparison already authored; preserve it.");
            if(!AssetDatabase.CopyAsset(Chapter01Flow.ScenePath,Comparison))throw new InvalidOperationException("Could not copy protected scene.");
            var scene=EditorSceneManager.OpenScene(Comparison);
            var flow=Object.FindAnyObjectByType<DemoFlow>();flow.SetLocalSaveFile("visual-comparison-v06-v1.json");
            var before=EnvironmentPhysicsSnapshot.Capture(scene);
            DressVillage(flow,true);var after=EnvironmentPhysicsSnapshot.Capture(scene);
            if(before!=after)throw new InvalidOperationException("Visual comparison changed authoritative colliders.");
            File.WriteAllText(VisualWorld06Inspection.Evidence+"/comparison-physics.txt",after);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("P2_VWE06_COMPARISON scene="+Comparison+" original_physics=IDENTICAL");
        }
        private static void DressVillage(DemoFlow flow,bool comparison)
        {
            if(GameObject.Find("VWE06 · visual world")!=null)throw new InvalidOperationException("Art already applied.");
            var library=AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset");
            var art=new GameObject("VWE06 · visual world");
            var context=flow.gameObject.AddComponent<VisualWorld06Context>();context.Library=library;context.Flow=flow;context.Comparison=comparison;
            foreach(var at in new[]{new Vector3(8.3f,0,3.0f),new Vector3(15.3f,0,2.5f),new Vector3(-16.5f,0,-8.1f)})
                Place(library,"barrel",art.transform,at,.80f);
            Place(library,"logpile",art.transform,new Vector3(8.2f,0,7.3f),.65f,90);
            Place(library,"wheelbarrow",art.transform,new Vector3(7.7f,0,3.5f),1);
            Place(library,"sack",art.transform,new Vector3(14.5f,0,2.0f),1.3f);
            Place(library,"apples",art.transform,new Vector3(1.5f,.55f,-8.6f),1);
            var random=new System.Random(6061);
            var anchors=new[]{new Vector3(-18,0,-5),new Vector3(-18,0,-11),new Vector3(-12,0,-10.4f),new Vector3(-6,0,-8.5f),
                new Vector3(3,0,-9.7f),new Vector3(10,0,-7),new Vector3(12,0,0),new Vector3(3,0,10),new Vector3(10,0,10)};
            foreach(var anchor in anchors)
            {
                for(var i=0;i<9;i++)
                {
                    var at=anchor+new Vector3((float)random.NextDouble()*1.6f-.8f,0,(float)random.NextDouble()*1.6f-.8f);
                    var id=i==0?"fern":i%3==0?"flower":"grass";var scale=i==0?.75f:1.1f+(float)random.NextDouble()*.7f;
                    Place(library,id,art.transform,Ground(at),scale,random.Next(360));
                }
            }
            RestyleVillageTimber(library);
            var atmosphere=Object.FindAnyObjectByType<RegionalAtmosphere>();
            if(atmosphere!=null)atmosphere.UseAuthoredOutdoorLighting=true;
            var sun=Object.FindObjectsByType<Light>().FirstOrDefault(l=>l.type==LightType.Directional);
            if(sun!=null){sun.intensity=1.18f;sun.color=new Color(1,.92f,.80f);sun.shadows=LightShadows.Soft;sun.shadowStrength=.82f;}
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.54f,.61f,.69f);
            RenderSettings.ambientEquatorColor=new Color(.36f,.37f,.31f);RenderSettings.ambientGroundColor=new Color(.20f,.19f,.15f);
            EditorUtility.SetDirty(flow);EditorUtility.SetDirty(context);if(atmosphere!=null)EditorUtility.SetDirty(atmosphere);
        }
        private static Vector3 Ground(Vector3 at)
        {
            foreach(var t in Terrain.activeTerrains)
                if(at.x>=t.transform.position.x&&at.x<=t.transform.position.x+t.terrainData.size.x&&at.z>=t.transform.position.z&&at.z<=t.transform.position.z+t.terrainData.size.z)
                {
                    var c=t.GetComponent<TerrainCollider>();if(c!=null&&c.enabled){at.y=t.SampleHeight(at)+t.transform.position.y;break;}
                }
            return at;
        }
        private static GameObject Place(VisualWorld06Library library,string id,Transform parent,Vector3 at,float scale=1,float yaw=0)
        {
            var prefab=library.Find(id)??throw new InvalidOperationException("Missing art "+id);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);go.transform.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));go.transform.localScale*=scale;return go;
        }
    }
}
