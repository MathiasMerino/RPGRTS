using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21GameplayCheck{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/gameplay-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 static async Task Wait(Func<bool> ready,string label,float seconds=15){
 var end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(75);Check(ready(),label);}
 static Vector3 Floor(Vector3 p){Check(NavMesh.SamplePosition(p,out var h,3,NavMesh.AllAreas),"nav sample");return h.position;}
 public static async Task<object> Tutorial(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.Director.Encounter.Clear();f.Director.Rts.Clear();f.GetComponent<KingdomPanel>()?.Close();f.Session.SetMode(PrototypeMode.Exploration);f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-tutorial.json");f.Director.SavePathOverride=f.SlotPath;
 Check(Application.isPlaying&&f.StartNew("Guía QA","warrior","human"),"new game isolated");f.CompleteIntro();await Task.Delay(200);
 var guide=f.GetComponent<GuidedIntroduction>();var hero=f.Director.Hero;
 Check(hero.Warp(new Vector3(-31,0,-12)),"walk origin");await Task.Delay(150);
 Check(hero.TryMoveTo(Floor(new Vector3(-31,0,-8))),"walk 4m");await Wait(()=>guide.Step==1,"tutorial movement stage");
 var resident=Object.FindObjectsByType<InteractionPoint>().First(p=>p.FactId==Chapter01Log.Resident);
 Check(hero.Warp(resident.transform.position+Vector3.right),"approach resident");await Task.Delay(150);
 Check(resident.TryInteract(hero,f.Session),"actual villager interaction");
 var world=f.GetComponent<WorldExploration>();world.CloseButton.onClick.Invoke();
 await Wait(()=>guide.Step==2,"tutorial villager stage");
 var branches=Object.FindObjectsByType<InteractionPoint>().First(p=>p.FactId=="ux02-branches");var wood=f.Session.State.Wood;
 Check(hero.Warp(branches.transform.position+Vector3.right),"approach resource");
 await Task.Delay(150);Check(branches.TryInteract(hero,f.Session),"actual resource collection");
 Check(f.Session.State.Wood>wood,"resource awarded");
 await Wait(()=>guide.Step==3,"tutorial resource stage");
 var s=f.Session.State;foreach(var fact in new[]{"ch01:camp-brief","ch01:captain",PlayerSettlementTravel.Charter,PlayerSettlementTravel.Discovered,"demo-camp-secured",PlayerSettlementTravel.Arrived})
 if(!s.Facts.Contains(fact))s.Facts.Add(fact);
 s.Demo.Chapter=DemoChapter.Settlement;s.Gold=95;s.Wood=60;s.Food=30;
 Check(f.Session.SettlementTravel.BeginTravel(true),"enter additive settlement");await Wait(()=>!f.Session.SettlementTravel.Pending,"settlement transfer");
 var menu=f.GetComponent<DemoSettlementPanel>();menu.Open();await Task.Delay(150);
 Check(menu.SelectBlueprint("townhall"),"select townhall through existing panel");
 var centre=PlayerSettlementTravel.Origin+new Vector3(-7,0,5);
 Check(f.Director.Construction.Place(centre),"place existing townhall");
 f.Session.SetMode(PrototypeMode.Exploration);Check(hero.Warp(centre+Vector3.forward*2.3f),"approach built structure");await Task.Delay(100);
 Check(f.Director.Construction.TrySelectNearest(),"select real building to manage");await Wait(()=>guide.Step==4,"tutorial management stage");
 f.GetComponent<KingdomPanel>()?.Close();f.ExistingHud.ClosePanels();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Session.SettlementTravel.BeginTravel(false),"return to village");await Wait(()=>!f.Session.SettlementTravel.Pending,"return transfer");
 var war=f.Director.Rts;Check(war.BeginPreparation(hero),"RTS preparation actual army");war.SelectAll();
 Check(war.Command(war.PreparationTarget,null,false),"actual move formation order");
 await Wait(()=>guide.Step==5,"tutorial RTS stage");Check(!guide.Visible,"completed tutorial dismissed");
 war.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Director.Save(f.SlotPath)&&f.Director.Load(f.SlotPath),"existing save and load");
 Check(Enumerable.Range(0,5).All(i=>f.Session.State.Facts.Contains("tutorial21:"+i)),"five tutorial facts persist");
 return "PASS five actual tutorial actions / additive settlement / build / RTS command / save-load; quest prerequisites arranged";
 }
 public static async Task<object> Combat(){
 var f=Object.FindAnyObjectByType<DemoFlow>();var h=f.Director.Hero;var e=f.Director.Encounter;e.Clear();f.Director.Rts.Clear();f.GetComponent<KingdomPanel>()?.Close();f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.StartNew("Combate QA","warrior","human"),"fresh combat QA");f.CompleteIntro();f.GetComponent<GuidedIntroduction>().Skip();await Task.Delay(200);
 Check(h.Warp(Floor(new Vector3(-28,0,1))),"hero reaches raised terrain");
 Check(e.BeginAt(Floor(new Vector3(-25,0,4)),17421),"existing RPG begins");
 Check(e.TrySelect(e.Enemy.GetComponentInChildren<Collider>()),"select existing enemy");
 await Wait(()=>e.TacticalPreviewEnabled,"player turn ready");
 var enemyView=Object.FindAnyObjectByType<EnemyCombatVisual>().Visual;Check(enemyView!=null && enemyView.GetComponentsInChildren<SkinnedMeshRenderer>().Any(m=>AssetDatabase.GetAssetPath(m.sharedMesh).Contains("Skeleton_Base")),"actual Skeleton mesh on independent enemy visual");
 var rig=enemyView.GetComponentInChildren<HumanoidVisualRig>();Check(rig!=null&&rig.IsUsable,"skeleton rig and avatar");
 var start=h.transform.position;var target=Floor(start+Vector3.back);
 Check(e.PreviewMovement(target,out _,out var distance)==TacticalRouteStatus.Reachable,"raised floor RPG preview reachable");
 Check(distance>0&&distance<=4,"movement respects budget");
 Check(e.PreviewMovement(new Vector3(500,0,500),out _,out _)==TacticalRouteStatus.Blocked,"non-navigable destination rejected");
 Check(e.Move(target),"RPG movement accepted");await Wait(()=>Vector3.Distance(h.transform.position,target)<.45f,"RPG actor physically moved");
 Check(e.TacticalMovementLeft<4,"RPG movement budget consumed");
 e.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 foreach(var id in new[]{"warrior","mage","monk"}){
 Check(f.StartNew("Clase QA",id,"human"),"original class "+id);f.CompleteIntro();await Task.Delay(100);
 Check(h.GetComponentInChildren<HumanoidVisualRig>()?.IsUsable==true,"original Tripo Humanoid "+id);
 }
 return "PASS actual skeleton / raised-floor tactical move / invalid route / movement budget / 3 original Tripo rigs";
 }
}