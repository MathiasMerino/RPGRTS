using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;
public static class V10BootQA
{
 public static async Task<object> Run()
 {
  var f=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();var w=f.GetComponent<WorldV10>();bool before=w.Ready;
  var source="Logs/WorldV10/forest-boot-source.json";if(!PrototypeSaveStore.Load(source,f.Session.Rules,out var saved))throw new Exception("Real forest snapshot invalid");
  if(!NavMesh.SamplePosition(saved.HeroPosition,out _,.5f,NavMesh.AllAreas))throw new Exception("Forest navigation unavailable before Continue");
  f.SlotPath=Path.GetFullPath("Logs/WorldV10/forest-boot-working.json");File.Copy(source,f.SlotPath,true);f.Director.SavePathOverride=f.SlotPath;
  if(!f.Continue())throw new Exception(f.Session.LastMessage);
  float until=Time.realtimeSinceStartup+25;while((!w.Ready||!f.IsPlaying)&&Time.realtimeSinceStartup<until)await Task.Delay(70);
  if(!w.Ready||Vector3.Distance(f.Director.Hero.transform.position,saved.HeroPosition)>.5f||w.Region!=1)throw new Exception("Forest continuation did not restore location");
  var surfaces=UnityEngine.Object.FindObjectsByType<Unity.AI.Navigation.NavMeshSurface>();if(surfaces.Any(s=>s.name.Contains("BOSQUE")&&s.enabled))throw new Exception("Duplicate forest NavMesh registration");
  var result=new{success=true,readyBeforeContinue=before,forestNavigationBeforeContinue=true,restored=f.Director.Hero.transform.position.ToString(),region=w.Region,duplicateForestSurface=false,limits="Fresh Editor Play from an actual forest save. Standalone boot is checked separately."};
  File.WriteAllText("Logs/WorldV10/forest-boot-editor.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }
}