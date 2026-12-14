using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class A21TutorialRtsCheck{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/gameplay-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 static async Task Wait(Func<bool> ready,string s){var end=Time.realtimeSinceStartup+20;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(75);Check(ready(),s);}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();var s=f.Session.State;var g=f.GetComponent<GuidedIntroduction>();
 Check(g.Step==4,"resume already verified move/talk/collect/build tutorial");
 // Prior tests deliberately arranged prerequisites rather than replay Chapter I.
 // Match the completed arrival fact required by the existing return journey.
 if(!s.Facts.Contains(PlayerSettlementTravel.Arrived))s.Facts.Add(PlayerSettlementTravel.Arrived);
 f.GetComponent<KingdomPanel>()?.Close();f.ExistingHud.ClosePanels();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Session.SettlementTravel.BeginTravel(false),"return accepted with consistent arrival fixture");
 await Wait(()=>!f.Session.SettlementTravel.Pending,"return transfer");
 var war=f.Director.Rts;Check(war.BeginPreparation(f.Director.Hero),"real RTS preparation");war.SelectAll();
 Check(war.Command(war.PreparationTarget,null,false),"accepted actual formation command");
 await Wait(()=>g.Step==5,"tutorial RTS action acknowledged");
 await Wait(()=>war.PreparationStep>=2,"real troops reached preparation target");
 Check(!g.Visible,"completed tutorial hides");
 war.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"save/load current gameplay");
 Check(Enumerable.Range(0,5).All(i=>f.Session.State.Facts.Contains("tutorial21:"+i)),"five tutorial facts persisted");
 return "PASS all 5 tutorial actions, real RTS arrival and save/load; chapter prerequisites arranged, not full story replay";
 }
}