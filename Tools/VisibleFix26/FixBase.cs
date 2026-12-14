using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using Aethernia;using Object=UnityEngine.Object;
public static class V26FixBase{
 public static object Run(){
 if(Application.isPlaying||Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong Editor state");
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean main required");
 if(File.Exists("Logs/VisibleFix26/base-fixed.json"))return "Already applied";
 var wagon=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==Chapter01Log.Wagon).transform.Find("Carreta de Elia");
 var c=wagon.GetComponent<BoxCollider>();c.enabled=true;
 var obstacle=wagon.GetComponent<NavMeshObstacle>();obstacle.enabled=true;obstacle.carving=true;obstacle.carveOnlyStationary=true;
 PrefabUtility.RecordPrefabInstancePropertyModifications(c);PrefabUtility.RecordPrefabInstancePropertyModifications(obstacle);
 // A small interaction trigger remains reachable from the side; the visual floor is no longer navigable.
 var count=0;
 foreach(var point in Object.FindObjectsByType<InteractionPoint>().Where(p=>p.FactId=="ux02-guard"||p.FactId=="ux02-recruiter"||p.FactId=="demo-patrol")){
 var old=point.GetComponentsInChildren<CharacterVisualModel>(true);
 foreach(var m in old){m.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(m.gameObject);}
 var civil=point.FactId=="ux02-recruiter";
 var source=AssetDatabase.LoadAssetAtPath<GameObject>(civil?"Assets/LocalOnly/Tripo/VillagerMan/VillagerMan_Visual.prefab":"Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman_Visual.prefab");
 if(!CharacterVisualContract.CanUse(source,true,out var why))throw new Exception(why);
 var model=(GameObject)PrefabUtility.InstantiatePrefab(source,point.transform);
 model.GetComponent<CharacterVisualModel>().BindActor(point.GetComponent<ExplorationUnit>());
 // Preserve selection rings, hide the old prototype capsule renderer.
 foreach(var renderer in point.GetComponentsInChildren<Renderer>()){
 if(renderer.transform.IsChildOf(model.transform))continue;
 if(renderer.GetComponentInParent<CharacterVisualModel>()!=null)continue;
 if(renderer.name.StartsWith("Height ")||renderer.name==point.name){renderer.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
 }
 count++;
 }
 Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 var result=new{cartCollider=c.enabled,cartCarving=obstacle.enabled&&obstacle.carving,replacedNpcModels=count};
 File.WriteAllText("Logs/VisibleFix26/base-fixed.json",Newtonsoft.Json.JsonConvert.SerializeObject(result));return Newtonsoft.Json.JsonConvert.SerializeObject(result);
 }
}