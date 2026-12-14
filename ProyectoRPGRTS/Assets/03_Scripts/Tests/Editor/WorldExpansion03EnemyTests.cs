using System;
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
    public sealed class WorldExpansion03EnemyRulesTests
    {
        private static GroupTurnSequence Build(out TacticalCombatant boss,out TacticalCombatant hero,out TacticalCombatant ally)
        {
            TacticalCombatant Create(string id,bool hostile,bool lead,int hp)
            {var health=hp;var profile=new ClassProfile(hostile?"mage":"warrior",id,hp,5,6,2){Combat=new HeroCombatModifiers{Accuracy=100,Defense=12,FocusCapacity=2}};
             return new TacticalCombatant{Id=id,Title=id,Hostile=hostile,Hero=lead,Profile=profile,ReadHealth=()=>health,WriteHealth=n=>health=n};}
            boss=Create("boss",true,false,52);hero=Create("hero",false,true,30);ally=Create("ally",false,false,18);
            return new GroupTurnSequence(new[]{hero,boss,ally},42);
        }
        private static void BossTurn(GroupTurnSequence g,TacticalCombatant boss,int round)
        {for(var i=0;i<100&&(g.Current!=boss||g.Round<round);i++)g.EndTurn();Assert.That(g.Current,Is.SameAs(boss));}
        [Test]public void PerceptionHasBoundedPursuitInvestigationPatrolAndDeath()
        {
            FrontierThreatState Decide(bool alive=true,bool enabled=true,bool seen=false,bool detect=false,bool attack=false,bool outside=false,bool lost=false,bool home=true)=>
                FrontierThreatPolicy.Decide(new FrontierThreatSituation(alive,enabled,seen,detect,attack,outside,lost,home));
            Assert.That(Decide(alive:false),Is.EqualTo(FrontierThreatState.Dead));
            Assert.That(Decide(enabled:false),Is.EqualTo(FrontierThreatState.Idle));
            Assert.That(Decide(),Is.EqualTo(FrontierThreatState.Patrol));
            Assert.That(Decide(seen:true,detect:true),Is.EqualTo(FrontierThreatState.Pursue));
            Assert.That(Decide(seen:true,detect:true,attack:true),Is.EqualTo(FrontierThreatState.Attack));
            Assert.That(Decide(lost:true),Is.EqualTo(FrontierThreatState.Investigate));
            Assert.That(Decide(outside:true,seen:true,detect:true),Is.EqualTo(FrontierThreatState.Return));
        }
        [Test]public void ThreeArchetypesHaveDifferentActualCombatProperties()
        {
            var rules=WorldExpansionRules.Shared;var melee=rules.Enemy("melee");var ranged=rules.Enemy("ranged");var tank=rules.Enemy("resistant");
            Assert.That(ranged.Range,Is.GreaterThan(melee.Range));Assert.That(tank.Health,Is.GreaterThan(melee.Health));
            Assert.That(tank.Armour,Is.GreaterThan(melee.Armour));Assert.That(tank.Speed,Is.LessThan(melee.Speed));Assert.That(tank.Damage,Is.GreaterThan(melee.Damage));
            Assert.IsNotNull(rules.SkeletonMelee);Assert.IsNotNull(rules.SkeletonArcher);Assert.IsNotNull(rules.SkeletonMage);
        }
        [Test]public void SlowAttackerSpendsAWholeTurnAnnouncingBeforeItCanStrike()
        {
            var g=Build(out var tank,out var hero,out _);g.ConfigureHeavy(tank);BossTurn(g,tank,1);
            Assert.That(g.PrepareCampaignEnemyTurn(Vector3.zero),Is.EqualTo(CampaignEnemyTurn.Windup));Assert.IsFalse(g.ActionAvailable);Assert.That(hero.Health,Is.EqualTo(30));
            g.EndTurn();BossTurn(g,tank,g.Round);
            Assert.That(g.PrepareCampaignEnemyTurn(Vector3.zero),Is.EqualTo(CampaignEnemyTurn.Normal));Assert.IsTrue(g.ActionAvailable);
            Assert.IsTrue(g.Attack(hero,1,true));Assert.That(hero.Health,Is.LessThan(30));
        }
        [Test]public void GuardianAnnouncesLocksItsTargetCanBeDodgedAndChangesPhase()
        {
            var g=Build(out var boss,out var hero,out var ally);g.ConfigureBoss(boss,52,5,2,2.8f);
            BossTurn(g,boss,2);Assert.That(g.PrepareCampaignEnemyTurn(Vector3.zero),Is.EqualTo(CampaignEnemyTurn.Windup));
            Assert.IsTrue(g.BossTelegraphed);Assert.That(hero.Health,Is.EqualTo(30));
            g.EndTurn();BossTurn(g,boss,3);Assert.That(g.PrepareCampaignEnemyTurn(Vector3.right*10),Is.EqualTo(CampaignEnemyTurn.Detonate));
            Assert.That(g.BossTarget,Is.EqualTo(Vector3.zero));Assert.IsTrue(g.DetonateBoss(m=>m==ally?Vector3.right*4:Vector3.zero));
            Assert.That(hero.Health,Is.LessThan(30));Assert.That(ally.Health,Is.EqualTo(18));Assert.IsFalse(g.BossTelegraphed);
            boss.Health=26;g.EndTurn();BossTurn(g,boss,4);g.PrepareCampaignEnemyTurn(Vector3.zero);
            Assert.That(g.BossPhase,Is.EqualTo(2));Assert.That(boss.Profile.Damage,Is.EqualTo(6));Assert.That(g.BossRadius,Is.GreaterThan(2.8f));
        }
    }
    public sealed class WorldExpansion03EnemyPlayTests
    {
        [UnityTest,Timeout(600000)]public IEnumerator RealPatrolPerceptionHeavyEnemyAndGuardianPhases()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;var flow=Object.FindAnyObjectByType<DemoFlow>();var d=flow.Director;var game=flow.Session;
            Directory.CreateDirectory("Logs/WorldExpansion03");flow.SlotPath="Logs/WorldExpansion03/enemies.json";d.SavePathOverride=flow.SlotPath;
            yield return WorldExpansion03Fixture.Prepare(flow,"warrior");
            yield return WorldExpansion03Fixture.LeaveForRuins(flow);
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();dungeon.TestSeed=42;
            var brainNode=new GameObject("QA · bounded frontier patrol");var brain=brainNode.AddComponent<FrontierThreatBrain>();
            brain.Configure(flow,CampaignEncounterKind.Resistant,new Vector3(85,0,3),()=>dungeon.Inside,()=>game.State.Facts.Contains("wge03:convoy-fight"),
                ()=>dungeon.BeginCampaignEncounter("wge03:convoy-fight",new Vector3(86,0,0),CampaignEncounterKind.Resistant));
            yield return WorldExpansion03Fixture.Until(()=>brain.Actor!=null,6,"patrol spawned");
            yield return UxExperienceRoute.Wait(1);Assert.IsTrue(brain.Actor.gameObject.activeInHierarchy);
            Assert.IsTrue(d.Hero.Warp(new Vector3(85,0,-2)));var party=Object.FindAnyObjectByType<PartyWorld>();Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            yield return WorldExpansion03Fixture.Until(()=>d.Encounter.GroupActive,15,"real perception starts the shared encounter");
            var tank=d.Encounter.Group.Members.Single(m=>m.Id=="enemy-0");var archer=d.Encounter.Group.Members.Single(m=>m.Id=="enemy-1");
            Assert.That(tank.Armour,Is.EqualTo(2));Assert.That(tank.Profile.Health,Is.EqualTo(26));Assert.That(archer.Profile.Range,Is.EqualTo(6));
            yield return DemoCapture.Save("Logs/WorldExpansion03/enemy-archetypes.png",1920,1080);
            d.Encounter.Clear();d.Execute("explore");Object.Destroy(brainNode);yield return null;
            game.State.Health=game.HeroProfile.Health;foreach(var c in game.State.Companions)c.Health=TroopProgression.Profile(c,party.Roles.Find(c.Role)).Health;
            Assert.IsTrue(d.Hero.Warp(new Vector3(83,0,-2)));Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            Assert.IsTrue(dungeon.BeginCampaignEncounter("wge03:boss-fight",new Vector3(86,0,0),CampaignEncounterKind.Boss));
            var warned=false;var phaseTwo=false;var until=Time.realtimeSinceStartup+180;
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<until)
            {
                var g=d.Encounter.Group;phaseTwo|=g.BossPhase==2;
                if(g.BossTelegraphed&&!warned){warned=true;yield return DemoCapture.Save("Logs/WorldExpansion03/guardian-warning.png",1920,1080);}
                if(g.Current.Hero)
                {
                    d.Encounter.SelectGroupTarget("enemy-0");
                    // Deliberately defend through the first signal to exercise the real blast.
                    if(g.BossTelegraphed&&g.Round<=3){d.Encounter.GroupGuard();d.Encounter.GroupEnd();}
                    else yield return WorldExpansion03CombatDriver.HeroTurn(d);
                }
                yield return UxExperienceRoute.Wait(.15f);
            }
            File.WriteAllText("Logs/WorldExpansion03/guardian-result.txt","hp="+game.State.Health+" active="+d.Encounter.GroupActive+" warned="+warned+" phase2="+phaseTwo);
            Assert.IsTrue(warned,"guardian announced a real attack");Assert.IsTrue(phaseTwo,"guardian entered second phase");
            Assert.IsTrue(game.State.Facts.Contains("wge03:boss-fight"),"guardian victory; see guardian-result.txt");
            Assert.IsFalse(dungeon.BeginCampaignEncounter("wge03:boss-fight",new Vector3(86,0,0),CampaignEncounterKind.Boss),"unique guardian cannot be farmed");
            Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());Assert.IsTrue(game.State.Facts.Contains("wge03:boss-fight"));
            LogAssert.NoUnexpectedReceived();
        }
    }
}
