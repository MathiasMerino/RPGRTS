using System.Reflection;using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class R3GuardianQA{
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
 await Wait(()=>f.GetComponent<WorldV10>().Ready,35,"World ready");f.SlotPath=Path.GetFullPath("Logs/Refinement112R3/guardian-working.json");File.Copy("Logs/Refinement112R3/assault-working.json",f.SlotPath,true);f.Director.SavePathOverride=f.SlotPath;Check(f.Continue(),"actual assault checkpoint copied");await Wait(()=>!f.Session.SettlementTravel.Pending,30,"base arrival");Check(S.Facts.Contains(WorldCampaignOperations.AssaultReport)&&!S.Facts.Contains(WorldCampaignOperations.BossFight),"actual pending Guardian");
 Check(f.Director.Execute("ration"),"native carried ration frees one slot");Check(f.GetComponent<DemoSettlementPanel>().SellItem("field-bow"),"native spare bow sale frees second reward slot");Check(WorldOperations.CanAdd(S,2),"two real bag slots for reward");
 foreach(var id in new[]{"cloth","traveller-boots","pilgrim-charm"})Check(f.Session.EquipItem(id),"native existing gear "+id);
 var rest=f.GetComponent<CampRestSystem>();int food=S.Food;if(rest.OpenBase()){if(rest.TryLongRest())Check(S.Food==food-2,"exact paid base rest");else rest.Close();}Check(S.Health==f.Session.HeroProfile.Health,"recovered hero");
 await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(WorldCampaignOperations.BossSupplies),"native four-food expedition supplied");Check(f.Director.Save(f.SlotPath),"save guardian preparation");File.Copy(f.SlotPath,"Logs/Refinement112R3/guardian-ready.json",true);
 await Land(false);dungeon.TestSeed=42;Check(dungeon.Travel(true),"native ruins travel");await Task.Delay(400);await Talk(WorldExpansionChapter.ShrineId);Check(S.Facts.Contains(WorldCampaignOperations.Shrine),"native shrine investigated");await Talk(WorldExpansionChapter.ShrineId);await Shot("guardian-live");await Fight(WorldCampaignOperations.BossFight,true);await Wait(()=>!f.Session.Paused,10,"earned level confirmed");await Shot("guardian-victory");Check(f.Director.Save(f.SlotPath),"save real Guardian victory");File.Copy(f.SlotPath,"Logs/Refinement112R3/guardian-won.json",true);
 Check(dungeon.Travel(false),"leave real ruins");await Land(true);await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(WorldCampaignOperations.Done),"native Chapter III reward");Check(S.Items.Any(i=>i.Id=="warden-sigil")&&S.Items.Any(i=>i.Id==EquipmentOperations.AdvancedWeapon(S.ClassId)),"real sigil and class weapon");int gold=S.Gold;await Talk(KingdomEvolutionChapter.LinkId,false);Check(S.Gold==gold,"report cannot pay twice");f.GetComponent<WorldExploration>().Close();Check(f.Director.Save(f.SlotPath)&&f.Continue(),"native save/load completed III");await Wait(()=>!f.Session.SettlementTravel.Pending,30,"reload base");Check(S.Facts.Count(x=>x==WorldCampaignOperations.Done)==1,"unique III fact retained");await Shot("chapter3-completed");
 return Write(null);
 }catch(Exception error){Write(error);throw;}finally{f.StopCoroutine(watcher);}}
 static object Write(Exception error){var result=new{success=error==null,passed=checks.Count,checks,error=error?.ToString(),objective=CampaignGuidance.Objective(S),health=S.Health,gold=S.Gold,food=S.Food,save=f.SlotPath,limits="Actual dwarf assault checkpoint copied. Native supplies/rest/equipment/combat/reward/save/load; fixed QA seed42 and interaction-only NavMesh warps. Hero turns use existing tactical test driver; real outcomes, no fabricated facts/resources/health. Not human input or balance certification."};File.WriteAllText("Logs/Refinement112R3/guardian-"+(error==null?"result":"failure-"+DateTime.UtcNow.ToString("HHmmss"))+".json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;}
}

