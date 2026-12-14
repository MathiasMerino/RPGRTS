using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class WorldExpansion03ChapterRulesTests
    {
        [Test]public void ConvoyDecisionIsExclusiveAndRewardsAreAtomicWithFullInventory()
        {
            var r=ScriptableObject.CreateInstance<SettlementRules>();
            try{
                var s=new PrototypeState{Gold=5,Food=5,Wood=5};s.Facts.Add(WorldCampaignOperations.ConvoyFight);
                s.Items.Clear();s.Items.Add(new ItemStack("ration",WorldOperations.InventoryCapacity));
                Assert.IsTrue(WorldCampaignOperations.ChooseConvoy(s,r,"aid"));Assert.That(s.Gold,Is.EqualTo(25));Assert.That(s.Campaign03.ConvoyChoice,Is.EqualTo("aid"));
                Assert.That(WorldOperations.InventoryUsed(s),Is.EqualTo(WorldOperations.InventoryCapacity));Assert.That(WorldOperations.MissionUsed(s),Is.EqualTo(1));Assert.That(s.ReputationA,Is.EqualTo(4));
                var gold=s.Gold;Assert.IsFalse(WorldCampaignOperations.ChooseConvoy(s,r,"keep"));Assert.That(s.Gold,Is.EqualTo(gold));Assert.That(s.Campaign03.ConvoyChoice,Is.EqualTo("aid"));
                var clone=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));Assert.IsFalse(WorldCampaignOperations.ChooseConvoy(clone,r,"aid"));
            }finally{Object.DestroyImmediate(r);}
        }
        [Test]public void OptionalDeliveriesHaveCostSavedCooldownAndHardLimit()
        {
            var r=ScriptableObject.CreateInstance<SettlementRules>();
            try{
                var s=new PrototypeState{Gold=0,Food=30,WorldSeconds=1};s.Kingdom.Revision=1;s.Facts.Add(WorldCampaignOperations.ScoutReward);
                for(var i=1;i<=3;i++)
                {
                    Assert.IsTrue(WorldCampaignOperations.Delivery(s,r));Assert.That(s.Campaign03.SupplyRuns,Is.EqualTo(i));
                    Assert.IsFalse(WorldCampaignOperations.Delivery(s,r));s=JsonUtility.FromJson<PrototypeState>(JsonUtility.ToJson(s));
                    s.WorldSeconds=s.Campaign03.NextDeliveryAt;
                }
                Assert.IsFalse(WorldCampaignOperations.Delivery(s,r));Assert.That(s.Gold,Is.EqualTo(18));Assert.That(s.Food,Is.EqualTo(15));
                Assert.That(s.Facts.Count(f=>f.StartsWith("wge03:side-delivery:")),Is.EqualTo(3));Assert.IsTrue(WorldCampaignState.Valid(s));
            }finally{Object.DestroyImmediate(r);}
        }
        [Test]public void FinalRewardNeedsTwoSpacesAndCanBeRetriedWithoutDuplicateEquipment()
        {
            var r=ScriptableObject.CreateInstance<SettlementRules>();
            try{
                var s=new PrototypeState{InPlayerSettlement=true};s.Facts.Add(WorldCampaignOperations.BossFight);s.Items.Clear();s.Items.Add(new ItemStack("ration",WorldOperations.InventoryCapacity-1));
                Assert.IsFalse(WorldCampaignOperations.ClaimGuardian(s,r));Assert.IsFalse(s.Facts.Contains(WorldCampaignOperations.Done));
                s.Items[0].Count=WorldOperations.InventoryCapacity-2;Assert.IsTrue(WorldCampaignOperations.ClaimGuardian(s,r));
                Assert.IsFalse(WorldCampaignOperations.ClaimGuardian(s,r));Assert.That(s.Items.Single(i=>i.Id=="warden-sigil").Count,Is.EqualTo(1));
            }finally{Object.DestroyImmediate(r);}
        }
    }
    public sealed class WorldExpansion03MapPlayTests
    {
        [UnityTest,Timeout(600000)]public IEnumerator ActualPointsMapFirstQuestAndSave()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            Directory.CreateDirectory("Logs/WorldExpansion03");flow.SlotPath="Logs/WorldExpansion03/map.json";d.SavePathOverride=flow.SlotPath;
            yield return WorldExpansion03Fixture.Prepare(flow,"warrior",false);
            // Model a legitimate old save whose player postponed the optional defender.
            var brann=game.State.Companions.Single(c=>c.SpecialId==KingdomEvolutionOps.Brann);
            game.State.Companions.Remove(brann);Object.FindAnyObjectByType<PartyWorld>().Reconcile();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));yield return WorldExpansion03Fixture.Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"village for map");
            yield return WorldExpansion03ChapterDriver.Talk(flow,Chapter01Log.Camp,false);
            Assert.That(flow.GetComponent<WorldExploration>().ConfirmButton.GetComponentInChildren<TMPro.TMP_Text>().text,Does.Contain("Brann"),"old optional recruitment must stay reachable after Chapter II");
            flow.GetComponent<WorldExploration>().ConfirmButton.onClick.Invoke();yield return null;
            Assert.That(game.State.Companions.Count(c=>c.SpecialId==KingdomEvolutionOps.Brann),Is.EqualTo(1));
            yield return WorldExpansion03ChapterDriver.FirstMission(flow,true);
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));yield return UxExperienceRoute.Wait(.6f);
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.CacheId);
            Assert.IsTrue(game.State.Facts.Contains("wge03:resource-cache"));
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ShrineId,false);
            flow.GetComponent<WorldExploration>().Close();
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ThreatId,false);
            flow.GetComponent<WorldExploration>().Close();
            Assert.IsTrue(d.Save(flow.SlotPath),PrototypeSaveStore.LastWriteFailure);Assert.IsTrue(flow.Continue());
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.ScoutReward));
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.Map));
            Assert.IsTrue(ProgressionOperations.Valid(game.State,game.Rules));LogAssert.NoUnexpectedReceived();
        }
    }
}
