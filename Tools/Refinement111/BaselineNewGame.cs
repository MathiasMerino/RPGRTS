using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class R111BaselineNew
{
 static DemoFlow f;static bool done;static Exception error;static string stage;
 static IEnumerator Drive(IEnumerator route){var stack=new Stack<IEnumerator>();stack.Push(route);while(stack.Count>0){bool more=false;object value=null;try{more=stack.Peek().MoveNext();if(more)value=stack.Peek().Current;}catch(Exception ex){error=ex;break;}if(!more){stack.Pop();continue;}if(value is IEnumerator sub)stack.Push(sub);else yield return value;}done=true;}
 public static async Task<object> ChapterOne()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();if(!Application.isPlaying||f.GetComponent<WorldV10>()?.Ready!=true)throw new Exception("MAIN Play/regions not ready");
  var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Aethernia.Tests.Editor.Chapter01Tests")).FirstOrDefault(t=>t!=null);
  if(type==null)throw new Exception("Native Chapter I test assembly missing");
  var method=type.GetMethod("Route",BindingFlags.NonPublic|BindingFlags.Static);done=false;error=null;stage="chapter1-native";
  f.StartCoroutine(Drive((IEnumerator)method.Invoke(null,new object[]{"warrior",true,false})));
  float deadline=Time.realtimeSinceStartup+600;while(!done&&Time.realtimeSinceStartup<deadline)await Task.Delay(200);
  if(!done)error=new TimeoutException("Native Chapter I route");if(error!=null){Write(false);throw error;}
  if(!f.Session.Chapter01.IsComplete)throw new Exception("Chapter I not completed");
  f.SlotPath=Path.GetFullPath("Logs/Refinement111/continuous-campaign.json");f.Director.SavePathOverride=f.SlotPath;
  if(!f.Director.Save(f.SlotPath))throw new Exception("Native continuous checkpoint failed");stage="chapter1-complete";return Write(true);
 }
 static object Write(bool success)
 {
  var s=f.Session.State;var data=new{success,stage,slot=f.SlotPath,s.ClassId,s.RaceId,s.Health,s.Gold,s.Wood,s.Food,phase=CampaignGuidance.Phase(s),error=error?.ToString(),limits="New game, native Chapter I route. QA warps from the existing test for dialogue reach; no injected resources/facts/health/victories. Later chapters pending."};
  File.WriteAllText("Logs/Refinement111/continuous-route.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));return data;
 }
}