using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class V10ActivitiesQA
{
 static DemoFlow f;static WorldV10 w;static DungeonExpedition dungeon;static readonly List<string> checks=new();
 static void Check(bool ok,string label){if(!ok)throw new Exception(label+" · "+f.Session.LastMessage);checks.Add(label);}
 static async Task Wait(Func<bool> condition,string label,int seconds=30){float end=Time.realtimeSinceStartup+seconds;while(!condition()&&Time.realtimeSinceStartup<end)await Task.Delay(80);Check(condition(),label);}
 static async Task Physical(string id)
 {
  f.ExistingHud.ClosePanels();f.GetComponent<KingdomPanel>().Close();f.GetComponent<WorldExploration>().Close();
  var p=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==id);var commands=Object.FindAnyObjectByType<PlayerCommands>();bool reached=false;
  for(int n=0;n<16;n++){var request=p.transform.position+Quaternion.Euler(0,n*22.5f,0)*Vector3.back*1.35f;
   request.y=f.Director.Hero.transform.position.y;if(!NavMesh.SamplePosition(request,out var at,.45f,NavMesh.AllAreas))continue;
   var path=new NavMeshPath();if(!NavMesh.CalculatePath(f.Director.Hero.transform.position,at.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)continue;
   if(!f.Director.Hero.Warp(at.position))continue;f.Director.Hero.Stop();Physics.SyncTransforms();await Task.Delay(60);
   if(commands.HasInteractionSight(p)&&Vector3.Distance(at.position,p.transform.position)<p.Reach){reached=true;break;}
  }
  Check(reached,"connected NavMesh/sight/reach "+id);Check(p.TryInteract(f.Director.Hero,f.Session),"physical E "+id);await Task.Delay(200);
 }
 static async Task Shot(string name,int width=1920,int height=1080){bool done=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/WorldV10/"+name+".png",width,height);done=true;}f.StartCoroutine(Take());await Wait(()=>done,"capture "+name);}
 static async Task Land(bool enter){Check(f.Session.SettlementTravel.BeginTravel(enter),"settlement travel "+enter);await Wait(()=>!f.Session.SettlementTravel.Pending&&f.Session.State.InPlayerSettlement==enter,"settlement arrival");await Task.Delay(250);}
 static async Task Village(){if(dungeon.Inside)Check(dungeon.Travel(false),"native ruins exit");if(f.Session.State.InPlayerSettlement)await Land(false);await Task.Delay(300);}
 public static async Task<object> Run()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();w=f.GetComponent<WorldV10>();dungeon=Object.FindAnyObjectByType<DungeonExpedition>();checks.Clear();
  try{
   await Wait(()=>w.Ready,"five regions ready");f.SlotPath=Path.GetFullPath("Logs/WorldV10/activities-working.json");File.Copy("Logs/WorldV10/continuous-campaign.json",f.SlotPath,true);f.Director.SavePathOverride=f.SlotPath;Check(f.Continue(),"load real completed campaign");f.Session.Paused=false;
   await Wait(()=>!f.Session.SettlementTravel.Pending,"native additive load");Check(f.Session.HasFact(MasterCampaignRules.Victory),"native final retained");
   var catalog=CampaignMissionCatalog.For(f.Session.State);Check(catalog.Length==23&&catalog.Select(m=>m.Id).Distinct().Count()==23,"23 distinct quest chains");Check(catalog.Count(m=>!m.Optional&&f.Session.HasFact(m.Completion))==18,"18 native campaign chains completed");
   await Village();await Shot("village-unity");Check(w.TravelForest(true),"forest gateway");await Wait(()=>w.Region==1,"forest active");
   if(!w.Has("forest:done")){await Physical("v10:forest:tracks");await Physical("v10:forest:herbs");await Physical("v10:forest:watch");}
   Check(w.Has("forest:done"),"forest quest");f.Director.Hero.TryMoveTo(new Vector3(0,0,65));await Wait(()=>!f.Director.Hero.IsMoving,"forest walk");await Shot("forest-polished-unity");
   Check(w.TravelForest(false),"forest exit");await Land(true);await Physical("v10:water");await Wait(()=>w.Has("fields:done"),"actual farm production quest",90);await Shot("frontier-unity");await Village();
   await Physical("v10:crypt-entry");await Wait(()=>w.Region==3,"revisit crypt after final");await Task.Delay(500);
   var crypt=Object.FindObjectsByType<WorldRegionScene>(FindObjectsInactive.Include).Single(r=>r.Region==3);var door=crypt.Visuals.transform.Find("Sello de cámara lateral");Check(door.gameObject.activeInHierarchy,"sealed door initially solid");
   Check(!f.Session.CompleteInteraction("v10:crypt:moon","Orden incorrecto"),"seal order rejected");
   await Physical("v10:crypt:sun");await Physical("v10:crypt:moon");await Task.Delay(400);Check(!door.gameObject.activeSelf,"door opens with both seals");await Physical("v10:crypt:relic");Check(w.Has("crypt:done"),"crypt reward");await Shot("crypt-unity");await Village();
   await Physical("v10:fort-entry");await Wait(()=>w.Region==4,"fortress revisit");await Physical("v10:fort:evidence");await Physical("v10:fort:report");Check(w.Has("fort:done"),"fortress quest");await Shot("fortress-unity");await Village();
   await Physical("v10:sanctum-entry");await Wait(()=>w.Region==5,"sanctuary revisit");for(int i=1;i<=3;i++)await Physical("v10:sanctum:stone"+i);Check(w.Has("sanctum:done"),"sanctuary quest");await Shot("sanctuary-unity");
   Check(WorldV10.Activities.All(a=>w.Has(a.Key+":done")),"all five activities complete");var gold=f.Session.State.Gold;
   Check(!f.Session.CompleteInteraction("v10:sanctum:stone3","Repetir"),"repeat reward rejected");Check(f.Session.State.Gold==gold,"no repeated gold");
   Check(f.Director.Save(f.SlotPath)&&f.Continue(),"native save continue all regions");await Task.Delay(500);Check(w.Region==5&&WorldV10.Activities.All(a=>w.Has(a.Key+":done")),"chosen region and all activity facts persist");
   var invalid=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Where(r=>r.gameObject.scene.path.Contains("/WorldV10/")).SelectMany(r=>r.sharedMaterials).Where(m=>m==null||m.shader==null||!m.shader.isSupported).Count();Check(invalid==0,"region materials supported");Check(Object.FindObjectsByType<AudioDirector>().Length==1,"one AudioDirector");
   return Write(null);
  }catch(Exception e){Write(e);throw;}
 }
 static object Write(Exception e){var result=new{success=e==null,checks=checks.Count,passed=checks,error=e?.ToString(),limits="Actual connected paths, physical E interactions, existing final save, all optional quests, rewards, scene variants and save-load. QA warps for interaction reach; not a human visual/performance approval."};File.WriteAllText("Logs/WorldV10/activities-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;}
}