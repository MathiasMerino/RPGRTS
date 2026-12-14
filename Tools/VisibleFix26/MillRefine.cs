using System;using System.Linq;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class V26MillRefine{
 public static object Inspect(){
 var house=GameObject.Find("Casa junto a los cultivos");return house==null?"house not found":string.Join("\n",house.GetComponentsInChildren<Renderer>().Select(r=>r.name+" "+r.bounds));
 }
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean stopped main required");
 var mill=GameObject.Find("V26 | Windmill of the frontier");mill.transform.position=new Vector3(14,0,-19);
 var p=Object.FindObjectsByType<InteractionPoint>().Single(x=>x.FactId==Chapter01Log.Mill);p.transform.position=new Vector3(14,.02f,-21.65f);
 var s=Object.FindObjectsByType<NavMeshSurface>().Single(x=>x.name=="Baked Navigation");
 s.BuildNavMesh();AssetDatabase.CreateAsset(s.navMeshData,"Assets/Art/Environments/Aethernia/VisibleFix26/Navigation/VillageComposed.asset");s.RemoveData();s.AddData();
 if(!NavMesh.SamplePosition(p.transform.position,out var hit,.7f,NavMesh.AllAreas))throw new Exception("Mill approach invalid");p.transform.position=hit.position;
 PrefabUtility.RecordPrefabInstancePropertyModifications(mill.transform);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();return "Mill repositioned to independent silhouette; own navigation rebaked; existing farmhouse retained";
 }
}