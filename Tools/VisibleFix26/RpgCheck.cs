using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26RpgCheck{
 static void Check(bool b,string m){File.AppendAllText("Logs/VisibleFix26/rpg-races.txt",(b?"PASS ":"FAIL ")+m+"\n");if(!b)throw new Exception(m);}
 static async Task Wait(Func<bool> ready,string m,float seconds=10){var end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(60);Check(ready(),m);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/VisibleFix26/qa-racial-rpg.json");f.Director.SavePathOverride=f.SlotPath;
 var e=f.Director.Encounter;
 foreach(var race in new[]{"elf","dwarf"})foreach(var cls in new[]{"warrior","monk","mage"}){
 e.Clear();f.Director.Rts.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.StartNew("Combate "+race,cls,race),"new "+race+" "+cls);f.CompleteIntro();f.GetComponent<GuidedIntroduction>().Skip();
 Check(f.Director.Hero.Warp(new Vector3(-31,0,-12)),"safe free ground");
 Check(e.BeginAt(new Vector3(-31,0,-8.6f),42),"real turn combat begins");
 await Wait(()=>e.Battle?.Phase==TurnPhase.Player,"opening enemy turn resolved");
 var enemy=GameObject.Find("RPG Enemy");Check(e.TrySelect(enemy.GetComponentInChildren<Collider>()),"enemy selection");e.Approach();await Task.Delay(80);await Wait(()=>!f.Director.Hero.IsMoving,"tactical approach arrived");
 var previous=e.Battle.LastHeroResolution.Sequence;e.Attack();await Wait(()=>e.Battle.LastHeroResolution.Sequence>previous,"actual attack resolved");
 Check(e.Battle.LastHeroResolution.Accepted,"attack accepted "+race+" "+cls);
 var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;Check(model.GetComponent<RacialVisualIdentity>()?.RaceId==race,"racial model retained in RPG");
 f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(5);f.CameraRig.FocusOn((f.Director.Hero.transform.position+e.EnemyPosition)*.5f);await Task.Delay(300);
 if(cls=="warrior")foreach(var w in new[]{1920,1366}){bool done=false;IEnumerator Capture(){yield return DemoPlayerCapture.Save("Logs/VisibleFix26/rpg-"+race+"-"+w+".png",w,w==1920?1080:768);done=true;}f.StartCoroutine(Capture());await Wait(()=>done,"RPG capture "+race+" "+w);}
 }e.Clear();f.Session.SetMode(PrototypeMode.Exploration);return "PASS six racial models in actual main-scene turn combat, target, approach and accepted attack; not six complete campaigns";
 }
}