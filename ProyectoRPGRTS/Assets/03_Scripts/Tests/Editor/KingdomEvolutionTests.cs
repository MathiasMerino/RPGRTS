using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class KingdomEvolutionTests
    {
        private SettlementRules rules;
        private PrototypeState s;
        [SetUp]public void Setup()
        {
            rules=ScriptableObject.CreateInstance<SettlementRules>();rules.CenterPopulation=rules.HousingPopulation=4;
            rules.Blueprints=rules.Blueprints.Append(new SettlementBlueprint("house","Vivienda",9,6))
                .Append(new SettlementBlueprint("palisade","Empalizada",8,10)).ToArray();
            s=new PrototypeState{Gold=700,Wood=700,Food=150,Demo=new DemoProgress{Chapter=DemoChapter.Settlement},InPlayerSettlement=true};
            s.Facts.AddRange(new[]{PlayerSettlementTravel.Campaign,"demo-camp-secured","ch01:captain","ch01:done-provisions"});
            KingdomOperations.Migrate(s,rules);
            foreach(var id in new[]{"townhall","house","farm","workshop","barracks","warehouse"})
                Assert.IsTrue(SettlementOperations.Build(s,rules,id,Vector3.zero));
            s.Demo.Produced=2;Assert.IsTrue(KingdomOperations.Promote(s,rules));
            foreach(var b in s.Buildings)Assert.IsTrue(KingdomOperations.Upgrade(s,rules,b));
        }
        [TearDown]public void Cleanup(){Object.DestroyImmediate(rules);}
        [Test]public void R112EchoSuppliesRejectMissingLivingCompanionWithoutCharge()
        {
            s.Facts.Add(KingdomEvolutionOps.DefenseReported);var food=s.Food;
            Assert.That(KingdomEvolutionOps.PreparationError(s,rules,true),Does.Contain("compañero"));
            Assert.IsFalse(KingdomEvolutionOps.Prepare(s,rules,true));
            Assert.That(s.Food,Is.EqualTo(food));Assert.IsFalse(s.Facts.Contains(KingdomEvolutionOps.EchoSupplies));
        }
        [Test]public void R112EchoSuppliesRejectInsufficientFoodWithoutPartialProgress()
        {
            s.Facts.Add(KingdomEvolutionOps.DefenseReported);
            s.Companions.Add(new RecruitRecord{Id="r112-ally",InParty=true,Health=12});s.Food=rules.Foundation.ChapterSupplies-1;
            var food=s.Food;Assert.That(KingdomEvolutionOps.PreparationError(s,rules,true),Does.Contain("alimentos"));
            Assert.IsFalse(KingdomEvolutionOps.Prepare(s,rules,true));Assert.That(s.Food,Is.EqualTo(food));
            Assert.IsFalse(s.Facts.Contains(KingdomEvolutionOps.EchoSupplies));
        }
        [Test]public void R112EchoSuppliesChargeExistingCostExactlyOnce()
        {
            s.Facts.Add(KingdomEvolutionOps.DefenseReported);s.Companions.Add(new RecruitRecord{Id="r112-ally",InParty=true,Health=12});
            var food=s.Food;Assert.IsNull(KingdomEvolutionOps.PreparationError(s,rules,true));
            Assert.IsTrue(KingdomEvolutionOps.Prepare(s,rules,true));Assert.That(s.Food,Is.EqualTo(food-rules.Foundation.ChapterSupplies));
            Assert.IsFalse(KingdomEvolutionOps.Prepare(s,rules,true));Assert.That(s.Food,Is.EqualTo(food-rules.Foundation.ChapterSupplies));
        }
        [Test]public void FortressChargesOnceAndRaisesTheRealMilitaryLimit()
        {
            Assert.IsFalse(KingdomEvolutionOps.Fortify(s,rules));
            s.Facts.Add(KingdomEvolutionOps.DefenseWon);
            Assert.IsTrue(KingdomEvolutionOps.ReportDefense(s,rules));
            var gold=s.Gold;var wood=s.Wood;var food=s.Food;
            Assert.IsTrue(KingdomEvolutionOps.Fortify(s,rules));
            Assert.That(s.Gold,Is.EqualTo(gold-rules.Foundation.LevelThreeGold));
            Assert.That(s.Wood,Is.EqualTo(wood-rules.Foundation.LevelThreeWood));
            Assert.That(s.Food,Is.EqualTo(food-rules.Foundation.LevelThreeFood));
            Assert.IsFalse(KingdomEvolutionOps.Fortify(s,rules));
            Assert.That(KingdomEvolutionOps.MilitaryLimit(s,rules),Is.EqualTo(8));
            Assert.IsTrue(SettlementOperations.Build(s,rules,"palisade",Vector3.zero));
            while(s.Army.Count<8)
            {
                var count=Math.Min(3,8-s.Army.Count);
                for(var i=0;i<count;i++)Assert.IsTrue(SettlementOperations.Recruit(s,rules,"swordsman"));
                KingdomOperations.AdvanceTraining(s,rules,30);
            }
            Assert.IsFalse(SettlementOperations.Recruit(s,rules,"archer"));
            Assert.That(s.Army.Select(r=>r.Id).Distinct().Count(),Is.EqualTo(8));
            Assert.IsTrue(KingdomOperations.Valid(s));
        }
        [Test]public void RegionalProductionHonoursCargoConsumptionCapsAndSavedFractions()
        {
            SettlementOperations.SetProduction(s,rules,s.Buildings[2],true);
            SettlementOperations.SetProduction(s,rules,s.Buildings[3],true);
            s.Food=50;s.Wood=10;s.InPlayerSettlement=false;
            var worker=s.Kingdom.Residents.First(r=>r.Building==3);
            worker.Task=ResidentTask.Carrying;worker.Cargo=2; // Already paid for physically; no second consumption.
            var period=rules.Foundation.RemoteCycleSeconds;
            KingdomEvolutionOps.AdvanceAway(s,rules,period/2);
            Assert.That(s.Wood,Is.EqualTo(10));
            var clone=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));
            KingdomEvolutionOps.AdvanceAway(s,rules,period/2);
            KingdomEvolutionOps.AdvanceAway(clone,rules,period/2);
            Assert.That(JsonUtility.ToJson(s),Is.EqualTo(JsonUtility.ToJson(clone)));
            Assert.That(s.Wood,Is.EqualTo(12));Assert.That(s.Food,Is.EqualTo(54));
            var wood=s.Wood;var food=s.Food;
            s.InPlayerSettlement=true;WorldOperations.Advance(s,period,rules);
            Assert.That(s.Wood,Is.EqualTo(wood));Assert.That(s.Food,Is.EqualTo(food),"inside uses physical delivery");
            s.InPlayerSettlement=false;
            KingdomEvolutionOps.AdvanceAway(s,rules,86400);
            Assert.That(s.Kingdom.Residents.Max(r=>r.RemoteSeconds),Is.LessThan(120));
            KingdomEvolutionOps.AdvanceAway(s,rules,float.NaN);
            KingdomEvolutionOps.AdvanceAway(s,rules,float.PositiveInfinity);
            Assert.That(s.Food,Is.InRange(0,SettlementOperations.Capacity(s,rules)));
            Assert.That(s.Wood,Is.InRange(0,SettlementOperations.Capacity(s,rules)));
            Assert.IsTrue(KingdomOperations.Valid(s));
        }
        [Test]public void ChapterRewardsGuardAssignmentsAndSecondCompanionAreUnique()
        {
            var roles=ScriptableObject.CreateInstance<RtsDemoRules>();
            try
            {
                foreach(var key in new[]{KingdomOperations.Supplies,KingdomOperations.Visited,KingdomOperations.Encounter,KingdomOperations.Reward})s.Facts.Add(key);
                Assert.IsTrue(KingdomEvolutionOps.Start(s));Assert.IsFalse(KingdomEvolutionOps.Start(s));
                Assert.IsTrue(KingdomEvolutionOps.RecruitDefender(s,rules,roles));
                Assert.IsFalse(KingdomEvolutionOps.RecruitDefender(s,rules,roles));
                Assert.That(s.Companions.Single().SpecialId,Is.EqualTo(KingdomEvolutionOps.Brann));
                Assert.IsFalse(KingdomEvolutionOps.Prepare(s,rules,false));
                s.Facts.Add(KingdomEvolutionOps.Consult);
                Assert.IsTrue(KingdomEvolutionOps.Prepare(s,rules,false));
                Assert.IsFalse(KingdomEvolutionOps.Investigate(s,rules));
                for(var i=0;i<2;i++)s.Army.Add(new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role="swordsman"});
                Assert.IsTrue(KingdomEvolutionOps.AssignGuards(s,rules));
                Assert.IsTrue(KingdomEvolutionOps.Investigate(s,rules));
                var gold=s.Gold;
                Assert.IsFalse(KingdomEvolutionOps.Investigate(s,rules));Assert.That(s.Gold,Is.EqualTo(gold));
                s.Army.RemoveAt(0);KingdomEvolutionOps.Prune(s);
                Assert.That(s.Kingdom.Evolution.Guards.Count,Is.EqualTo(1));
                Assert.IsTrue(KingdomOperations.Valid(s));
            }finally{Object.DestroyImmediate(roles);}
        }
        [Test]public void ModularLibraryPreservesSixOriginalModelsAndAddsModularSmithy()
        {
            var library=KingdomVisualLibrary.Shared;
            Assert.IsNotNull(library);
            CollectionAssert.AreEquivalent(new[]{"townhall","house","farm","workshop","warehouse","barracks","smithy"},library.Improved.Select(e=>e.Id));
            Assert.IsNotNull(library.Smithy);Assert.IsTrue(library.Smithy.GetComponentsInChildren<Collider>().Any(c=>c.enabled));
            Assert.IsNotNull(library.BarracksFortressDetails);
            Assert.IsFalse(library.BarracksFortressDetails.GetComponentsInChildren<Collider>().Any(c=>c.enabled));
            foreach(var entry in library.Improved)
            {
                Assert.IsNotNull(entry.Prefab);
                var renderers=entry.Prefab.GetComponentsInChildren<Renderer>();
                Assert.That(renderers.Length,Is.GreaterThan(1),entry.Id);
                Assert.That(renderers.All(r=>r.sharedMaterials.All(m=>m!=null)),Is.True,entry.Id);
                Assert.IsFalse(entry.Prefab.GetComponentsInChildren<Collider>().Any(c=>c.enabled),"root collision stays authoritative");
            }
            Assert.IsNotNull(library.FortressDetails);Assert.IsNotNull(library.Palisade);
        }
    }

    public sealed class KingdomEvolutionPlayTests
    {
        [UnityTest,Timeout(600000)]
        public IEnumerator ChapterTwoDefeatRetryFortificationRolesRegionalEconomyAndReload()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route();
            yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            var chapter=flow.GetComponent<KingdomEvolutionChapter>();
            var party=Object.FindAnyObjectByType<PartyWorld>();var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();
            var world=flow.GetComponent<WorldExploration>();
            var folder="Logs/KingdomEvolution02/Play-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            Directory.CreateDirectory(folder);flow.SlotPath=folder+"/evolution.json";d.SavePathOverride=flow.SlotPath;
            flow.Front.Controls["new"].onClick.Invoke();flow.Front.Controls["class-warrior"].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();flow.Front.Controls["skip"].onClick.Invoke();
            // Explicit post-Chapter-I fixture: the original chapter has separate regression coverage.
            foreach(var m in Chapter01Log.For(game.State))
            {
                foreach(var o in m.Objectives)Add(o.Key);
                Add(m.Completion);game.AwardForFact(m.Completion);
            }
            Add("demo-camp-secured");game.State.Demo.Chapter=DemoChapter.Settlement;
            game.State.Gold=700;game.State.Wood=280;game.State.Food=140;game.State.Health=game.HeroProfile.Health;
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"base loaded");
            var panel=flow.GetComponent<DemoSettlementPanel>();
            var ids=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            var points=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            for(var i=0;i<ids.Length;i++)
            {Assert.IsTrue(panel.SelectBlueprint(ids[i]));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+points[i]),ids[i]+game.LastMessage);}
            var original=Object.FindObjectsByType<BuildingLevelMarker>().ToArray();
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            Assert.IsTrue(d.Execute("explore"));flow.CameraRig.SetZoom(9);
            yield return UxExperienceRoute.Wait(1);
            yield return DemoCapture.Save(folder+"/01-Campamento.png",1920,1080);
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,game.State.Buildings[2],true));
            yield return Until(()=>game.State.Demo.Produced>=2,35,"real farm delivery");
            Assert.IsTrue(KingdomOperations.Promote(game.State,game.Settlement));
            foreach(var b in game.State.Buildings)Assert.IsTrue(SettlementOperations.Upgrade(game.State,game.Settlement,b));
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,game.State.Buildings[3],true));
            yield return UxExperienceRoute.Wait(1);
            Assert.That(original.All(m=>m!=null&&m.ImprovedVisual!=null&&m.VisualTier==2),Is.True,"same objects gained modular architecture");
            yield return DemoCapture.Save(folder+"/02-Asentamiento.png",1920,1080);
            var gold=game.State.Gold;
            Assert.IsTrue(panel.SelectBlueprint("house"));
            Assert.IsFalse(d.Construction.Place(PlayerSettlementTravel.Origin+new Vector3(-15,0,-8)));
            Assert.That(game.State.Gold,Is.EqualTo(gold),"critical access rejection has no cost");
            d.Construction.CancelPlacement();d.Execute("explore");
            Assert.IsTrue(panel.Recruit("swordsman")&&panel.Recruit("archer"));
            yield return Until(()=>game.State.Army.Count==2,20,"two paid soldiers trained");
            Assert.IsTrue(KingdomOperations.RecruitCompanion(game.State,game.Settlement,party.Roles));
            foreach(var fact in new[]{KingdomOperations.Supplies,KingdomOperations.Visited,KingdomOperations.Encounter,KingdomOperations.Reward})Add(fact);
            game.AwardForFact(KingdomOperations.Reward);party.Reconcile();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));
            yield return Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"village travel");
            yield return Tarek();
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Brief));
            yield return Tarek();
            Assert.That(game.State.Companions.Count,Is.EqualTo(2));
            Assert.IsTrue(game.State.Companions.Any(c=>c.SpecialId==KingdomEvolutionOps.Brann));
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"return to base");
            var manage=flow.GetComponent<KingdomPanel>();manage.Open();Assert.IsTrue(manage.IsOpen);
            manage.Close();Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Consult));
            Assert.IsTrue(chapter.PrepareNext());Assert.IsTrue(chapter.AssignGuards());
            yield return TalkMarker(KingdomEvolutionChapter.SignalsId);
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.FirstReward));
            yield return UxExperienceRoute.Wait(.5f);
            var objectiveView=Object.FindAnyObjectByType<UxExperienceView>();
            Assert.IsNotNull(objectiveView,"Chapter I has its shared objective presenter");
            Assert.That(objectiveView.ObjectiveText,Does.Contain("GUARDIANES"));
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-8,0,-5)));
            Assert.IsTrue(chapter.BeginDefense());
            var war=d.Rts;war.SelectAll();
            Assert.IsTrue(war.Command(war.DefensePost,null,false));
            yield return Until(()=>!war.Preparing,20,"real guard formation reached the Centre");
            war.SelectAll();Assert.IsTrue(war.Command(PlayerSettlementTravel.Origin+new Vector3(-13,0,-12),null,false));
            yield return Until(()=>!war.Active,35,"undefended centre falls");
            Assert.IsFalse(war.LastResolvedVictory??true);
            Assert.That(game.State.Kingdom.Evolution.DefenseLosses,Is.EqualTo(1));
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Failed));
            Assert.IsTrue(chapter.BeginDefense());
            war.SelectAll();Assert.IsTrue(war.Command(war.DefensePost,null,false));
            yield return Until(()=>!war.Preparing,20,"retry formation");
            Assert.IsTrue(war.KingdomOrder("follow"));Assert.IsTrue(war.KingdomOrder("defend"));
            yield return DemoCapture.Save(folder+"/Defensa-del-Centro.png",1920,1080);
            var statuses=new List<RtsUnitStatus>();
            var until=Time.realtimeSinceStartup+45;
            while(war.Active&&Time.realtimeSinceStartup<until)
            {
                war.CopyStatus(statuses);
                var enemy=statuses.FirstOrDefault(s=>s.Team==1&&s.Health>0);
                if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction("technique");}
                yield return UxExperienceRoute.Wait(.4f);
            }
            Assert.IsTrue(war.LastResolvedVictory??false,"guard army protected the actual settlement Centre");
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.DefenseWon));
            yield return TalkMarker(KingdomEvolutionChapter.LinkId);
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.DefenseReported));
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            var centreView=Object.FindObjectsByType<BuildingLevelMarker>().Single(m=>m.gameObject.name.Contains("townhall"));
            manage.Open();Assert.IsTrue(manage.PromoteRealm());manage.Close();
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(3));
            yield return UxExperienceRoute.Wait(1);
            Assert.IsNotNull(centreView,"promotion retains the current building object");
            Assert.That(centreView.VisualTier,Is.EqualTo(3));
            Assert.IsTrue(panel.SelectBlueprint("palisade"));
            Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+new Vector3(10,0,-4)),game.LastMessage);
            d.Execute("explore");
            for(var batch=0;batch<2;batch++)
            {
                for(var i=0;i<3;i++)Assert.IsTrue(panel.Recruit("swordsman"));
                var expected=2+(batch+1)*3;
                yield return Until(()=>game.State.Army.Count==expected,25,"expanded military capacity");
            }
            Assert.That(game.State.Army.Count,Is.EqualTo(8));Assert.IsFalse(panel.Recruit("archer"));
            var expedition=Object.FindAnyObjectByType<ExpeditionPanel>();
            expedition.Open();
            Assert.IsTrue(expedition.Controls["tactic-0"].gameObject.activeSelf);
            expedition.Controls["assist-0"].onClick.Invoke();expedition.Controls["assist-1"].onClick.Invoke();
            Assert.IsTrue(game.State.Companions.All(c=>c.Automatic));
            yield return DemoCapture.Save(folder+"/03-Compañeros.png",1366,768);
            expedition.Close();
            Assert.IsTrue(chapter.PrepareNext());
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            yield return UxExperienceRoute.Wait(1);
            yield return DemoCapture.Save(folder+"/04-Fortificacion.png",1920,1080);
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));
            yield return Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"away from territory");
            var wood=game.State.Wood;
            yield return UxExperienceRoute.Wait(game.Settlement.Foundation.RemoteCycleSeconds+1.5f);
            Assert.That(game.State.Wood,Is.GreaterThan(wood),"simulated workers produced during the same session away from base");
            dungeon.TestSeed=42;Assert.IsTrue(dungeon.Travel(true));
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.RuinsVisit));
            yield return TalkMarker(KingdomEvolutionChapter.ClueId);
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Clue));
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(75,0,-2)));
            yield return UxExperienceRoute.Arrive(d.Hero);
            yield return Until(()=>party.Units.Count==2&&party.Units.Values.All(u=>Vector3.Distance(u.transform.position,d.Hero.transform.position)<7),12,"companions reached ruin formation");
            // Return to the clue to start the shared encounter with the group together.
            yield return TalkMarker(KingdomEvolutionChapter.ClueId);
            Assert.IsTrue(d.Encounter.GroupActive);
            yield return DemoCapture.Save(folder+"/Encuentro-del-Umbral.png",1920,1080);
            var automaticActions=0;
            void Observe(CombatFeedback feedback){var g=d.Encounter.Group;if(g!=null&&!g.Current.Hostile&&!g.Current.Hero)automaticActions++;}
            d.Encounter.GroupActionResolved+=Observe;
            until=Time.realtimeSinceStartup+100;
            var combatTrace=new System.Text.StringBuilder();var lastTurn="";
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<until)
            {
                var g=d.Encounter.Group;
                var turn=g.Round+":"+g.Current.Id;
                if(turn!=lastTurn)
                {
                    lastTurn=turn;
                    combatTrace.AppendLine(turn+" hero="+game.State.Health+" moving="+d.Encounter.GroupUnit(g.Current.Id).IsMoving+
                        " grid="+d.Encounter.GridMoving+" paused="+game.Paused+" ui="+game.WorldUiOpen+" "+
                        string.Join("; ",g.Members.Select(m=>m.Id+"="+m.Health+"@"+d.Encounter.GroupUnit(m.Id).transform.position)));
                }
                if(!g.Current.Hostile&&g.Current.Hero)
                {
                    var target=g.Members.Where(m=>m.Hostile&&m.Health>0).OrderBy(m=>m.Health).FirstOrDefault();
                    if(target!=null){d.Encounter.SelectGroupTarget(target.Id);if(!d.Encounter.GroupAttack()){d.Encounter.GroupApproach();yield return UxExperienceRoute.Wait(.65f);d.Encounter.GroupAttack();}}
                    d.Encounter.GroupEnd();
                }
                yield return UxExperienceRoute.Wait(.15f);
            }
            d.Encounter.GroupActionResolved-=Observe;
            File.WriteAllText(folder+"/combat-turns.txt",combatTrace.ToString());
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.Fight),
                "Ruin encounter: active="+d.Encounter.GroupActive+" current="+d.Encounter.Group?.Current.Id+
                " round="+d.Encounter.Group?.Round+" hp="+game.State.Health+"; see "+folder+"/combat-turns.txt");
            Assert.That(automaticActions,Is.GreaterThan(0),"assisted companions took real combat actions");
            Assert.IsTrue(dungeon.Travel(false));Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,20,"home after the clue encounter");
            yield return Until(()=>game.State.Facts.Contains(KingdomEvolutionOps.Returned),3,"return objective");
            yield return TalkMarker(KingdomEvolutionChapter.LinkId);
            Assert.IsTrue(game.State.Facts.Contains(KingdomEvolutionOps.FinalReward));
            game.Paused=true;Assert.IsTrue(d.Save(flow.SlotPath));
            var army=game.State.Army.Select(a=>a.Id).ToArray();var companions=game.State.Companions.Select(c=>c.Id).ToArray();
            gold=game.State.Gold;var produced=game.State.Demo.Produced;
            Assert.IsTrue(flow.Continue());game.Paused=true;
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(3));Assert.That(game.State.Army.Select(a=>a.Id),Is.EqualTo(army));
            Assert.That(game.State.Companions.Select(c=>c.Id),Is.EqualTo(companions));
            Assert.That(game.State.Gold,Is.EqualTo(gold));Assert.That(game.State.Demo.Produced,Is.EqualTo(produced));
            Assert.IsFalse(KingdomEvolutionOps.ReportEcho(game.State,game.Settlement));
            game.Paused=false;
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            yield return UxExperienceRoute.Wait(1);
            Assert.That(Object.FindObjectsByType<BuildingLevelMarker>().Count(),Is.EqualTo(game.State.Buildings.Count),"reload restored one view per building");
            manage.Open();yield return DemoCapture.Save(folder+"/05-Reino3-Guardado.png",1920,1080);manage.Close();
            LogAssert.NoUnexpectedReceived();

            void Add(string fact){if(!game.State.Facts.Contains(fact))game.State.Facts.Add(fact);}
            IEnumerator Tarek()
            {
                Assert.IsTrue(d.Hero.Warp(game.Chapter01.CampPosition+Vector3.back*1.6f));
                Assert.IsTrue(game.CompleteInteraction(Chapter01Log.Camp,"Tarek"));
                world.ConfirmButton.onClick.Invoke();yield return null;
            }
            IEnumerator TalkMarker(string id)
            {
                InteractionPoint point=null;
                yield return Until(()=>(point=Object.FindObjectsByType<InteractionPoint>().FirstOrDefault(p=>p.FactId==id))!=null,5,"mission marker "+id);
                Assert.IsTrue(d.Hero.Warp(point.transform.position+Vector3.back*1.2f));
                party.Regroup(d.Hero.transform.position);
                Assert.IsTrue(game.CompleteInteraction(id,point.DisplayName),"interactive mission point "+id);
                world.ConfirmButton.onClick.Invoke();yield return null;
            }
        }
        private static IEnumerator Until(Func<bool> predicate,float seconds,string message)
        {
            var end=Time.realtimeSinceStartup+seconds;
            while(!predicate()&&Time.realtimeSinceStartup<end)yield return null;
            Assert.IsTrue(predicate(),message);
        }
    }
}

