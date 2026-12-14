using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class BuildingPlacementTests
    {
        [UnityTest, Timeout(160000)]
        public IEnumerator FarmPreviewClickCancelProductionAndRestore()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();
            yield return Play();
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        private static IEnumerator Play()
        {
            yield return null;
            yield return null;
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var director = flow.Director;
            var session = flow.Session;
            var panel = flow.GetComponent<DemoSettlementPanel>();
            var construction = director.Construction;
            var commands = Object.FindAnyObjectByType<PlayerCommands>();
            var camera = flow.CameraRig.GetComponent<Camera>();
            var report = "Logs/BuildingFix01/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            Directory.CreateDirectory(report);
            flow.SlotPath = report + "/chapter.json";
            director.SavePathOverride = flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Planta de prueba", "warrior", "human"));
            flow.CompleteIntro();

            var initial = director.Hero.transform.position;
            yield return KeyInput(Key.W, .35f);
            Assert.That(Vector3.Distance(director.Hero.transform.position, initial), Is.GreaterThan(.2f), "WASD moves the hero");
            foreach (var (key, page) in new[] { (Key.I, ExplorationPage.Inventory), (Key.C, ExplorationPage.Character), (Key.J, ExplorationPage.Overview) })
            {
                yield return KeyInput(key);
                Assert.That(flow.ExistingHud.ActivePage, Is.EqualTo(page));
                Assert.IsTrue(flow.ExistingHud.CompactView.WindowOpen);
                yield return KeyInput(Key.Escape);
                Assert.IsFalse(flow.ExistingHud.CompactView.WindowOpen);
            }
            yield return KeyInput(Key.B);
            Assert.That(session.Mode, Is.EqualTo(PrototypeMode.Exploration), "B cannot open construction in the village");
            // Seed the completed arrival and supply missions. Exercise construction through the HUD and cursor.
            var state = session.State;
            foreach (var mission in Chapter01Log.Missions.Take(2))
            {
                state.Facts.AddRange(mission.Objectives.Select(o => o.Key));
                state.Facts.Add(mission.Completion);
                session.AwardForFact(mission.Completion);
            }
            var travel = session.SettlementTravel;
            Assert.IsNotNull(travel);
            Assert.That(Chapter01Log.Current(state).Title, Is.EqualTo("La tierra prometida"));
            Assert.IsFalse(director.Execute("construct"));
            var world = flow.GetComponent<WorldExploration>();
            var oldGold = state.Gold;
            yield return OpenDialogue(Chapter01Log.Camp);
            world.ConfirmButton.onClick.Invoke();
            Assert.That(state.Gold, Is.EqualTo(oldGold + 12));
            Assert.IsTrue(state.Facts.Contains(PlayerSettlementTravel.Charter));
            Assert.IsTrue(director.Hero.Warp(travel.VillageGatePosition));
            yield return UxExperienceRoute.Wait(.25f);
            Assert.IsTrue(state.Facts.Contains(PlayerSettlementTravel.Discovered));
            var itemSnapshot = JsonUtility.ToJson(state.Items[0]);
            var experience = state.Experience;
            yield return OpenDialogue(PlayerSettlementTravel.Gate);
            world.ConfirmButton.onClick.Invoke();
            yield return AwaitTerritory(true);
            Assert.That(JsonUtility.ToJson(state.Items[0]), Is.EqualTo(itemSnapshot));
            Assert.That(state.Experience, Is.EqualTo(experience));
            Assert.That(state.Gold, Is.EqualTo(oldGold + 12));
            Assert.IsTrue(state.Facts.Contains("ch01:done-land"));
            state.Gold = 95;
            state.Wood = 60;

            yield return KeyInput(Key.B);
            Assert.That(session.Mode, Is.EqualTo(PrototypeMode.Construction));
            yield return null;
            Assert.IsTrue(state.Facts.Contains("ch01:resources"));
            var canvas = flow.ExistingHud.transform;
            Button Control(string name) => canvas.GetComponentsInChildren<Button>(true).Single(b => b.name == name);
            IEnumerator Select(string id)
            {
                var button = Control("Build " + id);
                Assert.IsTrue(button.gameObject.activeInHierarchy && button.interactable, "visible blueprint: " + id);
                button.onClick.Invoke();
                yield return null;
                Assert.IsTrue(construction.IsPlacing);
            }
            Vector2 ScreenAt(Vector3 target) => camera.WorldToScreenPoint(target);
            IEnumerator Frame(Vector3 target)
            {
                flow.CameraRig.FollowTarget = null;
                flow.CameraRig.FocusOn(target);
                flow.CameraRig.SetZoom(9);
                yield return UxExperienceRoute.Wait(.55f);
            }
            IEnumerator Commit(string id, Vector3 target)
            {
                yield return Select(id);
                yield return Frame(target);
                var screen = ScreenAt(target);
                construction.UpdatePlacementPointer(camera, screen, false);
                Assert.That(construction.PlacementStatus, Is.EqualTo("Ubicación válida"), "placement for " + id);
                var spec = session.Settlement.Find(id);
                var gold = state.Gold;
                var wood = state.Wood;
                Assert.IsFalse(commands.IssuePointer(screen, false, false), "right click cannot commit");
                Assert.IsTrue(commands.IssuePointer(screen, true, false), id + " · " + session.LastMessage);
                Assert.That(state.Gold, Is.EqualTo(gold - spec.Gold));
                Assert.That(state.Wood, Is.EqualTo(wood - spec.Wood));
                Assert.That(state.Buildings.Last().Id, Is.EqualTo(id));
                Assert.IsFalse(construction.IsPlacing);
                Physics.SyncTransforms();
                yield return UxExperienceRoute.Wait(.2f);
            }

            var origin = construction.PlotOrigin;
            // Keep the western access reserved; the old fixture used that new protected corridor.
            var access = origin + new Vector3(-7, 0, -5);
            yield return Select("townhall");
            yield return Frame(access);
            var accessGold = state.Gold; var accessWood = state.Wood;
            construction.UpdatePlacementPointer(camera, ScreenAt(access), false);
            Assert.That(construction.PlacementStatus, Does.Contain("Acceso al territorio"));
            Assert.IsFalse(commands.IssuePointer(ScreenAt(access), true, false));
            Assert.That(state.Gold, Is.EqualTo(accessGold));
            Assert.That(state.Wood, Is.EqualTo(accessWood));
            Assert.IsEmpty(state.Buildings);
            construction.CancelPlacement();
            yield return null; // The existing panel is restored by its next Update.
            var centre = origin + new Vector3(-7, 0, 5);
            var farm = origin + new Vector3(-2, 0, -6);
            var barracks = origin + new Vector3(3, 0, -6);
            yield return Commit("townhall", centre);
            Assert.IsTrue(state.Facts.Contains("ch01:centre"));
            Assert.That(SettlementOperations.PopulationCapacity(state, session.Settlement), Is.EqualTo(4));
            yield return Select("farm");
            yield return Frame(farm);
            var goldBefore = state.Gold;
            var woodBefore = state.Wood;
            var blocked = ScreenAt(centre);
            construction.UpdatePlacementPointer(camera, blocked, false);
            Assert.That(construction.PlacementStatus, Is.Not.EqualTo("Ubicación válida"));
            Assert.IsFalse(commands.IssuePointer(blocked, true, false));
            var previewPoint = ScreenAt(farm);
            construction.UpdatePlacementPointer(camera, previewPoint, false);
            Assert.That(construction.PlacementStatus, Is.EqualTo("Ubicación válida"));
            var preview = GameObject.Find("Vista previa de construcción");
            Assert.IsNotNull(preview);
            Assert.IsNotEmpty(preview.GetComponentsInChildren<MeshRenderer>());
            Assert.IsEmpty(preview.GetComponentsInChildren<Collider>());
            var moved = farm + Vector3.forward * .35f;
            construction.UpdatePlacementPointer(camera, ScreenAt(moved), false);
            Assert.That(Vector3.Distance(preview.transform.position, moved), Is.LessThan(.15f));
            Assert.IsFalse(commands.IssuePointer(previewPoint, true, true), "UI clicks cannot build");

            yield return KeyInput(Key.Escape);
            Assert.IsFalse(construction.IsPlacing, "Escape cancels the preview");
            yield return KeyInput(Key.Escape);
            Assert.That(session.Mode, Is.EqualTo(PrototypeMode.Exploration), "Escape closes idle construction");
            yield return KeyInput(Key.B);
            Assert.That(state.Buildings.Count, Is.EqualTo(1));
            Assert.That(state.Gold, Is.EqualTo(goldBefore));
            Assert.That(state.Wood, Is.EqualTo(woodBefore));
            yield return null;
            yield return Commit("farm", farm);
            Assert.IsTrue(state.Facts.Contains("ch01:producer"));
            var record = state.Buildings.Single(b => b.Id == "farm");
            Assert.IsTrue(record.ProductionPaused);
            var food = state.Food;
            Control("Toggle production").onClick.Invoke();
            Assert.IsFalse(record.ProductionPaused);
            var until = Time.realtimeSinceStartup + 40;
            while (!state.Facts.Contains("ch01:cycle") && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(state.Food, Is.GreaterThan(food));
            Assert.IsTrue(state.Facts.Contains(Chapter01Log.Missions[2].Completion));
            Assert.IsFalse(panel.Recruit("swordsman"));

            state.Facts.Add("ch01:captain");
            yield return Commit("barracks", barracks);
            Assert.IsTrue(state.Facts.Contains("ch01:barracks"));
            Assert.IsTrue(director.Hero.Warp(origin + new Vector3(11, 0, -8)));
            var beforeRecruit = state.Gold;
            Assert.IsTrue(panel.Recruit("swordsman"));
            Assert.That(state.Gold, Is.EqualTo(beforeRecruit - session.Settlement.GoldCost("swordsman")));

            Assert.IsTrue(panel.Recruit("swordsman"));
            var blockedGold = state.Gold;
            var blockedFood = state.Food;
            Assert.IsFalse(panel.Recruit("swordsman"), "two civilians and two reserved soldiers fill the centre");
            Assert.That(state.Gold, Is.EqualTo(blockedGold));
            Assert.That(state.Food, Is.EqualTo(blockedFood));
            yield return Commit("house", origin + new Vector3(-6, 0, 0));
            Assert.That(SettlementOperations.PopulationCapacity(state, session.Settlement), Is.EqualTo(8));
            Assert.IsTrue(panel.Recruit("swordsman"));

            var trainingEnd = Time.realtimeSinceStartup + 38;
            while(state.Army.Count<3&&Time.realtimeSinceStartup<trainingEnd)yield return null;
            Assert.That(state.Army.Count,Is.EqualTo(3),"paid training finished before persistence checks");
            yield return Select("townhall");
            yield return Frame(origin + new Vector3(10, 0, -3));
            Assert.IsFalse(commands.IssuePointer(ScreenAt(origin + new Vector3(10, 0, -3)), true, false));
            Assert.That(construction.PlacementStatus, Does.Contain("Ya existe"));
            construction.CancelPlacement();
            Assert.IsTrue(director.Execute("explore"));
            Assert.IsTrue(director.Save(flow.SlotPath));
            Assert.IsTrue(flow.Continue(), session.LastMessage);
            yield return null;
            Assert.That(session.State.Buildings.Select(b => b.Id), Is.EqualTo(new[] { "townhall", "farm", "barracks", "house" }));
            Assert.IsFalse(session.State.Buildings.Single(b => b.Id == "farm").ProductionPaused);
            Assert.That(session.State.Army.Count, Is.EqualTo(3));
            Assert.IsFalse(construction.CanPlace(record.Position + origin));
            Assert.IsTrue(session.State.Facts.Contains("ch01:barracks"));
            Assert.IsTrue(session.State.InPlayerSettlement);
            var savedTerritory = report + "/territory-cold.json";
            File.Copy(flow.SlotPath, savedTerritory);
            yield return OpenDialogue(PlayerSettlementTravel.ExitGate);
            world.ConfirmButton.onClick.Invoke();
            yield return AwaitTerritory(false);
            Assert.IsFalse(director.Execute("construct"));
            Assert.That(session.State.Buildings.Count, Is.EqualTo(4));
            Assert.That(session.State.Army.Count, Is.EqualTo(3));
            Assert.IsTrue(flow.Continue(), session.LastMessage);
            Assert.IsFalse(session.State.InPlayerSettlement);
            yield return OpenDialogue(PlayerSettlementTravel.Gate);
            world.ConfirmButton.onClick.Invoke();
            yield return AwaitTerritory(true);
            Assert.That(session.State.Buildings.Count, Is.EqualTo(4));
            Assert.IsFalse(construction.CanPlace(farm));
            yield return OpenDialogue(PlayerSettlementTravel.ExitGate);
            world.ConfirmButton.onClick.Invoke();
            yield return AwaitTerritory(false);
            var landScene = SceneManager.GetSceneByPath(PlayerSettlementTravel.ScenePath);
            yield return SceneManager.UnloadSceneAsync(landScene);
            Assert.IsFalse(SceneManager.GetSceneByPath(PlayerSettlementTravel.ScenePath).isLoaded);
            flow.ShowMain();
            Assert.IsTrue(flow.Continue(savedTerritory));
            yield return AwaitTerritory(true);
            Assert.That(Object.FindObjectsByType<DemoFlow>().Length, Is.EqualTo(1));
            Assert.That(session.State.Buildings.Count, Is.EqualTo(4));
            Assert.That(session.State.Army.Count, Is.EqualTo(3));
            Assert.IsFalse(construction.CanPlace(farm));

            IEnumerator OpenDialogue(string id)
            {
                var point = Object.FindObjectsByType<InteractionPoint>().Single(item => item.FactId == id);
                foreach (var direction in new[] { Vector3.back, Vector3.right, Vector3.left, Vector3.forward })
                {
                    if (!director.Hero.Warp(point.transform.position + direction)) continue;
                    Physics.SyncTransforms();
                    if (commands.RefreshNearby() != point) continue;
                    yield return KeyInput(Key.E);
                    if (world.DialogueOpen) break;
                }
                Assert.IsTrue(world.DialogueOpen && world.ConfirmButton.gameObject.activeInHierarchy, id + " " + world.DialogueText);
                yield return null;
            }

            IEnumerator AwaitTerritory(bool expected)
            {
                var deadline = Time.realtimeSinceStartup + 20;
                while ((travel.Pending || session.State.InPlayerSettlement != expected) && Time.realtimeSinceStartup < deadline)
                    yield return null;
                Assert.IsFalse(travel.Pending, "transition finished");
                Assert.That(session.State.InPlayerSettlement, Is.EqualTo(expected), session.LastMessage);
            }
        }
        internal static IEnumerator KeyInput(Key key, float hold = 0)
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var background = InputSystem.settings.backgroundBehavior;
            var editorFocus = InputSystem.settings.editorInputBehaviorInPlayMode;
            var updateMode = InputSystem.settings.updateMode;
            var runInBackground = Application.runInBackground;
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
                Application.runInBackground = true;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                InputSystem.Update();
                if (hold > 0) yield return UxExperienceRoute.Wait(hold);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                InputSystem.Update();
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorFocus;
                InputSystem.settings.updateMode = updateMode;
                Application.runInBackground = runInBackground;
            }
            yield return null;
        }
    }
}