using System;using System.Linq;using UnityEngine;using UnityEngine.AI;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21NavProbe {
 public static object Run(){
 var w=Object.FindAnyObjectByType<RtsBattleController>();var t=NavMesh.CalculateTriangulation();
 return Newtonsoft.Json.JsonConvert.SerializeObject(new{bounds=new Bounds(t.vertices[0],Vector3.zero).ToString(),terrain=Object.FindObjectsByType<Terrain>().Select(x=>new{pos=x.transform.position,size=x.terrainData.size}).ToArray(),
 spots=Enumerable.Range(0,6).Select(i=>{var p=w.ArenaOffset+new Vector3(6,0,11+i*.9f);var ok=NavMesh.SamplePosition(p,out var h,4,NavMesh.AllAreas);
 var ray=Physics.RaycastAll(p+Vector3.up*12,Vector3.down,24,~0,QueryTriggerInteraction.Ignore).OrderBy(x=>x.distance).Select(x=>new{name=x.collider.name,y=x.point.y}).ToArray();
 return new{x=p.x,z=p.z,ok,nav=ok?h.position:Vector3.zero,ray};}).ToArray()},new Newtonsoft.Json.JsonSerializerSettings{ReferenceLoopHandling=Newtonsoft.Json.ReferenceLoopHandling.Ignore});
 }
}