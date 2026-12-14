using NUnit.Framework;
namespace Aethernia.Tests.Editor
{
    public sealed class AssaultGuidanceTests
    {
        private static PrototypeState Fixture(int realm=2)
        {
            var s=new PrototypeState{InPlayerSettlement=true};
            s.Kingdom=new KingdomProgress{Revision=1,Level=realm,Evolution=new KingdomEvolutionProgress{Revision=1}};
            s.Facts.Add(WorldCampaignOperations.ConvoyClaimed);
            s.Buildings.Add(new BuildingRecord("townhall",UnityEngine.Vector3.zero){Level=1});
            s.Buildings.Add(new BuildingRecord("barracks",UnityEngine.Vector3.zero){Level=2});
            for(int i=0;i<3;i++){var id="guard-"+i;s.Army.Add(new RecruitRecord{Id=id,Health=12});s.Kingdom.Evolution.Guards.Add(id);}
            return s;
        }
        [Test]public void CentreUpgradePrecedesRealmPromotionWithoutSpendingResources()
        {
            var s=Fixture();var gold=s.Gold;var wood=s.Wood;var facts=s.Facts.Count;
            Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("Mejorar Centro"));
            Assert.IsFalse(CampaignKingdomOperations.AssaultReady(s));
            Assert.That(s.Gold,Is.EqualTo(gold));Assert.That(s.Wood,Is.EqualTo(wood));Assert.That(s.Facts.Count,Is.EqualTo(facts));
            s.Buildings[0].Level=2;
            Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("Ascender reino a nivel 3"));
        }
        [Test]public void PalisadeAndLivingGuardsFollowTheExistingAssaultGate()
        {
            var s=Fixture(3);Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("Empalizada"));
            s.Buildings.Add(new BuildingRecord("palisade",UnityEngine.Vector3.zero));s.Army[0].Health=0;
            Assert.IsFalse(CampaignKingdomOperations.AssaultReady(s));
            Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("tres soldados vivos"));
        }
        [Test]public void LegacyLevelThreeRemainsEligibleAndVictoryPointsToTheReport()
        {
            var s=Fixture(3);s.Buildings.Add(new BuildingRecord("palisade",UnityEngine.Vector3.zero));
            Assert.IsTrue(CampaignKingdomOperations.AssaultReady(s),"Existing predicate permits an imported level-three realm without forcing another upgrade");
            Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("Defender Centro"));
            s.Facts.Add(WorldCampaignOperations.AssaultWon);
            Assert.That(CampaignKingdomOperations.AssaultNextStep(s),Does.Contain("enlace"));
            Assert.IsFalse(CampaignKingdomOperations.AssaultReady(s));
        }
    }
}

