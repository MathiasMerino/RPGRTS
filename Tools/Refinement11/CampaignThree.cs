using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class V11CampaignThree
{
 static DemoFlow f;static PartyWorld party;static DungeonExpedition dungeon;static string stage;static readonly List<string> checks=new();static bool done;static Exception nativeError;
 static PrototypeState S=>f.Session.State;
 static void Check(bool b,string label){if(!b)throw new Exception(label+" · "+f.Session.LastMessage);checks.Add(label);}
 static async Task Wait(Func<bool> p,int seconds,string label){float end=Time.realtimeSinceStartup+seconds;while(!p()&&Time.realtimeSinceStartup<end)await Task.Delay(100);Check(p(),label);}
 static IEnumerator Drive(IEnumerator route){var stack=new Stack<IEnumerator>();stack.Push(route);while(stack.Count>0){bool more=false;object value=null;try{more=stack.Peek().MoveNext();if(more)value=stack.Peek().Current;}catch(Exception ex){nativeError=ex;break;}if(!more){stack.Pop();continue;}if(value is IEnumerator sub)stack.Push(sub);else yield return value;}done=true;}
 static async Task Native(string type,string method,params object[] args){done=false;nativeError=null;var t=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Aethernia.Tests.Editor."+type)).First(a=>a!=null);var m=t.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static);f.StartCoroutine(Drive((IEnumerator)m.Invoke(null,args)));await Wait(()=>done,60,type+"."+method);if(nativeError!=null)throw nativeError;}
 static async Task Talk(string id,bool confirm=true,bool alt=false){f.ExistingHud.ClosePanels();f.GetComponent<KingdomPanel>().Close();f.GetComponent<WorldExploration>().Close();await Native("WorldExpansion03ChapterDriver","Talk",f,id,confirm,alt);if(confirm)f.GetComponent<WorldExploration>().Close();}
 static async Task Land(bool enter){f.GetComponent<WorldExploration>().Close();f.GetComponent<KingdomPanel>().Close();Check(f.Session.SettlementTravel.BeginTravel(enter),"native land travel "+enter);await Wait(()=>!f.Session.SettlementTravel.Pending&&S.InPlayerSettlement==enter,25,"regional arrival");}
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
 static async Task Build(string id,Vector3 local)
 {
  if(S.Buildings.Any(b=>b.Id==id))return;var panel=f.GetComponent<DemoSettlementPanel>();Check(panel.SelectBlueprint(id),"blueprint "+id);
  var c=f.Director.Construction;var target=PlayerSettlementTravel.Origin+local;
  bool Valid(Vector3 at){var local=at-PlayerSettlementTravel.Origin;return c.CanPlace(at)&&!(local.x< -6&&Mathf.Abs(local.z+8)<3.1f||local.x< -14.5f&&Mathf.Abs(local.z+5)<2.6f);} if(!Valid(target)){var candidates=from x in Enumerable.Range(-3,7) from z in Enumerable.Range(-3,7) let p=PlayerSettlementTravel.Origin+new Vector3(x*4,0,z*4) orderby Vector3.Distance(p,target) select p;foreach(var candidate in candidates)if(Valid(candidate)){target=candidate;break;}}
  Check(c.Place(target),"placed "+id);f.Director.Execute("explore");await Task.Delay(100);
 }
 static async Task Ruins(){await Land(false);dungeon.TestSeed=42;Check(dungeon.Travel(true),"native ruins entry");await Task.Delay(300);}
 static void Record(string name){stage=name;Check(f.Director.Save(f.SlotPath),"native checkpoint "+name);File.Copy(f.SlotPath,"Logs/Refinement11/checkpoint-"+name+".json",true);Write(null);}
 static object Write(Exception error){var report=new{success=error==null,stage,checks=checks.Count,passed=checks,S.Gold,S.Wood,S.Food,S.Health,level=S.HeroLevel,realm=S.Kingdom.Level,error=error?.ToString(),slot=f.SlotPath,limits="Continues the new-game I–II V10 save. Native costs, production, paid rest, construction, fights and rewards; QA warps only for NPC reach. No resource/fact/health/victory injection."};File.WriteAllText("Logs/Refinement11/chapter3-route.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));return report;}
 public static async Task<object> Run()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();party=Object.FindAnyObjectByType<PartyWorld>();dungeon=Object.FindAnyObjectByType<DungeonExpedition>();checks.Clear();
  try{
   Check(S.Facts.Contains(WorldCampaignOperations.ScoutReward),"new-game chain reached III");f.Director.Execute("explore");Record("chapter3-start");
   if(!S.Facts.Contains(WorldCampaignOperations.ConvoyClaimed)){
   await Talk(WorldExpansionChapter.ScoutId);Check(S.Facts.Contains(WorldCampaignOperations.Convoy),"convoy accepted");
   dungeon.TestSeed=42;Check(dungeon.Travel(true),"enter convoy ruins");await Task.Delay(250);
   await Talk(WorldExpansionChapter.ConvoyId);await Talk(WorldExpansionChapter.ConvoyId);await Fight(WorldCampaignOperations.ConvoyFight);
   await Talk(WorldExpansionChapter.ConvoyId,false);var world=f.GetComponent<WorldExploration>();Check(world.AlternativeButton.gameObject.activeSelf,"convoy choice");world.AlternativeButton.onClick.Invoke();world.Close();Check(S.Facts.Contains(WorldCampaignOperations.ConvoyClaimed),"convoy resolved");Record("convoy");
   await Base();}
   for(int i=0;i<3&&S.Kingdom.WorkCompleted<3;i++){await Talk(KingdomManagementOperations.Depot);await Talk(KingdomManagementOperations.Supplies);await Talk(KingdomManagementOperations.Depot);}
   await Build("house",new Vector3(-10,0,-8));await Build("farm",new Vector3(-8,0,5));await Build("warehouse",new Vector3(3,0,10));
   int farm=S.Buildings.FindIndex(b=>b.Id=="farm");var panel=f.GetComponent<DemoSettlementPanel>();Check(panel.SelectBuilding(farm),"farm selection");
   if(S.Buildings[farm].ProductionPaused)Check(panel.ToggleProduction(),"farm enabled");while(KingdomOperations.Assigned(S,farm)<3&&S.Kingdom.Residents.Any(r=>r.Building<0))Check(KingdomOperations.Assign(S,f.Session.Settlement,farm),"real farm worker");
   if(S.Kingdom.Level==1)Check(f.GetComponent<KingdomPanel>().PromoteRealm(),"paid realm level2");
   foreach(var b in S.Buildings.Where(b=>b.Id=="townhall"||b.Id=="barracks"||b.Id=="farm").Where(b=>b.Level==1))Check(KingdomOperations.Upgrade(S,f.Session.Settlement,b),"paid building upgrade "+b.Id);
   if(S.Kingdom.Level<3){await Wait(()=>KingdomEvolutionOps.CanFortify(S,f.Session.Settlement),240,"real resources and production for fortification");Check(f.GetComponent<KingdomPanel>().PromoteRealm(),"paid realm level3");}
   await Build("palisade",new Vector3(10,0,-4));
   while(S.Army.Count(c=>c.Health>0)+S.Kingdom.Training.Count<3){await Wait(()=>S.Food>=f.Session.Settlement.FoodCost("swordsman"),180,"real food for recruit");Check(panel.Recruit("swordsman"),"paid third guard");}
   await Wait(()=>S.Army.Count(c=>c.Health>0)>=3,40,"three trained guards");Check(f.GetComponent<KingdomEvolutionChapter>().AssignGuards(),"three guards assigned");
   if(S.Accessory!="warden-sigil"&&EquipmentOperations.ForgeSigil(S))Check(f.Session.EquipItem("warden-sigil"),"native crafted sigil");
   await Recover();Record("realm3");
   var arc=f.GetComponent<KingdomEvolutionChapter>();Check(arc.BeginDefense(),"native two-wave assault");var war=f.Director.Rts;war.SetCampaignFormation(1);war.SelectAll();Check(war.Command(war.DefensePost,null,false),"deployment order");await Wait(()=>!war.Preparing,25,"deployment arrives");
   var statuses=new List<RtsUnitStatus>();float deadline=Time.realtimeSinceStartup+100;
   while(war.Active&&Time.realtimeSinceStartup<deadline){war.CopyStatus(statuses);var enemy=statuses.FirstOrDefault(u=>u.Team==1&&u.Health>0&&u.Unit!=null&&u.Unit.gameObject.activeInHierarchy);if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction(S.Health<12?"recover":"technique");}await Task.Delay(350);}
   Check(!war.Active&&war.LastResolvedVictory==true,"two-wave victory");await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(WorldCampaignOperations.AssaultReport),"assault reported");
   await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(WorldCampaignOperations.BossSupplies),"paid guardian supplies");await Recover();Record("guardian-ready");
   await Ruins();await Talk(WorldExpansionChapter.ShrineId);await Talk(WorldExpansionChapter.ShrineId);await Fight(WorldCampaignOperations.BossFight,true);
   await Base();await Talk(KingdomEvolutionChapter.LinkId);Check(S.Facts.Contains(WorldCampaignOperations.Done),"chapter III rewarded");
   Record("chapter3-complete");return Write(null);
  }catch(Exception e){Write(e);throw;}
 }
public static async Task<object> Resume()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Refinement11/continuous-campaign.json");f.Director.SavePathOverride=f.SlotPath;
  Check(f.Continue(),"resume continuous native checkpoint");f.Session.Paused=false;await Wait(()=>f.GetComponent<WorldV10>().Ready&&!f.Session.SettlementTravel.Pending,40,"loaded campaign regions");return await Run();
 }
}