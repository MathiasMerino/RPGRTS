using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class PF27RtsCheck{
 static void Check(bool b,string s){File.AppendAllText("Logs/PresentationFix27/rts-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/PresentationFix27/qa-rts-final.json");f.Director.SavePathOverride=f.SlotPath;
 Check(Application.isPlaying&&f.StartNew("QA RTS21","warrior","human"),"isolated new game");f.CompleteIntro();await Task.Delay(400);
 var war=f.Director.Rts;var before=f.Director.Hero.transform.position;
 var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="QA deliberate deployment obstruction";blocker.transform.position=war.ArenaOffset+new Vector3(-12,.9f,11);blocker.transform.localScale=new Vector3(1,1.8f,1);Physics.SyncTransforms();
 Check(!war.BeginWithHero(f.Director.Hero),"blocked deployment rejected");
 Check(!war.Active&&f.Session.Mode==PrototypeMode.Exploration&&Vector3.Distance(before,f.Director.Hero.transform.position)<.001f,"blocked keeps world mode and hero");
 Object.Destroy(blocker);await Task.Delay(100);Physics.SyncTransforms();
 Check(war.BeginWithHero(f.Director.Hero),"free raised-terrain deployment accepted");
 var statuses=new System.Collections.Generic.List<RtsUnitStatus>();war.CopyStatus(statuses);
 Check(statuses.All(s=>s.Unit.Agent.isOnNavMesh),"all deployed agents on navmesh");
 Check(war.Allies>=1&&war.Enemies==6,"both sides present");
 File.WriteAllText("Logs/PresentationFix27/rts-after.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{allies=war.Allies,enemies=war.Enemies,positions=statuses.Select(s=>new{s.Team,x=s.Unit.transform.position.x,y=s.Unit.transform.position.y,z=s.Unit.transform.position.z}).ToArray()}));
 Check(f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model.SwordVisible,"actual equipped hero sword in RTS");war.Clear();f.Session.SetMode(PrototypeMode.Exploration);Check(f.Director.Hero.Warp(before),"hero restored");
 return "PASS blocked atomic rejection / free raised terrain / agents on navmesh";
 }
}