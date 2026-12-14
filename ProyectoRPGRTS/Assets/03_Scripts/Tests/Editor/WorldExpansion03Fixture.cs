using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    // Explicit post-Chapter-II fixture. The old chapters have separate full regression routes.
    internal static class WorldExpansion03Fixture
    {
        internal static IEnumerator Prepare(DemoFlow flow,string owner,bool equip=true)
        {
            var game=flow.Session;var d=flow.Director;
            if(flow.IsPlaying){d.Encounter.Clear();d.Rts.Clear();d.Execute("explore");}
            Assert.IsTrue(flow.StartNew("Frontera "+owner,owner,"human"),"owner="+owner+" busy="+d.IsBusy+" agent="+d.Hero.Agent.enabled+" nav="+d.Hero.Agent.isOnNavMesh+" profile="+(game.Rules.Find(owner)!=null)+" race="+CivilizationOperations.KnownRace(game.Rules,"human"));flow.CompleteIntro();
            foreach(var m in Chapter01Log.For(game.State))
            {foreach(var o in m.Objectives)Add(o.Key);Add(m.Completion);game.AwardForFact(m.Completion);}
            Add("demo-camp-secured");game.AwardForFact("demo-camp-secured");
            game.State.Demo.Chapter=DemoChapter.Settlement;game.State.Gold=700;game.State.Wood=350;game.State.Food=160;
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));yield return Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"fixture base");
            var panel=flow.GetComponent<DemoSettlementPanel>();
            var ids=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            var points=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            for(var i=0;i<ids.Length;i++){Assert.IsTrue(panel.SelectBlueprint(ids[i]));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+points[i]),ids[i]+" "+game.LastMessage);}
            d.Execute("explore");game.State.Demo.Produced=2;Assert.IsTrue(KingdomOperations.Promote(game.State,game.Settlement));
            foreach(var b in game.State.Buildings)Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,b));
            foreach(var fact in new[]{KingdomOperations.Supplies,KingdomOperations.Visited,KingdomOperations.Encounter,KingdomOperations.Reward,
                KingdomEvolutionOps.Brief,KingdomEvolutionOps.Consult,KingdomEvolutionOps.Supplies,KingdomEvolutionOps.Signals,KingdomEvolutionOps.FirstReward,
                KingdomEvolutionOps.DefenseWon,KingdomEvolutionOps.DefenseReported,KingdomEvolutionOps.EchoSupplies,KingdomEvolutionOps.RuinsVisit,
                KingdomEvolutionOps.Clue,KingdomEvolutionOps.Fight,KingdomEvolutionOps.Returned,KingdomEvolutionOps.FinalReward,"umbral-battle-1"})
            {Add(fact);game.AwardForFact(fact);}
            Assert.IsTrue(KingdomEvolutionOps.Fortify(game.State,game.Settlement));
            var party=Object.FindAnyObjectByType<PartyWorld>();
            Assert.IsTrue(KingdomOperations.RecruitCompanion(game.State,game.Settlement,party.Roles));
            Assert.IsTrue(KingdomEvolutionOps.RecruitDefender(game.State,game.Settlement,party.Roles));
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            if(equip)
            {
                AddItem(EquipmentOperations.AdvancedWeapon(owner));Assert.IsTrue(game.EquipItem(EquipmentOperations.AdvancedWeapon(owner)));
                AddItem("reinforced-vest");Assert.IsTrue(game.EquipItem("reinforced-vest"));
                AddItem("field-bow");Assert.IsTrue(party.EquipCompanion(0,"field-bow"));
                AddItem("reinforced-vest");Assert.IsTrue(party.EquipCompanion(0,"reinforced-vest"));
                AddItem("tempered-blade");Assert.IsTrue(party.EquipCompanion(1,"tempered-blade"));
                AddItem("reinforced-vest");Assert.IsTrue(party.EquipCompanion(1,"reinforced-vest"));
                ProgressionOperations.Learn(game.State,game.Rules.Progression,owner+"-impact");
                ProgressionOperations.Learn(game.State,game.Rules.Progression,owner+"-discipline");
                ProgressionOperations.Learn(game.State,game.Rules.Progression,owner+"-impact");
            }
            game.State.Health=game.HeroProfile.Health;
            foreach(var c in game.State.Companions)c.Automatic=true;
            party.Reconcile();Assert.IsTrue(d.Save(flow.SlotPath),PrototypeSaveStore.LastWriteFailure);
            void Add(string f){if(!game.State.Facts.Contains(f))game.State.Facts.Add(f);}
            void AddItem(string id){Assert.IsTrue(WorldOperations.AddItem(game.State,id,1),id);}
        }
        internal static IEnumerator Until(Func<bool> predicate,float seconds,string label)
        {var end=Time.realtimeSinceStartup+seconds;while(!predicate()&&Time.realtimeSinceStartup<end)yield return null;Assert.IsTrue(predicate(),label);}
        internal static IEnumerator LeaveForRuins(DemoFlow flow)
        {
            Assert.IsTrue(flow.Session.SettlementTravel.BeginTravel(false));yield return Until(()=>!flow.Session.State.InPlayerSettlement&&!flow.Session.SettlementTravel.Pending,25,"village from fixture");
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));
        }
    }
}
