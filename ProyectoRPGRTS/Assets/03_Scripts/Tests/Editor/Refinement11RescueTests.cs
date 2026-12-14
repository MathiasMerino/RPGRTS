using System;
using NUnit.Framework;
using UnityEngine;
namespace Aethernia.Tests.Editor
{
    public class Refinement11RescueTests
    {
        private PrototypeRules rules;private int[] health;private TacticalCombatant hero,ally,enemy;
        [SetUp] public void Before()
        {
            rules=ScriptableObject.CreateInstance<PrototypeRules>();health=new[]{20,0,100};
            hero=Actor(0,"hero",true,false);ally=Actor(1,"Ilan",false,false);enemy=Actor(2,"enemy",false,true);
        }
        private TacticalCombatant Actor(int i,string id,bool isHero,bool hostile)=>new(){Id=id,Title=id,Hero=isHero,Hostile=hostile,Profile=rules.Find("warrior"),ReadHealth=()=>health[i],WriteHealth=n=>health[i]=n};
        private GroupTurnSequence Group(bool enabled=true)
        {
            var g=new GroupTurnSequence(new[]{hero,ally,enemy},19,enabled);while(g.Current!=hero&&!g.Finished)g.EndTurn();g.ObserveDowned();return g;
        }
        [TearDown]public void After()=>UnityEngine.Object.DestroyImmediate(rules);
        [Test]public void HelpConsumesOnlyBonusAndRestoresOneHealth()
        {
            var g=Group();Assert.That(g.Help(ally,1,true),Is.True);Assert.That(health[1],Is.EqualTo(1));Assert.That(g.ActionAvailable,Is.True);Assert.That(g.BonusActionAvailable,Is.False);Assert.That(ally.Life,Is.EqualTo(TacticalLifeState.Recovered));Assert.That(g.Help(ally,1,true),Is.False);
        }
        [TestCase(2.01f,true)][TestCase(1,false)][TestCase(float.NaN,true)][TestCase(-1,true)]
        public void InvalidHelpNeverSpends(float distance,bool sight)
        {var g=Group();Assert.That(g.Help(ally,distance,sight),Is.False);Assert.That(g.BonusActionAvailable,Is.True);Assert.That(health[1],Is.Zero);}
        [Test]public void RescueWindowExpiresAfterThreeRounds()
        {var g=Group();int limit=30;while(g.Round<4&&limit-->0)g.EndTurn();g.ObserveDowned();Assert.That(ally.Life,Is.EqualTo(TacticalLifeState.Dead));Assert.That(g.Help(ally,1,true),Is.False);}
        [Test]public void HeroDownDoesNotEndWhileAllyCanRescue()
        {health[0]=0;health[1]=10;var g=new GroupTurnSequence(new[]{hero,ally,enemy},19,true);Assert.That(g.Finished,Is.False);while(g.Current!=ally)g.EndTurn();Assert.That(g.Help(hero,1,true),Is.True);Assert.That(health[0],Is.EqualTo(1));}
        [Test]public void WipeEndsEncounterAndLegacyHeroDeathIsPreserved()
        {var legacy=Group(false);health[0]=0;Assert.That(legacy.Finished,Is.True);var modern=new GroupTurnSequence(new[]{hero,ally,enemy},19,true);Assert.That(modern.Finished,Is.True);Assert.That(modern.Won,Is.False);}
        [Test]public void RescuedAllyCannotBeRaisedRepeatedlyInSameFight()
        {var g=Group();Assert.That(g.Help(ally,1,true),Is.True);health[1]=0;for(int i=0;i<4;i++)g.EndTurn();Assert.That(g.CanHelp(ally,1,true),Is.False);}
        [Test]public void VictoryWithDownedCompanionIsRecognized()
        {var g=Group();health[2]=0;Assert.That(g.Finished,Is.True);Assert.That(g.Won,Is.True);}
    }
}
