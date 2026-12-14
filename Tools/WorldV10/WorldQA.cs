using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class WorldV10QA
{
 static readonly List<string> checks=new();static DemoFlow f;static WorldV10 world;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label+" · "+f?.Session.LastMessage);checks.Add(label);}
 static async Task Wait(Func<bool> condition,string label,int seconds=25){float end=Time.realtimeSinceStartup+seconds;while(!condition()&&Time.realtimeSinceStartup<end)await Task.Delay(70);Check(condition(),label);}
 static async Task Interact(string key)
 {
  var point=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId=="v10:"+key);
  var hero=f.Director.Hero;Check(hero.TryMoveTo(point.transform.position+Vector3.back*1.25f),"path requested "+key);
  await Wait(()=>!hero.IsMoving,"arrived "+key);Physics.SyncTransforms();
  Check(point.TryInteract(hero,f.Session),"physical interaction "+key);
 }
 public static async Task<object> Forest()
 {
  checks.Clear();f=Object.FindAnyObjectByType<DemoFlow>();world=f.GetComponent<WorldV10>();Check(Application.isPlaying&&world!=null,"MAIN with WorldV10");
  try{
   await Wait(()=>world.Ready||world.LoadError!="","region load completes");Check(world.Ready,"five additive scenes loaded");
   Check(Object.FindObjectsByType<WorldRegionScene>(FindObjectsInactive.Include).Length==5,"five region roots");
   f.SlotPath=Path.GetFullPath("Logs/WorldV10/forest-qa.json");f.Director.SavePathOverride=f.SlotPath;
   Check(f.StartNew("QA V10","warrior","human"),"native new game");f.CompleteIntro();f.Session.Paused=false;f.GetComponent<GuidedIntroduction>().Skip();await Task.Delay(500);
   Check(Object.FindObjectsByType<AudioDirector>().Length==1,"one AudioDirector");
   var s=f.Session.State;int gold=s.Gold,wood=s.Wood,food=s.Food;
   Check(world.TravelForest(true),"forest gateway");await Wait(()=>world.Region==1,"forest active");
   Check(Object.FindObjectsByType<WorldRegionScene>(FindObjectsInactive.Include).Count(r=>r.Visuals.activeInHierarchy)==1,"only forest geometry active");
   Check(NavMesh.SamplePosition(new Vector3(0,0,55),out _,.7f,NavMesh.AllAreas),"forest navigation");
   var a=AudioDirector.Instance;await Wait(()=>a.CurrentAmbience==world.Library.AmbienceForest,"forest ambience");
   await Interact("forest:tracks");await Interact("forest:herbs");await Interact("forest:watch");
   Check(world.Has("forest:done"),"activity complete");Check(s.Gold==gold+8&&s.Wood==wood+3&&s.Food==food+2,"correct unique reward");
   Check(!f.Session.CompleteInteraction("v10:forest:watch","Reintento"),"repeat rejected");Check(s.Gold==gold+8,"no duplicate reward");
   Check(f.Director.Save(f.SlotPath)&&f.Continue(),"save continue forest");await Task.Delay(500);Check(world.Has("forest:done")&&world.Region==1,"region progress restored");
   Check(world.TravelForest(false),"return village");await Wait(()=>world.Region==0,"village restored");
   Check(f.Session.State.RaceId=="human"&&f.Session.State.ClassId=="warrior","identity preserved");return Write(null);
  }catch(Exception e){Write(e);throw;}
 }
 static object Write(Exception e){var result=new{success=e==null,checks=checks.Count,passed=checks,error=e?.ToString(),limits="New-game forest movement/interactions/audio/save. Not chapters II–V, visual acceptance or FPS."};File.WriteAllText("Logs/WorldV10/forest-qa-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;}
}