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
    public sealed class WorldExpansion03SkillTests
    {
        private static CampaignSkillDefinition Def(string id)=>WorldExpansionRules.Shared.Skill(id);
        private static GroupTurnSequence Group(string owner="warrior",int heroHp=20,int allyHp=20)
        {
            var members=new List<TacticalCombatant>();
            void Add(string id,bool hero,bool hostile,int hp)
            {
                var health=hp;var p=new ClassProfile(hero?owner:"warrior",id,20,5,6,3);
                p.Combat=new HeroCombatModifiers{Accuracy=100,Defense=12,FocusCapacity=2};
                members.Add(new TacticalCombatant{Id=id,Title=id,Hero=hero,Hostile=hostile,Profile=p,ReadHealth=()=>health,WriteHealth=v=>health=v});
            }
            Add("hero",true,false,heroHp);Add("ally",false,false,allyHp);Add("near",false,true,20);Add("far",false,true,20);
            var g=new GroupTurnSequence(members,17);HeroTurn(g);return g;
        }
        private static void HeroTurn(GroupTurnSequence g){for(var i=0;i<g.Members.Count*2&&!g.Current.Hero;i++)Assert.IsTrue(g.EndTurn());Assert.IsTrue(g.Current.Hero);}
        [Test]public void SharedDefinitionsKeepThreeDifferentClassKits()
        {
            var rules=WorldExpansionRules.Shared;Assert.IsNotNull(rules);Assert.That(rules.Skills.Length,Is.EqualTo(6));
            Assert.That(rules.Skills.Select(s=>s.Id).Distinct().Count(),Is.EqualTo(6));
            foreach(var owner in new[]{"warrior","mage","monk"})Assert.That(rules.Skills.Count(s=>s.ClassId==owner),Is.EqualTo(2));
        }
        [Test]public void GuardConsumesOneActionAndItsDefenceExpiresOnTheNextOwnTurn()
        {
            var g=Group();var hero=g.Current;var skill=Def("iron-guard");
            Assert.IsTrue(g.UseCampaignSkill(skill,4,null,0,true,_=>0));
            Assert.That(g.CampaignDefense(hero),Is.EqualTo(2));Assert.That(g.TechniqueFocus,Is.EqualTo(1));Assert.IsFalse(g.ActionAvailable);
            Assert.IsFalse(g.UseCampaignSkill(skill,4,null,0,true,_=>0));Assert.That(g.TechniqueFocus,Is.EqualTo(1));
            g.EndTurn();HeroTurn(g);Assert.That(g.CampaignDefense(hero),Is.Zero);
            Assert.That(g.CampaignCooldown(skill.Id),Is.GreaterThan(0));
        }
        [Test]public void RuneChangesRealHealthStopsMovementAndDoesNotSpendOnInvalidTarget()
        {
            var g=Group("mage");var target=g.Members.Single(m=>m.Id=="near");var skill=Def("binding-rune");
            Assert.IsFalse(g.UseCampaignSkill(skill,4,target,9,true,_=>0));Assert.That(g.TechniqueFocus,Is.EqualTo(2));
            Assert.IsTrue(g.UseCampaignSkill(skill,4,target,4,true,_=>0));Assert.That(target.Health,Is.LessThan(20));Assert.IsTrue(g.CampaignRooted(target));
            while(g.Current!=target)g.EndTurn();
            Assert.That(g.MovementRemaining,Is.Zero);Assert.IsFalse(g.Move(.1f));
            g.EndTurn();Assert.IsFalse(g.CampaignRooted(target));
        }
        [Test]public void BlastOnlyDamagesActualTargetsInsideItsRadius()
        {
            var g=Group("mage");var target=g.Members.Single(m=>m.Id=="near");var far=g.Members.Single(m=>m.Id=="far");
            Assert.IsTrue(g.UseCampaignSkill(Def("elemental-burst"),4,target,4,true,m=>m==target?0:6));
            Assert.That(target.Health,Is.LessThan(20));Assert.That(far.Health,Is.EqualTo(20));
            Assert.That(g.TechniqueFocus,Is.Zero);Assert.That(g.CampaignHits.Count,Is.EqualTo(1));
            Assert.That(g.CampaignHits[0].Resolution.Damage,Is.EqualTo(20-target.Health));
        }
        [Test]public void MonkMovementAndRecoveryHaveRealLimitsAndCannotHealForFreeAtFullHealth()
        {
            var g=Group("monk");var enemy=g.Members.Single(m=>m.Id=="near");
            Assert.IsTrue(g.UseCampaignSkill(Def("swift-step"),4,null,0,true,_=>0));
            Assert.That(g.MovementRemaining,Is.EqualTo(6));Assert.IsFalse(g.Opportunity(enemy,g.Current));
            Assert.IsTrue(g.Move(6));Assert.IsFalse(g.Move(.1f));
            var healed=Group("monk",10,4);var hero=healed.Current;var ally=healed.Members.Single(m=>m.Id=="ally");
            Assert.IsTrue(healed.UseCampaignSkill(Def("inner-discipline"),4,null,0,true,_=>1));
            Assert.That(hero.Health,Is.EqualTo(14));Assert.That(ally.Health,Is.EqualTo(8));Assert.That(healed.TechniqueFocus,Is.EqualTo(1));
            var full=Group("monk");Assert.IsFalse(full.UseCampaignSkill(Def("inner-discipline"),4,null,0,true,_=>0));Assert.That(full.TechniqueFocus,Is.EqualTo(2));
        }
        [Test]public void RallyAffectsTheCompanionsActualAttackAndDuelUsesTheSameBudget()
        {
            var g=Group();Assert.IsTrue(g.UseCampaignSkill(Def("war-cry"),4,null,0,true,_=>1));
            var ally=g.Members.Single(m=>m.Id=="ally");while(g.Current!=ally)g.EndTurn();
            Assert.IsTrue(g.Attack(g.Members.Single(m=>m.Id=="near"),1,true));
            Assert.That(g.LastResolution.Modifier,Is.EqualTo(HeroActionRules.Accuracy(ally.Profile)+2));
            var profile=new ClassProfile("mage","Mage",20,5,8,3){Combat=new HeroCombatModifiers{Accuracy=100,FocusCapacity=2}};
            var duel=new TurnBattle(profile,20,0,0,17,false,30,2);
            Assert.IsTrue(duel.UseCampaignSkill(Def("binding-rune"),4,4,true));Assert.IsTrue(duel.CampaignEnemyRooted);
            Assert.That(duel.EnemyHealth,Is.LessThan(30));Assert.That(duel.TechniqueFocus,Is.EqualTo(1));
            Assert.IsFalse(duel.UseCampaignSkill(Def("binding-rune"),4,4,true));duel.EndTurn(false);
            Assert.IsFalse(duel.CampaignEnemyRooted);
        }
    }
    public sealed class WorldExpansion03SkillPlayTests
    {
        [UnityTest,Timeout(360000)]public IEnumerator SixSkillsUseTheExistingEncounterAndTheVisibleButtons()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var s=flow.Session;var d=flow.Director;
            Directory.CreateDirectory("Logs/WorldExpansion03");
            foreach(var owner in new[]{"warrior","mage","monk"})
            {
                if(flow.IsPlaying){d.Encounter.Clear();d.Execute("explore");}
                flow.SlotPath="Logs/WorldExpansion03/skills-"+owner+".json";d.SavePathOverride=flow.SlotPath;
                Assert.IsTrue(flow.StartNew("Prueba de técnicas",owner,"human"));flow.CompleteIntro();
                foreach(var m in Chapter01Log.For(s.State))
                {foreach(var o in m.Objectives)if(!s.State.Facts.Contains(o.Key))s.State.Facts.Add(o.Key);
                 if(!s.State.Facts.Contains(m.Completion))s.State.Facts.Add(m.Completion);s.AwardForFact(m.Completion);}
                foreach(var fact in new[]{"demo-camp-secured","umbral-battle-1","umbral-battle-2","umbral-reward"})
                {if(!s.State.Facts.Contains(fact))s.State.Facts.Add(fact);s.AwardForFact(fact);}
                s.State.Demo.Chapter=DemoChapter.Settlement;s.State.Health=s.HeroProfile.Health;
                var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));
                var skills=WorldExpansionRules.Shared.Skills.Where(x=>x.ClassId==owner).ToArray();
                for(var index=0;index<skills.Length;index++)
                {
                    d.Encounter.Clear();Assert.IsTrue(d.Execute("explore"));s.State.Health=s.HeroProfile.Health;
                    Assert.IsTrue(d.Hero.Warp(new Vector3(75,0,-2)));Assert.IsTrue(d.Encounter.BeginGroup(new Vector3(78,0,0),42));
                    var end=Time.realtimeSinceStartup+18;
                    while(d.Encounter.GroupActive&&!d.Encounter.Group.Current.Hero&&Time.realtimeSinceStartup<end)yield return null;
                    Assert.IsTrue(d.Encounter.Group.Current.Hero);
                    var g=d.Encounter.Group;var target=g.Members.First(m=>m.Hostile&&m.Health>0);d.Encounter.SelectGroupTarget(target.Id);
                    if(skills[index].Effect==CampaignSkillEffect.Recovery)s.State.Health=Math.Max(1,s.HeroProfile.Health-6);
                    var view=Object.FindAnyObjectByType<CampaignSkillsView>();yield return UxExperienceRoute.Wait(.3f);
                    Assert.IsTrue(view.Buttons[index].gameObject.activeInHierarchy);Assert.IsTrue(view.Buttons[index].interactable,skills[index].Id);
                    var focus=g.TechniqueFocus;var before=s.State.Health;
                    view.Buttons[index].onClick.Invoke();yield return null;
                    Assert.That(g.TechniqueFocus,Is.EqualTo(focus-skills[index].Focus));Assert.IsFalse(g.ActionAvailable);
                    Assert.That(d.Encounter.CampaignCooldown(skills[index].Id),Is.EqualTo(skills[index].CooldownRounds));
                    if(skills[index].Effect==CampaignSkillEffect.Recovery)Assert.That(s.State.Health,Is.GreaterThan(before));
                    if(skills[index].Effect==CampaignSkillEffect.Step)
                    {Assert.IsTrue(d.Encounter.GroupMove(new Vector3(80,0,-2)));yield return UxExperienceRoute.Arrive(d.Hero);Assert.That(d.Hero.transform.position.x,Is.GreaterThan(79));}
                    flow.CameraRig.FocusOn(d.Hero.transform.position);
                    yield return DemoCapture.Save("Logs/WorldExpansion03/skills-"+owner+"-"+index+".png",1920,1080);
                }
            }
            d.Encounter.Clear();d.Execute("explore");LogAssert.NoUnexpectedReceived();
        }
    }
}
