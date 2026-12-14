using System;using System.IO;using System.Linq;using UnityEngine;using UnityEngine.AI;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Unity.AI.Navigation;using Aethernia;using Object=UnityEngine.Object;
public static class A21WorldFinish{
 public static object Inspect(){
 var root=GameObject.Find("Aethernia21 | residential courts");if(root==null)throw new Exception("No author root");
 return Newtonsoft.Json.JsonConvert.SerializeObject(root.GetComponentsInChildren<Collider>(true).Select(c=>new{c.name,c.enabled,c.isTrigger,type=c.GetType().Name}).ToArray());
 }
 public static object Run(){
 var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath)throw new Exception("Wrong scene");
 var root=GameObject.Find("Aethernia21 | residential courts");if(root==null)throw new Exception("No author root");
 foreach(Transform house in root.transform){
 if(!house.name.StartsWith("Cottage |"))continue;
 var colliders=house.GetComponentsInChildren<Collider>();if(colliders.Any(c=>c.name=="A21 physical footprint"))continue;
 var node=new GameObject("A21 physical footprint");node.transform.SetParent(house,false);
 var block=node.AddComponent<BoxCollider>();block.center=new Vector3(0,1.25f,0);block.size=new Vector3(5.6f,2.5f,6.4f);
 var modifier=node.AddComponent<NavMeshModifier>();modifier.overrideArea=true;modifier.area=1;
 }
 PrefabUtility.ApplyPrefabInstance(root,InteractionMode.AutomatedAction);Physics.SyncTransforms();
 var surface=Object.FindObjectsByType<NavMeshSurface>().Single(s=>s.name=="Baked Navigation");
 surface.BuildNavMesh();var newData=surface.navMeshData;
 const string nav="Assets/Art/Environments/Aethernia/Aethernia21/Navigation/Village21Collision.asset";
 if(AssetDatabase.LoadMainAssetAtPath(nav)!=null)throw new Exception("Do not repeat finish");
 AssetDatabase.CreateAsset(newData,nav);surface.RemoveData();surface.AddData();
 if(NavMesh.SamplePosition(new Vector3(-8,0,16),out _,.3f,NavMesh.AllAreas))throw new Exception("Still walkable under house");
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save failed");
 var data=new{houses=2,decorations=root.transform.childCount-4,villagerTints=Object.FindObjectsByType<VillagerAppearance>().Length,enemyVisual="Skeleton_Warrior",nav,scene=scene.path,footprint="5.6 x 6.4 m, 2.5m collision; 1 unit=m",previousAuthorCheck="Rejected missing physical footprint before saving main"};
 File.WriteAllText("Logs/Aethernia21/world-author.json",Newtonsoft.Json.JsonConvert.SerializeObject(data));return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}