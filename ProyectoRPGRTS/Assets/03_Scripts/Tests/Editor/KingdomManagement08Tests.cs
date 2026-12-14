using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class KingdomManagement08OperationsTests
    {
        SettlementRules rules;PrototypeState s;
        [SetUp]public void Setup()
        {
            rules=AssetDatabase.LoadAssetAtPath<SettlementRules>("Assets/Art/Environments/Aethernia/KingdomManagement08/Settlement.asset");
            Assert.IsTrue(rules.Management08);
            s=new PrototypeState{Gold=2000,Wood=1000,Food=300,InPlayerSettlement=true,Demo=new DemoProgress{Chapter=DemoChapter.Settlement},ProgressionRevision=1};
            s.Facts.AddRange(new[]{PlayerSettlementTravel.Campaign,"demo-camp-secured","ch01:captain","ch01:done-provisions"});
            KingdomOperations.Migrate(s,rules);
        }
        [Test]public void RecoveryContractsPayOnlyOnceAndBootstrapFarmAndTradingFromZero()
        {
            s.Gold=s.Wood=s.Food=0;
            for(var i=0;i<3;i++)
            {
                Assert.IsTrue(KingdomManagementOperations.StartWork(s,rules));
                Assert.IsFalse(KingdomManagementOperations.StartWork(s,rules));
                Assert.IsFalse(KingdomManagementOperations.DeliverWork(s,rules));
                Assert.IsTrue(KingdomManagementOperations.CollectWork(s,rules));
                s=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));
                Assert.IsTrue(KingdomManagementOperations.DeliverWork(s,rules));
                Assert.IsFalse(KingdomManagementOperations.DeliverWork(s,rules));
            }
            Assert.That(s.Gold,Is.EqualTo(36));Assert.IsFalse(KingdomManagementOperations.StartWork(s,rules));
            foreach(var id in new[]{"townhall","farm","warehouse"})Assert.IsTrue(SettlementOperations.Build(s,rules,id,Vector3.zero),id);
            var farm=s.Buildings.Single(b=>b.Id=="farm");Assert.IsTrue(SettlementOperations.SetProduction(s,rules,farm,true));
            Assert.That(KingdomOperations.Assigned(s,s.Buildings.IndexOf(farm)),Is.GreaterThan(0));
            Assert.IsTrue(KingdomManagementOperations.Valid(s));
        }
        [Test]public void SalesConsumeRealStockAndSavedCooldownPreventsReloadDoublePayment()
        {
            s.Buildings.Add(new BuildingRecord("warehouse",Vector3.zero));s.Wood=20;s.Gold=0;
            Assert.IsTrue(KingdomManagementOperations.Sell(s,rules,true));Assert.That(s.Gold,Is.EqualTo(6));Assert.That(s.Wood,Is.EqualTo(12));
            s=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));Assert.IsFalse(KingdomManagementOperations.Sell(s,rules,true));
            s.WorldSeconds=15;Assert.IsTrue(KingdomManagementOperations.Sell(s,rules,true));Assert.That(s.Gold,Is.EqualTo(12));
            s.WorldSeconds=30;Assert.IsFalse(KingdomManagementOperations.Sell(s,rules,true));Assert.That(s.Wood,Is.EqualTo(4));
            s.Kingdom.NextTradeAt=float.NaN;Assert.IsFalse(KingdomManagementOperations.Valid(s));
        }
        [Test]public void MaintenanceIsGradualPersistentAndRecoverableWithoutKillingTroops()
        {
            s.Food=0;s.Army.Add(new RecruitRecord{Id=Guid.NewGuid().ToString("N"),Role="swordsman",Health=12});
            KingdomManagementOperations.Advance(s,rules,60);Assert.That(s.Kingdom.ShortageCycles,Is.EqualTo(1));Assert.That(KingdomManagementOperations.TrainingRate(s,rules),Is.EqualTo(1));
            s=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));
            KingdomManagementOperations.Advance(s,rules,60);Assert.That(KingdomManagementOperations.TrainingRate(s,rules),Is.EqualTo(.5f));
            KingdomManagementOperations.Advance(s,rules,60);Assert.That(KingdomManagementOperations.TrainingRate(s,rules),Is.Zero);Assert.That(s.Army[0].Health,Is.EqualTo(12));
            s.Food=4;KingdomManagementOperations.Advance(s,rules,.1f);Assert.That(s.Kingdom.ShortageCycles,Is.Zero);
        }
        [Test]public void EightPreparedProfilesUseQueueCostsPopulationAndPreserveCulturalIdentity()
        {
            s.Kingdom.Level=3;s.Facts.AddRange(new[]{KingdomOperations.Promoted,KingdomEvolutionOps.LevelThree,KingdomEvolutionOps.DefenseReported});
            s.Buildings.Add(new BuildingRecord("townhall",Vector3.zero){Level=2});
            for(var i=0;i<4;i++)s.Buildings.Add(new BuildingRecord("house",Vector3.zero){Level=2});
            foreach(var pair in new[]{("barracks","frontier"),("barracks","stonehall"),("warehouse","frontier"),("workshop","stonehall")})
                s.Buildings.Add(new BuildingRecord(pair.Item1,Vector3.zero){CultureId=pair.Item2,Level=2});
            s.Facts.Add(CivilizationOperations.Pact);
            KingdomOperations.Reconcile(s,rules);
            var roles=rules.Units.Roles.Concat(rules.Civilizations.Units.Where(u=>u.Enabled).Select(u=>u.Profile)).Select(r=>r.Id).Distinct().ToArray();
            Assert.That(roles.Length,Is.EqualTo(8));
            foreach(var id in roles)
            {
                var gold=s.Gold;Assert.IsTrue(SettlementOperations.Recruit(s,rules,id),id+": "+KingdomManagementOperations.RecruitmentError(s,rules,id));
                Assert.That(s.Gold,Is.EqualTo(gold-rules.GoldCost(id)));Assert.That(s.Kingdom.Training.Count,Is.EqualTo(1));
                KingdomOperations.AdvanceTraining(s,rules,30);
                var unit=s.Army.Last();Assert.That(unit.Role,Is.EqualTo(id));Assert.That(unit.Health,Is.EqualTo(rules.Units.Find(id).Health));
                var cultural=rules.Civilizations.Unit(id);if(cultural!=null)Assert.That(unit.CultureId,Is.EqualTo(cultural.CultureId));
            }
            Assert.That(s.Army.Count,Is.EqualTo(8));Assert.IsFalse(SettlementOperations.Recruit(s,rules,"swordsman"));
            Assert.IsTrue(KingdomOperations.Valid(s,rules.Civilizations));
            Assert.That(AssetDatabase.LoadAssetAtPath<CivilizationCatalog>("Assets/15_Civilizations/Civilizations.asset").Units.Count(u=>u.Enabled),Is.EqualTo(2),"historical catalog preserved");
        }
        [Test]public void ImprovingHouseGrowsResidentsWithoutDuplicatingExistingIdentities()
        {
            s.Kingdom.Level=2;s.Facts.Add(KingdomOperations.Promoted);
            s.Buildings.Add(new BuildingRecord("townhall",Vector3.zero));var house=new BuildingRecord("house",new Vector3(5,0,0));s.Buildings.Add(house);
            KingdomOperations.Reconcile(s,rules);var ids=s.Kingdom.Residents.Select(r=>r.Id).ToArray();var count=ids.Length;
            Assert.IsTrue(KingdomOperations.Upgrade(s,rules,house));Assert.That(s.Kingdom.Residents.Count,Is.GreaterThan(count));
            Assert.That(ids.All(id=>s.Kingdom.Residents.Count(r=>r.Id==id)==1),Is.True);
            Assert.IsFalse(KingdomOperations.Upgrade(s,rules,house));
        }
    }
    public sealed class KingdomManagement08PlayTests
    {
        const string Folder="Logs/KingdomManagement08";
        [UnityTest,Timeout(360000)]public IEnumerator ContextBuildingsEconomicRecoveryRecruitmentNoticesAndReload()
        {
            Directory.CreateDirectory(Folder);EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();yield return Play();yield return new ExitPlayMode();
        }
        static IEnumerator Play()
        {
            yield return null;yield return null;var f=Object.FindAnyObjectByType<DemoFlow>();var d=f.Director;var game=f.Session;
            f.SlotPath=Folder+"/management-qa.json";d.SavePathOverride=f.SlotPath;
            Assert.IsTrue(f.StartNew("Administrador","warrior","human"));f.CompleteIntro();
            Assert.IsTrue(game.Settlement.Management08);
            var feature=f.GetComponent<KingdomManagementWorld>();Assert.IsNotNull(feature);
            foreach(var mission in Chapter01Log.For(game.State))
            {foreach(var objective in mission.Objectives)Add(objective.Key);Add(mission.Completion);game.AwardForFact(mission.Completion);}
            Add("demo-camp-secured");game.State.Demo.Chapter=DemoChapter.Settlement;
            yield return UxExperienceRoute.Wait(.5f);Assert.That(feature.LevelNotices,Is.GreaterThan(0));yield return Photo("01-Nivel");
            game.State.Gold=1000;game.State.Wood=800;game.State.Food=200;
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"land");
            var build=f.GetComponent<DemoSettlementPanel>();
            var ids=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            var at=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            for(var i=0;i<ids.Length;i++){Assert.IsTrue(build.SelectBlueprint(ids[i]));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+at[i]),ids[i]+game.LastMessage);}
            d.Execute("explore");var panel=f.GetComponent<KingdomPanel>();var commands=Object.FindAnyObjectByType<PlayerCommands>();
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(PlayerSettlementTravel.Origin);f.CameraRig.SetZoom(9);f.CameraRig.FocusOn(PlayerSettlementTravel.Origin);
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(0,0,-2.6f)));yield return UxExperienceRoute.Wait(.5f);
            Assert.IsTrue(commands.isActiveAndEnabled);yield return BuildingPlacementTests.KeyInput(Key.E,.1f);
            Assert.That(commands.InteractKeyPresses,Is.GreaterThan(0),"synthetic E callback ran");Assert.IsTrue(panel.IsOpen);Assert.That(panel.SelectedBuildingIndex,Is.Zero);
            Assert.That(panel.ContextDetails,Does.Contain("Administración"));yield return Photo("02-Centro");yield return DemoCapture.Save(Folder+"/02-Centro-1366.png",1366,768);panel.Close();
            var click=f.CameraRig.GetComponent<Camera>().WorldToScreenPoint(PlayerSettlementTravel.Origin+Vector3.up*2.8f);
            Assert.IsTrue(commands.IssuePointer(click,true,false),"roof/body click selects building without adding colliders");Assert.IsTrue(panel.IsOpen);panel.Close();
            for(var i=1;i<ids.Length;i++)
            {
                Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+at[i]+new Vector3(0,0,-2.6f)));yield return UxExperienceRoute.Wait(.25f);
                Assert.IsTrue(commands.Interact(),ids[i]);Assert.That(panel.SelectedBuildingIndex,Is.EqualTo(i));
                yield return Photo("03-"+ids[i]);panel.Close();
            }
            Assert.IsTrue(build.SelectBuilding(2));Assert.IsTrue(build.ToggleProduction());
            yield return WorldExpansion03Fixture.Until(()=>game.State.Demo.Produced>=2,35,"physical food delivery");
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+at[4]+new Vector3(0,0,-2.6f)));yield return UxExperienceRoute.Wait(.3f);
            Assert.IsTrue(commands.Interact());panel.ShowRecruitment();Assert.That(panel.RecruitmentControls.Count,Is.EqualTo(8));
            game.State.Gold=0;Assert.IsFalse(panel.RecruitFromBuilding("swordsman"));Assert.That(game.LastMessage,Does.Contain("tienes 0"));yield return Photo("04-Reclutamiento-sin-oro");yield return DemoCapture.Save(Folder+"/04-Reclutamiento-1366.png",1366,768);panel.Close();
            yield return UxExperienceRoute.Wait(.3f);
            var depot=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==KingdomManagementOperations.Depot);
            var supplies=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==KingdomManagementOperations.Supplies);
            yield return Use(depot);f.GetComponent<WorldExploration>().ConfirmButton.onClick.Invoke();Assert.IsTrue(game.State.Kingdom.WorkActive);
            yield return Use(supplies);f.GetComponent<WorldExploration>().ConfirmButton.onClick.Invoke();Assert.IsTrue(game.State.Kingdom.WorkCollected);
            Assert.IsTrue(d.Save(f.SlotPath));Assert.IsTrue(f.Continue());yield return UxExperienceRoute.Wait(.5f);
            Assert.IsTrue(game.State.Kingdom.WorkCollected);
            depot=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==KingdomManagementOperations.Depot);
            yield return Use(depot);f.GetComponent<WorldExploration>().ConfirmButton.onClick.Invoke();
            Assert.That(game.State.Gold,Is.EqualTo(12));Assert.That(game.State.Kingdom.WorkCompleted,Is.EqualTo(1));
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+at[4]+new Vector3(0,0,-2.6f)));yield return UxExperienceRoute.Wait(.3f);
            Assert.IsTrue(commands.Interact());panel.ShowRecruitment();Assert.IsTrue(panel.RecruitFromBuilding("swordsman"));yield return Photo("05-Cola");panel.Close();
            yield return WorldExpansion03Fixture.Until(()=>game.State.Army.Count==1,20,"trained soldier");
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+at[5]+new Vector3(0,0,-2.6f)));yield return UxExperienceRoute.Wait(.3f);
            Assert.IsTrue(commands.Interact());panel.ShowEconomy();yield return Photo("06-Economia");panel.Close();
            var notices=feature.LevelNotices;Assert.IsTrue(d.Save(f.SlotPath));Assert.IsTrue(f.Continue());yield return UxExperienceRoute.Wait(.6f);
            Assert.That(feature.LevelNotices,Is.EqualTo(notices));Assert.IsFalse(feature.NoticeVisible,"load must not replay a level-up");
            Assert.That(game.State.Kingdom.WorkCompleted,Is.EqualTo(1));Assert.That(game.State.Army.Count,Is.EqualTo(1));Assert.That(Object.FindObjectsByType<BuildingLevelMarker>().Length,Is.EqualTo(6));
            LogAssert.NoUnexpectedReceived();
            void Add(string fact){if(!game.State.Facts.Contains(fact))game.State.Facts.Add(fact);}
            IEnumerator Photo(string name){yield return UxExperienceRoute.Wait(.3f);foreach(var text in f.ExistingHud.GetComponentsInChildren<TMPro.TMP_Text>())text.ForceMeshUpdate();yield return DemoCapture.Save(Folder+"/"+name+".png",1920,1080);}
            IEnumerator Use(InteractionPoint point)
            {
                Assert.IsTrue(d.Hero.TryMoveTo(point.transform.position+Vector3.forward*1.3f));
                yield return UxExperienceRoute.Arrive(d.Hero);
                Assert.IsTrue(point.TryInteract(d.Hero,game),point.name+" "+game.LastMessage);
                yield return UxExperienceRoute.Wait(.2f);yield return Photo("07-"+point.FactId.Replace(':','-'));
            }
        }
    }
}
