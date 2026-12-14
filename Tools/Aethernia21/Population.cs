using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class A21Population{
 public static object Run(){return Newtonsoft.Json.JsonConvert.SerializeObject(new{
 npcs=Object.FindObjectsByType<InteractionPoint>().Select(p=>new{id=p.FactId,title=p.DisplayName,x=p.transform.position.x,z=p.transform.position.z,models=p.GetComponentsInChildren<CharacterVisualModel>(true).Select(m=>new{m.name,active=m.gameObject.activeInHierarchy,prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(m)}).ToArray()}).ToArray(),
 buildings=Object.FindObjectsByType<Renderer>().Select(r=>PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject)).Where(p=>p!=null&&p.activeInHierarchy&&(p.name.ToLower().Contains("house")||p.name.ToLower().Contains("market")||p.name.ToLower().Contains("cottage"))).Distinct().Select(p=>new{p.name,path=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p),x=p.transform.position.x,y=p.transform.position.y,z=p.transform.position.z}).Take(32).ToArray(),
 navigation=Object.FindObjectsByType<Unity.AI.Navigation.NavMeshSurface>().Select(s=>new{s.name,s.agentTypeID,s.useGeometry,s.layerMask,hasData=s.navMeshData!=null}).ToArray()
 });}
}