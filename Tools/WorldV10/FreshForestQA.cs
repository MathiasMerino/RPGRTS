using System;using System.IO;using System.Threading.Tasks;using UnityEngine;using Aethernia;
public static class V10FreshForest
{
 static async Task Wait(Func<bool> p){float end=Time.realtimeSinceStartup+40;while(!p()&&Time.realtimeSinceStartup<end)await Task.Delay(80);if(!p())throw new Exception("Native world loading timeout");}
 public static async Task<object> Snapshot()
 {
  var f=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();var w=f.GetComponent<WorldV10>();await Wait(()=>w.Ready);
  f.SlotPath=Path.GetFullPath("Logs/WorldV10/forest-boot-source.json");File.Copy("Logs/WorldV10/continuous-campaign.json",f.SlotPath,true);f.Director.SavePathOverride=f.SlotPath;
  if(!f.Continue())throw new Exception("Final save load");await Wait(()=>!f.Session.SettlementTravel.Pending);
  if(f.Session.State.InPlayerSettlement){if(!f.Session.SettlementTravel.BeginTravel(false))throw new Exception("Leave settlement");await Wait(()=>!f.Session.SettlementTravel.Pending);}
  if(!w.TravelForest(true)||!f.Director.Hero.TryMoveTo(new Vector3(0,0,65)))throw new Exception("Native forest travel/movement");await Wait(()=>!f.Director.Hero.IsMoving);
  if(!f.Director.Save(f.SlotPath))throw new Exception("Native forest save");return new{save=f.SlotPath,position=f.Session.State.HeroPosition.ToString(),nativeFinal=f.Session.HasFact(MasterCampaignRules.Victory)};
 }
}