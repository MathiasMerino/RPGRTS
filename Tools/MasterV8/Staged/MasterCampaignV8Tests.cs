using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;using Aethernia;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
 public sealed class MasterCampaignV8Tests
 {
    [Serializable]class ArcReport { public bool passed,chapter4,chapter5;public string folder,race,cls,limits; }
    [Test]public void ChapterRewardsRejectOutOfOrderAndCannotRepeat()
    {
        var s=new PrototypeState{Demo=new DemoProgress()};int gold=s.Gold;
        Assert.IsFalse(MasterCampaignRules.ClaimFour(s));Assert.IsFalse(MasterCampaignRules.Finish(s,true));Assert.That(s.Gold,Is.EqualTo(gold));
        Assert.IsFalse(MasterCampaignRules.StartFour(s));s.Facts.Add(WorldCampaignOperations.Done);
        Assert.IsTrue(MasterCampaignRules.StartFour(s));Assert.IsFalse(MasterCampaignRules.StartFour(s));
        int target=MasterCampaignRules.ProductionTarget(s);s.Demo.Produced++;Assert.That(MasterCampaignRules.ProductionTarget(s),Is.EqualTo(target));
        s.InPlayerSettlement=true;s.Facts.Add(MasterCampaignRules.Defense);Assert.IsTrue(MasterCampaignRules.ClaimFour(s));
        Assert.IsFalse(MasterCampaignRules.ClaimFour(s));Assert.That(s.Gold,Is.EqualTo(gold+25));
        Assert.IsTrue(MasterCampaignRules.StartFive(s));Assert.IsFalse(MasterCampaignRules.StartFive(s));
        s.Facts.Add(MasterCampaignRules.FinalFight);Assert.IsTrue(MasterCampaignRules.Finish(s,true));
        Assert.IsFalse(MasterCampaignRules.Finish(s,false));Assert.IsFalse(s.Facts.Contains(MasterCampaignRules.Prefix+"watch"));Assert.That(s.Gold,Is.EqualTo(gold+65));
    }
    [UnityTest,Timeout(600000)]public IEnumerator ChaptersFourAndFiveFromRealChapterThreeSave()
    {
        EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route();yield return new ExitPlayMode();
    }
    static IEnumerator Route()
    {
        yield return null;yield return null;
        var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
        string source="Logs/WorldExpansion03/campaign-warrior/campaign.json";
        Assert.IsTrue(File.Exists(source),"Run the native Chapter III route first; no fabricated prior chapter facts.");
        string dir="Logs/MasterV8/arc45-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(dir);
        flow.SlotPath=dir+"/campaign.json";File.Copy(source,flow.SlotPath);d.SavePathOverride=flow.SlotPath;
        Assert.IsTrue(flow.Continue(),game.LastMessage);yield return UxExperienceRoute.Wait(.4f);
        Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.Done));Assert.IsFalse(game.State.Facts.Contains(MasterCampaignRules.Four));
        var arc=flow.GetComponent<MasterCampaignArc>();Assert.IsNotNull(arc);var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();
        var party=Object.FindAnyObjectByType<PartyWorld>();var world=flow.GetComponent<WorldExploration>();
        var ids=game.State.Companions.Select(c=>c.Id).ToArray();var race=game.State.RaceId;var cls=game.State.ClassId;
        yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
        Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.Four));int target=MasterCampaignRules.ProductionTarget(game.State);
        // Make capacity through native trade when stores are full; no resource grants or artificial production.
        if(game.State.Wood>=SettlementOperations.Capacity(game.State,game.Settlement)-2)Assert.IsTrue(EquipmentOperations.SellWood(game.State));
        var panel=flow.GetComponent<DemoSettlementPanel>();
        int producer=game.State.Buildings.FindIndex(b=>b.Id=="farm");Assert.That(producer,Is.GreaterThanOrEqualTo(0));
        Assert.IsTrue(panel.SelectBuilding(producer));if(game.State.Buildings[producer].ProductionPaused)Assert.IsTrue(panel.ToggleProduction());
        if(KingdomOperations.Assigned(game.State,producer)==0)Assert.IsTrue(KingdomOperations.Assign(game.State,game.Settlement,producer),"native worker assignment");
        while(game.State.Army.Count(c=>c.Health>0)+game.State.Kingdom.Training.Count<3)Assert.IsTrue(panel.Recruit("swordsman"),game.LastMessage);
        yield return WorldExpansion03Fixture.Until(()=>game.State.Army.Count(c=>c.Health>0)>=3,40,"three trained troops");
        Assert.IsTrue(flow.GetComponent<KingdomEvolutionChapter>().AssignGuards());
        yield return WorldExpansion03Fixture.Until(()=>game.State.Demo.Produced>=target,80,"actual additional production");
        int wood=game.State.Wood,food=game.State.Food;
        yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
        Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.Prepared));Assert.That(game.State.Wood,Is.GreaterThanOrEqualTo(wood-5));Assert.That(game.State.Food,Is.GreaterThanOrEqualTo(food-3));
        yield return Recover();yield return WorldExpansion03Fixture.LeaveForRuins(flow);yield return UxExperienceRoute.Wait(.5f);
        yield return WorldExpansion03ChapterDriver.Talk(flow,MasterCampaignArc.PatrolId);yield return Fight(MasterCampaignRules.Evidence);
        yield return Back();yield return Recover();yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
        var war=d.Rts;Assert.IsTrue(war.Active&&war.MasterDefense);war.SelectAll();Assert.IsTrue(war.Command(war.DefensePost,null,false));
        yield return WorldExpansion03Fixture.Until(()=>!war.Preparing,30,"real defense deployment");
        var units=new List<RtsUnitStatus>();var limit=Time.realtimeSinceStartup+90;
        while(war.Active&&Time.realtimeSinceStartup<limit){war.CopyStatus(units);var enemy=units.FirstOrDefault(u=>u.Team==1&&u.Health>0&&u.Unit.gameObject.activeInHierarchy);
            if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction("technique");}
            yield return UxExperienceRoute.Wait(.3f);}
        Assert.IsTrue(war.LastResolvedVictory==true&&game.State.Facts.Contains(MasterCampaignRules.Defense),game.LastMessage);
        yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.FourDone));
        yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.Five));
        yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.FinalSupplies));
        yield return Recover();yield return WorldExpansion03Fixture.LeaveForRuins(flow);yield return UxExperienceRoute.Wait(.5f);
        yield return WorldExpansion03ChapterDriver.Talk(flow,MasterCampaignArc.PatrolId);yield return Fight(MasterCampaignRules.Wardens);
        yield return RecoverInRuins();yield return WorldExpansion03ChapterDriver.Talk(flow,MasterCampaignArc.SanctumId);yield return Fight(MasterCampaignRules.FinalFight);
        yield return Back();yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
        Assert.IsTrue(world.DialogueOpen,"actual resolution panel");Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.Victory));
        yield return DemoPlayerCapture.Save(dir+"/victory-1920.png",1920,1080);world.Close();
        Assert.IsTrue(d.Save(flow.SlotPath)&&flow.Continue());Assert.IsTrue(game.State.Facts.Contains(MasterCampaignRules.Victory));
        Assert.That(game.State.RaceId,Is.EqualTo(race));Assert.That(game.State.ClassId,Is.EqualTo(cls));
        Assert.That(game.State.Companions.Select(c=>c.Id),Is.EquivalentTo(ids));Assert.IsTrue(ProgressionOperations.Valid(game.State,game.Rules));
        File.WriteAllText("Logs/MasterV8/arc45-latest.json",JsonUtility.ToJson(new ArcReport{passed=true,folder=dir,race=race,cls=cls,
            chapter4=game.State.Facts.Contains(MasterCampaignRules.FourDone),chapter5=game.State.Facts.Contains(MasterCampaignRules.Victory),
            limits="Continues an actual Chapter III QA save. Native IV/V objectives, production, paid recruitment if needed, three RPG encounters, RTS defense, resolution and reload. Prior Chapter I–III routes are separate tests."},true));
        LogAssert.NoUnexpectedReceived();
        IEnumerator Fight(string fact)
        {
            Assert.IsTrue(d.Encounter.GroupActive,fact);int actions=0;
            void Action(CombatFeedback f){if(d.Encounter.Group!=null&&!d.Encounter.Group.Current.Hero&&!d.Encounter.Group.Current.Hostile)actions++;}
            d.Encounter.GroupActionResolved+=Action;float until=Time.realtimeSinceStartup+160;
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<until){var g=d.Encounter.Group;
                if(g.Current.Hero){var target=g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0&&m.Id=="enemy-1")??g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0);
                    if(target!=null)d.Encounter.SelectGroupTarget(target.Id);yield return WorldExpansion03CombatDriver.HeroTurn(d,fact==MasterCampaignRules.FinalFight);}
                yield return UxExperienceRoute.Wait(.15f);}
            d.Encounter.GroupActionResolved-=Action;
            File.AppendAllText(dir+"/balance.txt",fact+" hp="+game.State.Health+" companion_actions="+actions+"\n");
            Assert.IsTrue(game.State.Facts.Contains(fact),fact+" "+game.LastMessage);Assert.That(actions,Is.GreaterThan(0),"native companion turns");
        }
        IEnumerator Back(){Assert.IsTrue(dungeon.Travel(false));Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"back to kingdom");
            Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));Assert.IsTrue(party.Regroup(d.Hero.transform.position));}
        IEnumerator RecoverInRuins(){yield return Back();yield return Recover();yield return WorldExpansion03Fixture.LeaveForRuins(flow);yield return UxExperienceRoute.Wait(.5f);}
        IEnumerator Recover(){for(int i=0;i<9;i++){bool need=game.State.Health<game.HeroProfile.Health||game.State.Companions.Any(c=>c.InParty&&c.Health<TroopProgression.Profile(c,party.Roles.Find(c.Role)).Health);
            if(!need)break;Assert.IsTrue(dungeon.Rest(),"native camp rest");yield return WorldExpansion03Fixture.Until(()=>!dungeon.Resting,14,"camp recovery");}}
    }
 }
}
