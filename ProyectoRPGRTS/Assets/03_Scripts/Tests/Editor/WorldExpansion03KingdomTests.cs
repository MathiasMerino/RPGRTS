using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class WorldExpansion03KingdomTests
    {
        [Test]public void FormationKeepsOldCompactAndCentresLine()
        {
            Assert.That(CampaignKingdomOperations.FormationOffset(0,4,6,true),Is.EqualTo(new Vector3(0,0,-1.2f)));
            var line=Enumerable.Range(0,4).Select(i=>CampaignKingdomOperations.FormationOffset(1,i,4,true)).ToArray();
            Assert.That(line.Sum(p=>p.x),Is.EqualTo(0).Within(.001));Assert.That(line.All(p=>p.z==0),Is.True);
            Assert.That(line[1].x-line[0].x,Is.EqualTo(1.35f).Within(.001));
        }
        [Test]public void DoctrinesChangeRealYieldAndOnlyNewTrainingCosts()
        {
            var r=ScriptableObject.CreateInstance<SettlementRules>();
            try{
                var s=new PrototypeState{Gold=20,InPlayerSettlement=true};s.Kingdom.Revision=1;s.Kingdom.Level=3;
                var farm=new BuildingRecord("farm",Vector3.zero){Level=2};s.Buildings.Add(farm);s.Buildings.Add(new BuildingRecord("barracks",Vector3.zero){Level=2});
                var yield=KingdomOperations.DeliveryAmount(farm,r);var time=CampaignKingdomOperations.Training(s,r);
                Assert.IsTrue(CampaignKingdomOperations.ChooseDoctrine(s,1));Assert.That(s.Gold,Is.EqualTo(20));
                Assert.That(CampaignKingdomOperations.Delivery(s,farm,r),Is.EqualTo(yield+1));
                Assert.That(CampaignKingdomOperations.Training(s,r),Is.EqualTo(time+2));
                Assert.IsFalse(CampaignKingdomOperations.ChooseDoctrine(s,1));Assert.That(s.Gold,Is.EqualTo(20));
                Assert.IsTrue(CampaignKingdomOperations.ChooseDoctrine(s,2));Assert.That(s.Gold,Is.EqualTo(15));
                Assert.That(CampaignKingdomOperations.Delivery(s,farm,r),Is.EqualTo(Mathf.Max(1,yield-1)));
                Assert.That(CampaignKingdomOperations.Training(s,r),Is.EqualTo(Mathf.Max(3,time-2)));
                s.Gold=0;Assert.IsFalse(CampaignKingdomOperations.ChooseDoctrine(s,1));Assert.That(s.Campaign03.Doctrine,Is.EqualTo(2));
                Assert.IsTrue(WorldCampaignState.Valid(s));
            }finally{Object.DestroyImmediate(r);}
        }
    }
    public sealed class WorldExpansion03KingdomPlayTests
    {
        [UnityTest,Timeout(600000)]public IEnumerator RealDoctrinesFormationPatrolTwoWavesLossRetryAndLoad()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var d=flow.Director;var game=flow.Session;
            Directory.CreateDirectory("Logs/WorldExpansion03");flow.SlotPath="Logs/WorldExpansion03/kingdom.json";d.SavePathOverride=flow.SlotPath;
            yield return WorldExpansion03Fixture.Prepare(flow,"warrior");
            var s=game.State;var r=game.Settlement;
            s.Facts.Add(WorldCampaignState.Intro);ProgressionOperations.ReconcileExtendedCap(s,game.Rules.Progression);
            s.Facts.Add("wge03:convoy-claimed");s.Campaign03.ConvoyChoice="aid";
            Assert.IsTrue(CampaignKingdomOperations.ChooseDoctrine(s,1));
            var farm=s.Buildings.Find(b=>b.Id=="farm");Assert.That(CampaignKingdomOperations.Delivery(s,farm,r),Is.EqualTo(KingdomOperations.DeliveryAmount(farm,r)+1));
            Assert.IsTrue(CampaignKingdomOperations.ChooseDoctrine(s,2));
            var panel=flow.GetComponent<DemoSettlementPanel>();
            Assert.IsTrue(panel.SelectBlueprint("palisade"));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+new Vector3(10,0,-4)),game.LastMessage);d.Execute("explore");
            foreach(var role in new[]{"swordsman","swordsman","archer"})Assert.IsTrue(panel.Recruit(role));
            Assert.That(s.Kingdom.Training[0].Remaining,Is.EqualTo(4).Within(.01));
            yield return WorldExpansion03Fixture.Until(()=>s.Army.Count==3,20,"three actual queued guards");
            var chapter=flow.GetComponent<KingdomEvolutionChapter>();Assert.IsTrue(chapter.AssignGuards());
            Assert.IsTrue(CampaignKingdomOperations.AssaultReady(s));
            var manage=flow.GetComponent<KingdomPanel>();manage.Open();yield return UxExperienceRoute.Wait(.3f);
            yield return DemoCapture.Save("Logs/WorldExpansion03/kingdom-doctrines.png",1366,768);manage.Close();
            Assert.IsTrue(chapter.BeginDefense());var war=d.Rts;Assert.IsTrue(war.FrontierAssault);Assert.That(war.Enemies,Is.EqualTo(6));
            Assert.IsTrue(war.SetCampaignFormation(1));war.SelectAll();
            Assert.IsTrue(war.Command(war.DefensePost,null,false));
            yield return WorldExpansion03Fixture.Until(()=>!war.Preparing,25,"actual line arrived at Centre");
            Assert.That(war.FrontierWave,Is.EqualTo(1));
            var units=new List<RtsUnitStatus>();war.CopyStatus(units);
            Assert.That(units.Count(u=>u.Team==1&&u.Unit.gameObject.activeInHierarchy),Is.EqualTo(3),"reserve not targetable");
            war.SelectAll();Assert.IsTrue(war.KingdomOrder("patrol"));
            Assert.IsTrue(war.SetCampaignFormation(0));war.SelectAll();
            Assert.IsTrue(war.Command(PlayerSettlementTravel.Origin+new Vector3(-13,0,-12),null,false));
            yield return WorldExpansion03Fixture.Until(()=>!war.Active,45,"unprotected Centre lost");
            Assert.IsFalse(war.LastResolvedVictory??true);Assert.That(s.Campaign03.AssaultLosses,Is.EqualTo(1));
            Assert.That(s.Kingdom.Evolution.DefenseLosses,Is.EqualTo(0),"new assault does not rewrite old defense");
            if(s.Health<=0)Assert.Fail("loss route should preserve living hero");
            // Any surviving guards remain real records. Replace casualties through the paid training queue.
            while(s.Army.Count<3){Assert.IsTrue(panel.Recruit("swordsman"));yield return WorldExpansion03Fixture.Until(()=>s.Kingdom.Training.Count==0,12,"replacement training");}
            Assert.IsTrue(chapter.AssignGuards());Assert.IsTrue(chapter.BeginDefense());war.SelectAll();
            Assert.IsTrue(war.Command(war.DefensePost,null,false));yield return WorldExpansion03Fixture.Until(()=>!war.Preparing,25,"retry deployed");
            Assert.IsTrue(war.KingdomOrder("follow"));Assert.IsTrue(war.KingdomOrder("defend"));
            yield return DemoCapture.Save("Logs/WorldExpansion03/frontier-assault.png",1920,1080);
            var second=false;var until=Time.realtimeSinceStartup+90;
            while(war.Active&&Time.realtimeSinceStartup<until)
            {
                second|=war.FrontierWave==2;war.CopyStatus(units);
                var enemy=units.FirstOrDefault(u=>u.Team==1&&u.Health>0&&u.Unit.gameObject.activeInHierarchy);
                if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction("technique");}
                yield return UxExperienceRoute.Wait(.4f);
            }
            File.WriteAllText("Logs/WorldExpansion03/assault-result.txt",$"second={second} won={war.LastResolvedVictory} hp={s.Health} integrity={war.DefenseIntegrity} army={s.Army.Count}");
            Assert.IsTrue(second,"second real wave activated");Assert.IsTrue(war.LastResolvedVictory??false,"see assault-result.txt");
            Assert.IsTrue(s.Facts.Contains("wge03:assault-won"));Assert.IsFalse(CampaignKingdomOperations.AssaultReady(s));
            Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());
            Assert.That(game.State.Campaign03.Doctrine,Is.EqualTo(2));Assert.That(game.State.Campaign03.AssaultLosses,Is.EqualTo(1));
            Assert.IsTrue(game.State.Facts.Contains("wge03:assault-won"));LogAssert.NoUnexpectedReceived();
        }
    }
}
