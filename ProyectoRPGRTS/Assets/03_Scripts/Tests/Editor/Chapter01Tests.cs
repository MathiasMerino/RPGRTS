using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class Chapter01Tests
    {
        [UnityTest, Timeout(120000)]
        public IEnumerator ArrivalAndLevel()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route("monk", false, false);
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(360000)]
        public IEnumerator MonkCompletesFiveMissions()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route("monk", true, false);
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(360000)]
        public IEnumerator WarriorCompletesFiveMissions()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route("warrior", true, false);
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(360000)]
        public IEnumerator MageNegotiatesAndCanRetryDefense()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Route("mage", true, true);
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        private static IEnumerator Route(string classId, bool full, bool negotiate)
        {
            yield return null;
            yield return null;
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var chapter = flow.Session.Chapter01;
            Assert.IsNotNull(chapter);
            var world = flow.GetComponent<WorldExploration>();
            var director = flow.Director;
            var war = director.Rts;
            var session = flow.Session;
            PrototypeState State() => session.State;
            var hero = director.Hero;
            var folder = $"Logs/Chapter01/{classId}-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(folder);
            flow.SlotPath = folder + "/chapter.json";
            director.SavePathOverride = flow.SlotPath;
            chapter.Seed = 42;
            flow.Front.Controls["new"].onClick.Invoke();
            flow.Front.Controls["class-" + classId].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();
            flow.Front.Controls["skip"].onClick.Invoke();
            Assert.That(State().ClassId, Is.EqualTo(classId));
            Assert.That(Chapter01Log.Status(State(), Chapter01Log.Missions[0]), Is.EqualTo(ChapterMissionStatus.Available));
            Assert.That(Chapter01Log.Status(State(), Chapter01Log.Missions[1]), Is.EqualTo(ChapterMissionStatus.Locked));

            yield return Talk(Chapter01Log.Resident);
            Assert.IsTrue(Has("resident"));
            yield return Walk(chapter.TargetPosition);
            yield return Until(() => Has("square"), 3, "valid plaza arrival");
            yield return Talk(Chapter01Log.Camp);
            Assert.That(State().Experience, Is.EqualTo(12));
            Assert.That(State().HeroLevel, Is.EqualTo(2));
            Assert.That(ProgressionOperations.AvailablePoints(State()), Is.EqualTo(1));
            Assert.IsTrue(session.HeroProfile.Combat.TechniqueUnlocked);
            var milestones=flow.GetComponent<KingdomManagementWorld>();
            yield return Until(() => milestones!=null?milestones.NoticeVisible:chapter.NoticeVisible, 2, "visible level notice");
            if(milestones!=null)Assert.IsFalse(chapter.NoticeVisible,"only the existing kingdom banner presents a level-up");
            var celebration=Object.FindAnyObjectByType<LevelCelebrationView>();
            if(celebration!=null&&celebration.Visible)
            {
                yield return Until(()=>celebration.ReadyToConfirm,3,"level celebration entrance finishes");
                Assert.IsTrue(session.Paused&&session.WorldUiOpen,"earned level blocks gameplay");
                Canvas.ForceUpdateCanvases();var visualRoot=flow.ExistingHud.transform.Find("Level celebration");
                var earnedNumber=visualRoot.GetComponentsInChildren<TMPro.TMP_Text>().Single(t=>t.name=="Earned level");earnedNumber.ForceMeshUpdate();
                Assert.IsTrue(earnedNumber.textInfo.characterInfo.Take(earnedNumber.textInfo.characterCount).Any(c=>c.isVisible),"earned level number is actually rendered");
                foreach(var ornament in visualRoot.GetComponentsInChildren<FantasyOrnamentGraphic>()){var renderedMesh=ornament.canvasRenderer.GetMesh();Assert.IsNotNull(renderedMesh);Assert.Greater(renderedMesh.vertexCount,0,"ornamental mesh rendered: "+ornament.name);}
                yield return DemoPlayerCapture.Save(folder+"/Nivel-new-1920.png",1920,1080);
                yield return DemoPlayerCapture.Save(folder+"/Nivel-new-1366.png",1366,768);
                celebration.SkillsButton.onClick.Invoke();yield return null;
                Assert.IsFalse(celebration.Visible);Assert.IsFalse(session.Paused);
                Assert.IsTrue(flow.ExistingHud.GetComponentsInChildren<UnityEngine.UI.Button>().Any(b=>b.name=="Talent 0 1"),"celebration opens the actual class tree");
                flow.ExistingHud.ClosePanels();
            }
            flow.ExistingHud.FindControl("page-overview").onClick.Invoke();
            Assert.That(flow.ExistingHud.CompactView.Body.text, Does.Contain("Un nuevo comienzo"));
            flow.ExistingHud.FindControl("close").onClick.Invoke();
            if(celebration!=null)Assert.IsTrue(Object.FindAnyObjectByType<ProgressionPanelView>().TryLearnTalent(0,1));
            else Assert.IsTrue(session.LearnSkill(classId + "-impact"));
            Assert.That(ProgressionOperations.AvailablePoints(State()), Is.EqualTo(0));
            if (classId == "monk") yield return DemoCapture.Save(folder + "/Nivel-1366x768.png", 1366, 768);
            Assert.IsTrue(director.Save(flow.SlotPath) && flow.Continue());
            Assert.That(State().Experience, Is.EqualTo(12), "reload never repeats XP");
            if (!full) yield break;

            yield return Talk(Chapter01Log.Merchant);
            yield return Walk(chapter.TargetPosition);
            yield return Until(() => Has("wagon-arrival"), 3, "wagon reached");
            yield return Talk(Chapter01Log.Wagon);
            var oldFood = State().Food;
            yield return Talk(Chapter01Log.Wagon, negotiate);
            if (negotiate)
            {
                Assert.IsTrue(State().Facts.Contains(Chapter01Log.Supplies));
                Assert.That(State().Food, Is.EqualTo(oldFood - 2));
            }
            else yield return Fight();
            Assert.IsTrue(Has("wagon-threat"));
            yield return Talk(Chapter01Log.Wagon);
            var oldGold = State().Gold;
            yield return Talk(Chapter01Log.Merchant);
            Assert.That(State().Gold, Is.EqualTo(oldGold + (negotiate ? 10 : 16)));
            Assert.That(State().ReputationA, Is.EqualTo(negotiate ? 8 : 3));
            yield return Talk(Chapter01Log.Camp);
            if (session.SettlementTravel != null)
            {
                Assert.That(Chapter01Log.Current(State()).Id, Is.EqualTo("land"));
                yield return Travel(true);
            }
            Assert.IsFalse(chapter.MayBuild("barracks"));
            flow.ExistingHud.FindControl("page-session").onClick.Invoke();
            flow.ExistingHud.FindControl("mode-construct").onClick.Invoke();
            Assert.IsTrue(Has("resources"));
            var panel = flow.GetComponent<DemoSettlementPanel>();
            yield return Build("townhall", "centre", new Vector3(12, 0, -8));
            yield return Build("workshop", "producer", new Vector3(8, 0, -13));
            Assert.IsTrue(panel.SelectBuilding(1) && panel.ToggleProduction());
            yield return Until(() => Has("cycle"), 40, "real worker delivery");
            Assert.That(State().Demo.Produced, Is.GreaterThan(0));
            var actors = flow.GetComponent<Chapter01CampActors>();
            yield return Until(() => actors.HasWorker, 3, "worker at the active workshop");
            Assert.IsTrue(director.Execute("explore"));

            if (session.SettlementTravel != null) yield return Travel(false);
            yield return Talk(Chapter01Log.Commander);
            if (session.SettlementTravel != null) yield return Travel(true);
            yield return Build("barracks", "barracks", new Vector3(15, 0, -13));
            Assert.IsTrue(panel.Recruit("swordsman"));
            Assert.IsTrue(panel.Recruit("archer"));
            yield return Until(() => Has("recruits"), 30, "two paid recruits finished training");
            yield return Until(() => actors.GarrisonCount == 2, 3, "two recruits visible at barracks");
            Assert.IsTrue(director.Execute("explore"));
            // Prepare through the real inventory. No health grants, enemy changes or relaxed victory assertions.
            var beforeDefenseHealth=State().Health;
            var beforeDefenseRations=State().Items.Where(i=>i.Id=="ration").Sum(i=>i.Count);
            while(State().Health<session.HeroProfile.Health&&State().Items.Any(i=>i.Id=="ration"&&i.Count>0))
                Assert.IsTrue(director.Execute("ration"),"existing ration consumed before deployment");
            var spentRations=beforeDefenseRations-State().Items.Where(i=>i.Id=="ration").Sum(i=>i.Count);
            Assert.That(State().Health,Is.EqualTo(Math.Min(session.HeroProfile.Health,beforeDefenseHealth+4*spentRations)));
            File.WriteAllText(folder+"/defense-preparation.txt",$"health_before={beforeDefenseHealth} health_after={State().Health} max={session.HeroProfile.Health} rations_spent={spentRations}");
            if (session.SettlementTravel != null) yield return Travel(false);
            yield return Talk(Chapter01Log.Commander);
            yield return Deploy();

            if (negotiate)
            {
                war.SelectAll();
                Assert.IsTrue(war.Command(war.ArenaOffset + new Vector3(-12, 0, 12), null, false));
                yield return Until(() => !war.Active, 40, "withdrawal causes loss of post");
                Assert.That(war.LastResolvedVictory, Is.False);
                Assert.That(war.DefenseIntegrity, Is.Zero);
                Assert.That(Chapter01Log.Status(State(), Chapter01Log.Missions[3]), Is.EqualTo(ChapterMissionStatus.Failed));
                Assert.IsTrue(flow.Continue(), "reload saved pre-fight or failed state: " + session.LastMessage);
                yield return Talk(Chapter01Log.Commander);
                yield return Deploy();
            }
            var units = new List<RtsUnitStatus>();
            war.CopyStatus(units);
            Assert.That(units.Count(u => u.Team == 0 && !u.Hero), Is.EqualTo(2));
            var limit = Time.realtimeSinceStartup + 46;
            while (war.Active && Time.realtimeSinceStartup < limit)
            {
                war.CopyStatus(units);
                var enemy = units.Where(u => u.Team == 1 && u.Health > 0)
                    .OrderBy(u => Vector3.Distance(u.Unit.transform.position, war.DefensePost)).FirstOrDefault();
                if (enemy.Unit != null)
                {
                    war.SelectAll();
                    war.Command(enemy.Unit.transform.position, enemy.Unit.GetComponentInChildren<Collider>(), false);
                    war.HeroAction("technique");
                }
                yield return UxExperienceRoute.Wait(.55f);
            }
            Assert.That(war.LastResolvedVictory, Is.True, $"Defensa: integridad {war.DefenseIntegrity}, PV {State().Health}, enemigos {war.Enemies}");
            Assert.IsTrue(Has("wave"));
            var dungeon = Object.FindAnyObjectByType<DungeonExpedition>();
            Assert.IsFalse(dungeon.Travel(true), "ruins locked before reopening the mill");
            Assert.That(war.DefenseIntegrity, Is.GreaterThan(0));
            Assert.IsFalse(State().Facts.Contains(Chapter01Log.DefenseFailed));

            yield return Talk(Chapter01Log.Camp);
            yield return Walk(chapter.TargetPosition);
            yield return Until(() => Has("mill-arrival"), 3, "mill reached");
            yield return Talk(Chapter01Log.Mill);
            yield return Talk(Chapter01Log.Mill);
            yield return Fight();
            Assert.IsTrue(Has("mill-threat"));
            yield return Talk(Chapter01Log.Camp);
            Assert.IsTrue(chapter.IsComplete);
            Assert.That(Chapter01Log.Missions.Count(m => Chapter01Log.Status(State(), m) == ChapterMissionStatus.Completed), Is.EqualTo(5));
            Assert.That(Chapter01Log.For(State()).Count(m => Chapter01Log.Status(State(), m) == ChapterMissionStatus.Completed), Is.EqualTo(session.SettlementTravel != null ? 6 : 5));
            yield return DemoCapture.Save(folder + "/Capitulo-1920x1080.png", 1920, 1080);
            Assert.IsTrue(director.Save(flow.SlotPath));
            var saved = State().HeroPosition;
            var snapshot = JsonUtility.ToJson(State());
            Assert.IsTrue(flow.Continue(), session.LastMessage);
            Assert.That(Vector3.Distance(State().HeroPosition, saved), Is.LessThan(.25f));
            State().HeroPosition = saved;
            Assert.That(JsonUtility.ToJson(State()), Is.EqualTo(snapshot));
            Assert.IsTrue(dungeon.Travel(true) && dungeon.Inside, "chapter unlocks the existing ruin expedition");

            IEnumerator Travel(bool entering)
            {
                var gate = entering ? PlayerSettlementTravel.Gate : PlayerSettlementTravel.ExitGate;
                if (entering)
                {
                    yield return Walk(session.SettlementTravel.VillageGatePosition);
                    yield return Until(() => State().Facts.Contains(PlayerSettlementTravel.Discovered), 3, "discovered route");
                }
                yield return Talk(gate);
                yield return Until(() => !session.SettlementTravel.Pending && State().InPlayerSettlement == entering, 20, "additive region travel");
            }

            bool Has(string key) => State().Facts.Contains("ch01:" + key);
            IEnumerator Walk(Vector3 point)
            {
                Assert.IsTrue(hero.TryMoveTo(point), $"route to {point}");
                yield return UxExperienceRoute.Arrive(hero);
                Assert.That(Vector3.Distance(hero.transform.position, point), Is.LessThan(.75f), $"arrival at {point}");
            }
            IEnumerator Talk(string id, bool alternative = false)
            {
                var point = Object.FindObjectsByType<InteractionPoint>().Single(p => p.FactId == id);
                Assert.That(point.GetComponents<InteractionPoint>().Length, Is.EqualTo(1), id);
                bool reachable = false;
                foreach (var axis in new[] { Vector3.back, Vector3.left, Vector3.forward, Vector3.right })
                {
                    if (!NavMesh.SamplePosition(point.transform.position + axis, out var nav, .55f, NavMesh.AllAreas) ||
                        !hero.TryMoveTo(nav.position)) continue;
                    yield return UxExperienceRoute.Arrive(hero);
                    var commands = Object.FindAnyObjectByType<PlayerCommands>();
                    if (commands.RefreshNearby() == point && commands.Interact()) { reachable = true; break; }
                }
                Assert.IsTrue(reachable && world.DialogueOpen, id + " · " + Chapter01Log.Next(State())?.Key + " · " + session.LastMessage);
                var button = alternative ? world.AlternativeButton : world.ConfirmButton;
                Assert.IsTrue(button.gameObject.activeInHierarchy, id + " · " + world.DialogueText);
                button.onClick.Invoke();
                yield return null;
            }
            IEnumerator Build(string id, string key, Vector3 at)
            {
                var origin = director.Construction.PlotOrigin;
                at += origin;
                var spec = session.Settlement.Find(id);
                Assert.IsTrue(panel.SelectBlueprint(id));
                if (!director.Construction.CanPlace(at))
                {
                    var candidates = from x in new[] { 5f, 9f, 12f, 15f }
                        from z in new[] { -7f, -10f, -13f, -16f, -4f } select origin + new Vector3(x, 0, z);
                    at = candidates.First(point => director.Construction.CanPlace(point));
                }
                var gold = State().Gold;
                var wood = State().Wood;
                Assert.IsTrue(director.Construction.Place(at), id + " at " + at);
                Assert.That(State().Gold, Is.EqualTo(gold - spec.Gold));
                Assert.That(State().Wood, Is.EqualTo(wood - spec.Wood));
                Assert.IsFalse(director.Construction.Place(at), "reject duplicate construction");
                Assert.That(State().Gold, Is.EqualTo(gold - spec.Gold));
                yield return Until(() => Has(key), 3, "building objective " + key);
            }
            IEnumerator Deploy()
            {
                Assert.IsTrue(war.Active && war.Preparing && war.ChapterDefense, session.LastMessage);
                war.SelectAll();
                Assert.IsTrue(war.Command(war.DefensePost, null, false), "actual formation order");
                yield return Until(() => !war.Preparing, 26, "two allies arrived at defense post");
                Assert.IsTrue(Has("formation"));
            }
            IEnumerator Fight()
            {
                Assert.That(session.Mode, Is.EqualTo(PrototypeMode.TurnCombat), session.LastMessage);
                var encounter = director.Encounter;
                Assert.IsTrue(encounter.TrySelect(encounter.Enemy.GetComponentInChildren<Collider>()));
                var end = Time.realtimeSinceStartup + 65;
                var usedTechnique = false;
                while (session.Mode == PrototypeMode.TurnCombat && !session.Paused && Time.realtimeSinceStartup < end)
                {
                    var battle = encounter.Battle;
                    if (battle.Phase == TurnPhase.Player)
                    {
                        if (classId != "mage" || Vector3.Distance(hero.transform.position, encounter.EnemyPosition) > session.HeroProfile.Range)
                        {
                            encounter.Approach();
                            yield return UxExperienceRoute.Arrive(hero);
                        }
                        if (battle.HeroHealth <= 7 && !battle.RecoveryUsed) encounter.Recover();
                        else if (encounter.Technique()) usedTechnique = true;
                        else encounter.Attack();
                        if (session.Mode == PrototypeMode.TurnCombat) director.Execute("end");
                    }
                    yield return UxExperienceRoute.Wait(.22f);
                }
                Assert.That(session.Mode, Is.EqualTo(PrototypeMode.Exploration), session.LastMessage);
                Assert.IsTrue(usedTechnique, "real class technique was accepted");
            }
        }

        private static IEnumerator Until(Func<bool> done, float seconds, string step)
        {
            var until = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(done(), step);
        }
    }
}
