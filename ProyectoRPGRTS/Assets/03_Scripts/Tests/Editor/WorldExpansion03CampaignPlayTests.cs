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
    public sealed class WorldExpansion03CampaignPlayTests
    {
        [UnityTest,Timeout(600000)]public IEnumerator WarriorChapterThreeKeepConvoy()
        {EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route("warrior","keep");yield return new ExitPlayMode();}
        [UnityTest,Timeout(600000)]public IEnumerator MageChapterThreeAidConvoy()
        {EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route("mage","aid");yield return new ExitPlayMode();}
        [UnityTest,Timeout(600000)]public IEnumerator MonkChapterThreeAidConvoy()
        {EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route("monk","aid");yield return new ExitPlayMode();}
        private static IEnumerator Route(string owner,string choice)
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();var party=Object.FindAnyObjectByType<PartyWorld>();
            var world=flow.GetComponent<WorldExploration>();var chapter=flow.GetComponent<WorldExpansionChapter>();
            var folder="Logs/WorldExpansion03/campaign-"+owner;Directory.CreateDirectory(folder);File.WriteAllText(folder+"/balance.txt","");
            flow.SlotPath=folder+"/campaign.json";d.SavePathOverride=flow.SlotPath;
            yield return WorldExpansion03Fixture.Prepare(flow,owner);
            var companionIds=game.State.Companions.Select(c=>c.Id).ToArray();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));
            yield return WorldExpansion03Fixture.Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"village");
            yield return WorldExpansion03ChapterDriver.FirstMission(flow,false);
            // Actual optional delivery, once. The old chapter fixture is explicitly documented.
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ScoutId);
            Assert.That(game.State.Campaign03.SupplyRuns,Is.EqualTo(1));
            Assert.IsTrue(d.Hero.Warp(dungeon.SurfaceReturn));Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            var map=flow.GetComponent<RegionalMapView>();map.Open();Assert.IsTrue(map.Travel("ruins"),"travel from actual existing entrance");
            yield return UxExperienceRoute.Wait(.6f);dungeon.TestSeed=42;
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ConvoyId);
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.Clue));
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ConvoyId);
            yield return Fight(WorldCampaignOperations.ConvoyFight,false);
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ConvoyId,false);
            yield return DemoCapture.Save(folder+"/convoy-choice.png",1366,768);
            if(choice=="keep")world.AlternativeButton.onClick.Invoke();else world.ConfirmButton.onClick.Invoke();
            Assert.That(game.State.Campaign03.ConvoyChoice,Is.EqualTo(choice));
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.ConvoyClaimed));
            Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());
            Assert.That(game.State.Campaign03.ConvoyChoice,Is.EqualTo(choice));Assert.IsFalse(WorldCampaignOperations.ChooseConvoy(game.State,game.Settlement,choice=="aid"?"keep":"aid"));
            yield return BackToBase();
            Assert.IsTrue(EquipmentOperations.ForgeSigil(game.State));Assert.IsTrue(game.EquipItem("warden-sigil"));
            // Keep the equipped copies. Sell the starter gear to reserve room for the final unique reward.
            foreach(var id in new[]{"training-sword","cloth","field-bow"})
                while(game.State.Items.Any(i=>i.Id==id&&i.Count>0)&&id!=game.State.Weapon&&id!=game.State.Armour&&id!=game.State.Accessory)
                    if(!EquipmentOperations.Sell(game.State,id,game.Rules))break;
            yield return Recover();
            var manage=flow.GetComponent<KingdomPanel>();manage.Open();Assert.IsTrue(manage.IsOpen);manage.Close();
            Assert.IsTrue(CampaignKingdomOperations.ChooseDoctrine(game.State,owner=="mage"?1:2));
            var panel=flow.GetComponent<DemoSettlementPanel>();Assert.IsTrue(panel.SelectBlueprint("palisade"));
            Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+new Vector3(10,0,-4)));d.Execute("explore");
            foreach(var role in new[]{"swordsman","swordsman","archer"})Assert.IsTrue(panel.Recruit(role));
            yield return WorldExpansion03Fixture.Until(()=>game.State.Army.Count==3,30,"three guards from real queue");
            var oldChapter=flow.GetComponent<KingdomEvolutionChapter>();Assert.IsTrue(oldChapter.AssignGuards());Assert.IsTrue(oldChapter.BeginDefense());
            var war=d.Rts;Assert.IsTrue(war.SetCampaignFormation(1));war.SelectAll();Assert.IsTrue(war.Command(war.DefensePost,null,false));
            yield return WorldExpansion03Fixture.Until(()=>!war.Preparing,25,"real two-wave deployment");
            var statuses=new List<RtsUnitStatus>();var end=Time.realtimeSinceStartup+90;var second=false;
            while(war.Active&&Time.realtimeSinceStartup<end)
            {
                second|=war.FrontierWave==2;war.CopyStatus(statuses);
                var enemy=statuses.FirstOrDefault(u=>u.Team==1&&u.Health>0&&u.Unit.gameObject.activeInHierarchy);
                if(enemy.Unit!=null){war.SelectAll();war.Command(enemy.Unit.transform.position,enemy.Unit.GetComponentInChildren<Collider>(),false);war.HeroAction("technique");}
                yield return UxExperienceRoute.Wait(.4f);
            }
            Record("assault");
            Assert.IsTrue(second&&war.LastResolvedVictory==true,"two-wave victory "+game.LastMessage);
            yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.AssaultReport));
            yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.BossSupplies));
            yield return Recover();
            yield return WorldExpansion03Fixture.LeaveForRuins(flow);yield return UxExperienceRoute.Wait(.6f);
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ShrineId);
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ShrineId);
            yield return Fight(WorldCampaignOperations.BossFight,true);
            Assert.That(WorldExpansion03CombatDriver.Dodges,Is.GreaterThan(0),"actual hero grid movement escaped a locked boss signal");
            yield return BackToBase();
            yield return WorldExpansion03ChapterDriver.Talk(flow,KingdomEvolutionChapter.LinkId);
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.Done),"final reward "+game.LastMessage);
            Assert.IsTrue(game.State.Items.Any(i=>i.Id==EquipmentOperations.AdvancedWeapon(owner)));
            Assert.That(game.State.HeroLevel,Is.GreaterThanOrEqualTo(5));Assert.That(game.State.Kingdom.Level,Is.EqualTo(3));
            Assert.That(game.State.Companions.Select(c=>c.Id),Is.EquivalentTo(companionIds),"identities preserved through travel/combats/load");
            Assert.IsTrue(d.Save(flow.SlotPath),PrototypeSaveStore.LastWriteFailure);Assert.IsTrue(flow.Continue());
            Assert.IsTrue(game.State.Facts.Contains(WorldCampaignOperations.Done));Assert.IsTrue(ProgressionOperations.Valid(game.State,game.Rules));
            yield return DemoCapture.Save(folder+"/chapter-complete.png",1920,1080);
            LogAssert.NoUnexpectedReceived();
            IEnumerator Fight(string fact,bool boss)
            {
                Assert.IsTrue(d.Encounter.GroupActive,fact);WorldExpansion03CombatDriver.Dodges=0;
                Assert.That(d.Encounter.Group.Members.Count(m=>!m.Hero&&!m.Hostile),Is.EqualTo(2),"both equipped companions physically joined");
                var companionActions=0;
                void Action(CombatFeedback feedback){if(d.Encounter.Group!=null&&!d.Encounter.Group.Current.Hero&&!d.Encounter.Group.Current.Hostile)companionActions++;}
                d.Encounter.GroupActionResolved+=Action;
                var until=Time.realtimeSinceStartup+200;var captured=false;
                while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<until)
                {
                    var g=d.Encounter.Group;
                    if(boss&&g.BossTelegraphed&&!captured)
                    {yield return UxExperienceRoute.Wait(.2f);yield return DemoCapture.Save(folder+"/guardian-telegraph.png",1920,1080);captured=true;}
                    if(g.Current.Hero)
                    {
                        var target=g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0&&m.Id=="enemy-1")??g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0);
                        if(target!=null)d.Encounter.SelectGroupTarget(target.Id);
                        yield return WorldExpansion03CombatDriver.HeroTurn(d,boss);
                    }
                    yield return UxExperienceRoute.Wait(.15f);
                }
                d.Encounter.GroupActionResolved-=Action;Record(fact);File.AppendAllText(folder+"/balance.txt","companion_actions="+companionActions+"\n");
                Assert.That(companionActions,Is.GreaterThan(0),"actual companion actions");
                Assert.IsTrue(game.State.Facts.Contains(fact),fact+" see "+folder+"/balance.txt");
            }
            IEnumerator BackToBase()
            {
                Assert.IsTrue(dungeon.Travel(false));
                Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
                yield return WorldExpansion03Fixture.Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"back to persistent realm");
                Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));Assert.IsTrue(party.Regroup(d.Hero.transform.position));
            }
            IEnumerator Recover()
            {
                for(var i=0;i<6;i++)
                {
                    var need=game.State.Health<game.HeroProfile.Health||game.State.Companions.Any(c=>c.InParty&&c.Health<TroopProgression.Profile(c,party.Roles.Find(c.Role)).Health);
                    if(!need)break;
                    if(game.State.Health<game.HeroProfile.Health&&dungeon.CanShortRest)
                    {Assert.IsTrue(dungeon.TryShortRest());yield return WorldExpansion03Fixture.Until(()=>!dungeon.Resting,12,"real paid short rest");}
                    if(game.State.Companions.Any(c=>c.InParty&&c.Health<TroopProgression.Profile(c,party.Roles.Find(c.Role)).Health))
                    {Assert.IsTrue(dungeon.Rest());yield return WorldExpansion03Fixture.Until(()=>!dungeon.Resting,14,"real group camp rest");}
                }
            }
            void Record(string stage)=>File.AppendAllText(folder+"/balance.txt",$"{stage} hp={game.State.Health}/{game.HeroProfile.Health} xp={game.State.Experience} level={game.State.HeroLevel} companions={string.Join(",",game.State.Companions.Select(c=>c.DisplayName+":"+c.Health))} dodges={WorldExpansion03CombatDriver.Dodges}\n");
        }
    }
}
