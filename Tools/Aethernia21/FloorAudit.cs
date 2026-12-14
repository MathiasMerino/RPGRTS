using System;using System.Linq;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class A21FloorAudit{
 public static object Run(){
 return Newtonsoft.Json.JsonConvert.SerializeObject(Object.FindObjectsByType<InteractionPoint>().Where(p=>p.transform.position.x>=-30&&p.transform.position.x<=-2&&p.transform.position.z>=-19&&p.transform.position.z<=9).Select(p=>{
 var t=Object.FindObjectsByType<Terrain>().First(x=>p.transform.position.x>=x.transform.position.x&&p.transform.position.x<=x.transform.position.x+x.terrainData.size.x);
 return new{p.FactId,p.DisplayName,y=p.transform.position.y,floor=t.SampleHeight(p.transform.position)+t.transform.position.y};}).ToArray());
 }
}