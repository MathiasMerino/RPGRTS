using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class V26Detail{
 public static object Run(){
 var cart=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==Chapter01Log.Wagon).transform.Find("Carreta de Elia");
 var c=cart.GetComponent<BoxCollider>();var o=cart.GetComponent<NavMeshObstacle>();
 var point=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==Chapter01Log.Mill);
 var near=Object.FindObjectsByType<Renderer>().Where(x=>Vector3.Distance(x.bounds.center,point.transform.position)<9).Select(x=>new{x.name,bounds=x.bounds.ToString(),parent=x.transform.parent?.name,prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(x)}).Take(18).ToArray();
 var mill=GameObject.Find("Rueda y canal del molino");
 return Newtonsoft.Json.JsonConvert.SerializeObject(new{cart=new{center=c.center.ToString(),size=c.size.ToString(),obstacleCenter=o.center.ToString(),obstacleSize=o.size.ToString()},mill=mill==null?null:new{pos=mill.transform.position.ToString(),children=mill.GetComponentsInChildren<Renderer>().Select(r=>new{r.name,bounds=r.bounds.ToString()}).ToArray()},near,warrior=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/LocalOnly/Tripo/WarriorHuman"}).Select(AssetDatabase.GUIDToAssetPath).ToArray()});
 }
}