using NUnit.Framework;
using UnityEngine;
namespace Aethernia.Tests.Editor
{
    public class Refinement11EconomyTests
    {
        private SettlementRules rules;private PrototypeState state;
        [SetUp] public void Before(){rules=ScriptableObject.CreateInstance<SettlementRules>();state=new PrototypeState{InPlayerSettlement=true,Gold=50,Wood=30,Food=20};state.Buildings.Add(new BuildingRecord("warehouse",Vector3.zero));}
        [TearDown]public void After()=>Object.DestroyImmediate(rules);
        [TestCase(0)][TestCase(-1)][TestCase(int.MaxValue)]public void InvalidQuantityIsAtomic(int amount)
        {Assert.That(ManualResourceTrade.Execute(state,rules,true,false,amount),Is.False);Assert.That(state.Gold,Is.EqualTo(50));Assert.That(state.Wood,Is.EqualTo(30));}
        [Test]public void BuySellRoundTripCannotCreateGold()
        {Assert.That(ManualResourceTrade.Execute(state,rules,true,true,10),Is.True);Assert.That(ManualResourceTrade.Execute(state,rules,true,false,10),Is.True);Assert.That(state.Wood,Is.EqualTo(30));Assert.That(state.Gold,Is.EqualTo(40));}
        [Test]public void StorageAndTreasuryLimitsRejectPurchase()
        {state.Wood=SettlementOperations.Capacity(state,rules);Assert.That(ManualResourceTrade.Execute(state,rules,true,true,1),Is.False);state.Wood=0;state.Gold=1;Assert.That(ManualResourceTrade.Execute(state,rules,true,true,1),Is.False);}
        [Test]public void VeinReserveCannotBeReplenishedByAnotherBuilding()
        {
            var b=new BuildingRecord("goldmine",GoldMineOperations.Veins[0]);Assert.That(GoldMineOperations.Extract(state,b,199),Is.EqualTo(199));
            Assert.That(GoldMineOperations.Extract(state,new BuildingRecord("goldmine",b.Position),50),Is.EqualTo(1));Assert.That(GoldMineOperations.Remaining(state,0),Is.Zero);Assert.That(GoldMineOperations.Extract(state,b,5),Is.Zero);
        }
        [Test]public void MineRejectsUnrelatedLocationAndDuplicateVein()
        {Assert.That(GoldMineOperations.PlacementError(state,Vector3.zero),Is.Not.Null);var b=new BuildingRecord("goldmine",GoldMineOperations.Veins[1]);state.Buildings.Add(b);Assert.That(GoldMineOperations.PlacementError(state,b.Position),Is.Not.Null);}
        [Test]public void ExtractingOreDoesNotMagicallyAddToTreasury()
        {var b=new BuildingRecord("goldmine",GoldMineOperations.Veins[0]);Assert.That(GoldMineOperations.Extract(state,b,2),Is.EqualTo(2));Assert.That(state.Gold,Is.EqualTo(50));Assert.That(GoldMineOperations.Remaining(state,0),Is.EqualTo(198));}
    }
}
