using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class A21TutorialResume{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/gameplay-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 static async Task Wait(Func<bool> condition,string label){var end=Time.realtimeSinceStartup+15;while(!condition()&&Time.realtimeSinceStartup<end)await Task.Delay(75);Check(condition(),label);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();var guide=f.GetComponent<GuidedIntroduction>();var s=f.Session.State;var hero=f.Director.Hero;
 Check(guide.Step==3&&f.Session.SettlementTravel.InTerritory,"resume verified tutorial at management");
 // Fix the arranged fixture, matching the real camp briefing. Keep the failed fixture evidence.
 if(!s.Facts.Contains("demo-camp-secured"))s.Facts.Add("demo-camp-secured");s.Demo.Chapter=DemoChapter.Settlement;
 var centre=PlayerSettlementTravel.Origin+new Vector3(-7,0,5);var gold=s.Gold;var wood=s.Wood;
 Check(f.Director.Construction.Place(centre),"real townhall placed after valid camp setup");
 Check(s.Gold==gold-15&&s.Wood==wood-8,"confirmed building costs");
 f.Session.SetMode(PrototypeMode.Exploration);Check(hero.Warp(centre+Vector3.forward*2.3f),"approach actual structure");await Task.Delay(150);
 Check(f.Director.Construction.TrySelectNearest(),"select built structure to manage");await Wait(()=>guide.Step==4,"tutorial management stage");
 f.ExistingHud.ClosePanels();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Session.SettlementTravel.BeginTravel(false),"return to village");await Wait(()=>!f.Session.SettlementTravel.Pending,"return transfer");
 var war=f.Director.Rts;Check(war.BeginPreparation(hero),"RTS preparation");war.SelectAll();
 Check(war.Command(war.PreparationTarget,null,false),"actual formation move order");
 await Wait(()=>guide.Step==5,"tutorial RTS stage");
 await Wait(()=>war.PreparationStep>=2,"troops actually reached first preparation target");
 Check(!guide.Visible,"completed tutorial dismissed");
 war.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"existing save/load");
 Check(Enumerable.Range(0,5).All(i=>f.Session.State.Facts.Contains("tutorial21:"+i)),"five tutorial facts survive save/load");
 return "PASS five tutorial stages across actual actions; building costs / arrival / save-load. Earlier fixture lacked demo-camp-secured; no product rules bypassed.";
 }
}