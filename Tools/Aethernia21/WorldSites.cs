using System;using System.Linq;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class A21WorldSites{
 public static object Run(){var npcs=Object.FindObjectsByType<InteractionPoint>();var world=Object.FindAnyObjectByType<WorldExploration>();
 return Newtonsoft.Json.JsonConvert.SerializeObject(Enumerable.Range(0,10).SelectMany(i=>Enumerable.Range(0,5).Select(j=>new Vector3(-18+i*5,0,12+j*4))).Where(p=>{
 if(npcs.Any(n=>Vector3.Distance(n.transform.position,p)<6))return false;
 if(world.RoutePoints.Any(r=>r!=null&&Vector3.Distance(r.position,p)<4))return false;
 if(!NavMesh.SamplePosition(p,out var h,.5f,NavMesh.AllAreas))return false;
 return Physics.OverlapBox(h.position+Vector3.up*2,new Vector3(3.5f,1.7f,4.2f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore).Length==0;
 }).Select(p=>new{x=p.x,z=p.z}).Take(20).ToArray());}
}