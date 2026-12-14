using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class V26Inspect {
 public static object Run(){
 var ids=new[]{Chapter01Log.Wagon,Chapter01Log.Mill,"ux02-guard","ux02-recruiter","demo-patrol",Chapter01Log.Commander};
 var items=Object.FindObjectsByType<InteractionPoint>().Where(p=>ids.Contains(p.FactId)).Select(p=>new{id=p.FactId,p.name,pos=p.transform.position.ToString(),
 colliders=p.GetComponentsInChildren<Collider>(true).Select(c=>new{c.name,type=c.GetType().Name,c.enabled,c.isTrigger,bounds=c.bounds.ToString()}).ToArray(),
 obstacles=p.GetComponentsInChildren<NavMeshObstacle>(true).Select(o=>new{o.name,o.enabled,o.carving}).ToArray(),
 models=p.GetComponentsInChildren<CharacterVisualModel>(true).Select(m=>new{m.name,active=m.gameObject.activeInHierarchy,prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(m)}).ToArray(),
 renderers=p.GetComponentsInChildren<Renderer>(true).Where(x=>x.gameObject.activeInHierarchy).Select(x=>new{x.name,box=x.bounds.ToString(),prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(x)}).Take(12).ToArray()
 }).ToArray();
 var data=new{scene=SceneManager.GetActiveScene().path,dirty=SceneManager.GetActiveScene().isDirty,playing=Application.isPlaying,items};
 Directory.CreateDirectory("Logs/VisibleFix26");File.WriteAllText("Logs/VisibleFix26/inspection.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
 return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}