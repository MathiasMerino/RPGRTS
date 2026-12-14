using System.Reflection;using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class R3ChapterFourQA{
 static DemoFlow f;static PartyWorld party;static DungeonExpedition dungeon;static string stage;static readonly List<string> checks=new();static bool done;static Exception nativeError;
 static PrototypeState S=>f.Session.State;
 static void Check(bool b,string label){if(!b)throw new Exception(label+" · "+f.Session.LastMessage);checks.Add(label);}
 static async Task Wait(Func<bool> p,int seconds,string label){float end=Time.realtimeSinceStartup+seconds;while(!p()&&Time.realtimeSinceStartup<end)await Task.Delay(100);Check(p(),label);}
 static IEnumerator Drive(IEnumerator route){var stack=new Stack<IEnumerator>();stack.Push(route);while(stack.Count>0){bool more=false;object value=null;try{more=stack.Peek().MoveNext();if(more)value=stack.Peek().Current;}catch(Exception ex){nativeError=ex;break;}if(!more){stack.Pop();continue;}if(value is IEnumerator sub)stack.Push(sub);else yield return value;}done=true;}
 static async Task Native(string type,string method,params object[] args){done=false;nativeError=null;var t=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Aethernia.Tests.Editor."+type)).First(a=>a!=null);var m=t.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static);f.StartCoroutine(Drive((IEnumerator)m.Invoke(null,args)));await Wait(()=>done,60,type+"."+method);if(nativeError!=null)throw nativeError;}
 static async Task Talk(string id,bool confirm=true,bool alt=false){f.ExistingHud.ClosePanels();f.GetComponent<KingdomPanel>().Close();f.GetComponent<WorldExploration>().Close();await Native("WorldExpansion03ChapterDriver","Talk",f,id,confirm,alt);if(confirm)f.GetComponent<WorldExploration>().Close();}
 static async Task Land(bool enter){f.GetComponent<WorldExploration>().Close();f.GetComponent<KingdomPanel>().Close();await Wait(()=>!f.Session.Paused,8,"level modal acknowledged before travel");Check(f.Session.SettlementTravel.BeginTravel(enter),"native land travel "+enter);await Wait(()=>!f.Session.SettlementTravel.Pending&&S.InPlayerSettlement==enter,25,"regional arrival");}
 static async Task Base(){Check(dungeon.Travel(false),"leave ruins");await Land(true);Check(f.Director.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)),"camp reach");party.Regroup(f.Director.Hero.transform.position);}
 static async Task Recover()
 {
  for(int n=0;n<8;n++){
   bool allies=S.Companions.Any(c=>c.InParty&&c.Health<TroopProgression.Profile(c,party.Roles.Find(c.Role)).Health)||S.Army.Any(c=>c.Health<f.Director.Rts.DemoRules.Find(c.Role).Health);
   if(dungeon.RestHealing==0&&!allies)break;
   if(dungeon.RestHealing>0){await Wait(()=>S.Food>=dungeon.RestCost,180,"real food for rest");}
   if(dungeon.RestHealing>0&&dungeon.CanShortRest){Check(dungeon.TryShortRest(),"paid hero rest");await Wait(()=>!dungeon.Resting,14,"rest finished");}
   if(allies){await Wait(()=>S.Food>=4,180,"real food for group recovery");Check(dungeon.Rest(),"paid group rest");await Wait(()=>!dungeon.Resting,16,"group recovery");}
  }
 }
 static async Task Fight(string fact,bool boss=false)
 {
  var e=f.Director.Encounter;Check(e.GroupActive,"native RPG "+fact);float end=Time.realtimeSinceStartup+180;
  while(e.GroupActive&&Time.realtimeSinceStartup<end){
   var g=e.Group;if(!g.Current.Hostile){
    var target=g.Members.Where(m=>m.Hostile&&m.Health>0).OrderBy(m=>m.Id=="enemy-1"?0:1).FirstOrDefault();if(target!=null)e.SelectGroupTarget(target.Id);
    if(g.Current.Hero)await Native("WorldExpansion03CombatDriver","HeroTurn",f.Director,boss);
    else if(!party.OrderCompanions(CompanionOrder.Attack)){if(!e.GroupAttack())e.GroupGuard();e.GroupEnd();}
   }await Task.Delay(100);
  }
  Check(!e.GroupActive&&S.Health>0&&S.Facts.Contains(fact),"real victory "+fact);f.GetComponent<WorldExploration>().Close();
 }

 static async Task Shot(string name){bool captured=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/Refinement112R3/"+name+".png",1920,1080);captured=true;}f.StartCoroutine(Take());await Wait(()=>captured,12,"capture "+name);}
 static IEnumerator Levels(){while(true){var v=Object.FindAnyObjectByType<LevelCelebrationView>();if(v!=null&&v.ReadyToConfirm)v.ContinueButton.onClick.Invoke();yield return null;}}

 public static async Task<object> Run(){f=Object.FindAnyObjectByType<DemoFlow>();party=Object.FindAnyObjectByType<PartyWorld>();dungeon=Object.FindAnyObjectByType<DungeonExpedition>();var watcher=f.StartCoroutine(Levels());try{
 await Wait(()=>f.GetComponent<WorldV10>().Ready,35,"World ready");f.SlotPath=Path.GetFullPath("Logs/Refinement112R3/chapter4-working.json");File.Copy("Logs/Refinement112R3/guardian-working.json",f.SlotPath,true);f.Director.SavePathOverride=f.SlotPath;Check(f.Continue(),"actual III completion copied");await Wait(()=>!f.Session.SettlementTravel.Pending,30,"base arrival");Check(S.Facts.Contains(WorldCampaignOperations.Done)&&!S.Facts.Contains(MasterCampaignRules.Four),"native chapter IV pending");
 await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(MasterCampaignRules.Four),"native IV briefing");int productionTarget=MasterCampaignRules.ProductionTarget(S);var panel=f.GetComponent<DemoSettlementPanel>();if(S.Wood>=SettlementOperations.Capacity(S,f.Session.Settlement)-2)Check(panel.SellWood(),"native trade makes storage space");int farm=S.Buildings.FindIndex(b=>b.Id=="farm");Check(panel.SelectBuilding(farm),"existing farm selection");if(S.Buildings[farm].ProductionPaused)Check(panel.ToggleProduction(),"native farm enabled");if(KingdomOperations.Assigned(S,farm)==0)Check(KingdomOperations.Assign(S,f.Session.Settlement,farm),"native farm worker");
 while(S.Army.Count(a=>a.Health>0)+S.Kingdom.Training.Count<6)Check(panel.Recruit("swordsman"),"native paid additional defender");await Wait(()=>S.Army.Count(a=>a.Health>0)>=6,40,"six real trained troops");Check(f.GetComponent<KingdomEvolutionChapter>().AssignGuards(),"native surviving guards assigned");await Wait(()=>S.Demo.Produced>=productionTarget,90,"actual two production deliveries since briefing");int wood=S.Wood,food=S.Food;await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(MasterCampaignRules.Prepared)&&S.Wood<=wood&&S.Food<=food,"native IV supply delivery");var rest=f.GetComponent<CampRestSystem>();Check(rest.OpenBase()&&rest.TryLongRest(),"paid base rest before patrol");
 Check(f.Director.Save(f.SlotPath),"save IV supplies");File.Copy(f.SlotPath,"Logs/Refinement112R3/chapter4-ready.json",true);await Land(false);dungeon.TestSeed=42;Check(dungeon.Travel(true),"native ruins arrival");await Task.Delay(400);await Talk(MasterCampaignArc.PatrolId);await Shot("chapter4-patrol-live");await Fight(MasterCampaignRules.Evidence);Check(dungeon.Travel(false),"native ruins exit");await Land(true);await Wait(()=>!f.Session.Paused,10,"earned level closed");Check(f.Director.Save(f.SlotPath),"save IV patrol victory");File.Copy(f.SlotPath,"Logs/Refinement112R3/chapter4-patrol-won.json",true);await Shot("chapter4-patrol-won");return Write(null);
 }catch(Exception error){Write(error);throw;}finally{f.StopCoroutine(watcher);}}
 static object Write(Exception error){var result=new{success=error==null,passed=checks.Count,checks,error=error?.ToString(),objective=CampaignGuidance.Objective(S),save=f.SlotPath,limits="Native III completion copy; real IV briefing, two new physical production deliveries, native paid recruits/supplies/rest and patrol RPG. QA seed42 and interaction-only Warps. No artificial levels/facts/resources/health/victories. Defense and V not covered by this block."};File.WriteAllText("Logs/Refinement112R3/chapter4-"+(error==null?"result":"failure-"+DateTime.UtcNow.ToString("HHmmss"))+".json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;}
}
