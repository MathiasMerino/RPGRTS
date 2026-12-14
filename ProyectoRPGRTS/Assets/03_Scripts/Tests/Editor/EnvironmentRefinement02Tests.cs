using System;
using System.Collections;
using System.IO;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class EnvironmentRefinement02Tests
    {
        [UnityTest, Timeout(90000)]
        public IEnumerator PlayablePilot()
        {
            var scene = EditorSceneManager.OpenScene(VillaTripoAuthor.RefinementScene);
            Assert.IsTrue(scene.isLoaded);
            yield return new EnterPlayMode();
            yield return ValidatePilot();
        }

        private static IEnumerator ValidatePilot()
        {
            yield return null;
            yield return null;
            var world = GameObject.Find(VillaTripoAuthor.WorldName);
            var terrain = world.GetComponentInChildren<Terrain>();
            var data = terrain.terrainData;
            Assert.That(data.terrainLayers.Length, Is.EqualTo(8));
            Assert.That(data.terrainLayers, Has.All.Matches<TerrainLayer>(layer => layer.diffuseTexture != null));
            Assert.That(terrain.GetComponent<TerrainCollider>().terrainData, Is.SameAs(data));
            var detail = world.transform.Find(VillaTripoAuthor.RefinementName);
            Assert.That(detail.GetComponentsInChildren<MeshRenderer>().Length, Is.GreaterThan(1));
            Assert.That(detail.GetComponentsInChildren<Collider>(), Is.Empty);

            var flow = Object.FindAnyObjectByType<DemoFlow>();
            Assert.That(Path.GetFileName(flow.SlotPath), Is.EqualTo("villa-refinement-02-v1.json"));
            var report = $"Logs/EnvironmentRefinement02/Play-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(report);
            flow.SlotPath = report + "/qa-slot.json";
            flow.Director.SavePathOverride = flow.SlotPath;
            flow.Front.Controls["new"].onClick.Invoke();
            flow.Front.Controls["class-warrior"].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();
            flow.Front.Controls["skip"].onClick.Invoke();

            var hero = flow.Director.Hero;
            var commands = Object.FindAnyObjectByType<PlayerCommands>();
            var camera = flow.CameraRig.GetComponent<Camera>();
            Assert.IsTrue(hero.Agent.isOnNavMesh && camera.orthographic);
            Assert.That(camera.transform.eulerAngles.x, Is.EqualTo(40).Within(.25f));
            var landmarks = world.transform.Find("Anclajes RPG y RTS");
            foreach (var name in new[] { "Plaza", "Mercado", "Capilla", "Residencias", "Acceso oeste", "Acceso este" })
            {
                var anchor = landmarks.Find(name).position;
                Assert.IsTrue(NavMesh.SamplePosition(anchor, out var hit, 1.25f, NavMesh.AllAreas), name);
                var route = new NavMeshPath();
                Assert.IsTrue(hero.Agent.CalculatePath(hit.position, route), name);
                Assert.That(route.status, Is.EqualTo(NavMeshPathStatus.PathComplete), name);
            }
            foreach (Transform lot in world.transform.Find("Casas Tripo · lotes de muestra"))
            {
                var box = lot.GetComponent<BoxCollider>();
                Assert.IsNotNull(box);
                Assert.IsFalse(NavMesh.SamplePosition(lot.TransformPoint(box.center) - Vector3.up * box.center.y, out _, .2f, NavMesh.AllAreas), lot.name);
            }

            yield return UxExperienceRoute.Wait(.55f);
            var plaza = landmarks.Find("Plaza").position;
            var pathPoint = Vector3.Lerp(hero.transform.position, plaza, .64f);
            Assert.IsTrue(commands.IssuePointer(camera.WorldToScreenPoint(pathPoint), false, false));
            yield return UxExperienceRoute.Arrive(hero);
            Assert.That(Vector3.Distance(hero.transform.position, pathPoint), Is.LessThan(.60f));
            yield return WorldExplorationRoute.MoveTo(flow, plaza);
            yield return UxExperienceRoute.Wait(.5f);
            Assert.That(Vector3.Distance(flow.CameraRig.Focus, hero.transform.position), Is.LessThan(.65f));

            var hud = flow.ExistingHud;
            hud.FindControl("page-inventory").onClick.Invoke();
            yield return null;
            Assert.That(hud.ActivePage, Is.EqualTo(ExplorationPage.Inventory));
            Assert.IsTrue(hud.CompactView.WindowOpen);
            hud.FindControl("close").onClick.Invoke();
            yield return null;
            Assert.IsFalse(hud.CompactView.WindowOpen);

            flow.CameraRig.FollowTarget = null;
            flow.CameraRig.FocusOn(new Vector3(-9.4f, 0, -4.1f));
            flow.CameraRig.SetZoom(9.2f);
            yield return UxExperienceRoute.Wait(.9f);
            yield return DemoCapture.Save(report + "/Villa-1920x1080.png", 1920, 1080);

            Assert.IsTrue(hero.Warp(new Vector3(-14.4f, 0, -10.4f)));
            hero.transform.rotation = Quaternion.Euler(0, 215, 0);
            flow.CameraRig.FocusOn(new Vector3(-13.8f, 0, -6.5f));
            flow.CameraRig.SetZoom(6.7f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return DemoCapture.Save(report + "/Casa y sendero-1920x1080.png", 1920, 1080);
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }
    }
}