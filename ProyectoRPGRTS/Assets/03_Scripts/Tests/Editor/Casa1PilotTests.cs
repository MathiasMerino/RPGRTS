using System;
using System.Collections;
using System.IO;
using System.Linq;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class Casa1PilotTests
    {
        [UnityTest] public IEnumerator CapturePilot()
        {
            EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            yield return new EnterPlayMode();
            yield return CaptureInPlayMode();
        }

        private static IEnumerator CaptureInPlayMode()
        {
            yield return null;
            yield return null;
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var cottage = GameObject.Find(Casa1Author.CottageName);
            Assert.That(cottage, Is.Not.Null);
            var installed = cottage.transform.Find(Casa1Author.Name);
            var phase = installed != null ? "After" : "Before";
            var folder = $"Logs/ENVIRONMENT01/{DateTime.UtcNow:yyyyMMdd-HHmmss}-{phase}";
            Directory.CreateDirectory(folder);
            flow.SlotPath = folder + "/qa-slot.json";
            flow.Director.SavePathOverride = flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Piloto local", "warrior", "human"));
            flow.CompleteIntro();
            var hero = flow.Director.Hero;
            var at = cottage.transform.position;
            Assert.That(hero.GetComponent<CharacterVisualPresenter>().Model.name, Does.StartWith("WarriorHuman_Visual"));
            Assert.IsTrue(NavMesh.SamplePosition(at + new Vector3(.6f, 0, -3.5f), out var walk, 1, NavMesh.AllAreas));
            Assert.IsTrue(hero.Warp(walk.position));
            hero.transform.rotation = Quaternion.Euler(0, 20, 0);
            flow.CameraRig.FollowTarget = null;
            flow.CameraRig.FocusOn(at + new Vector3(0, 0, -.75f));
            flow.CameraRig.SetZoom(5.3f);
            yield return UxExperienceRoute.Wait(1);
            foreach (var size in new[] { new Vector2Int(1920, 1080), new Vector2Int(1366, 768) })
                yield return Capture(folder, "Exploracion", size);
            var frames = new float[45];
            for (var i = 0; i < frames.Length; i++)
            {
                yield return null;
                frames[i] = Time.unscaledDeltaTime * 1000;
            }
            Array.Sort(frames);
            File.WriteAllText(folder + "/stats.txt", $"Unity Editor, 45 frames; p50 {frames[22]:0.0} ms, p95 {frames[42]:0.0} ms; " +
                $"drawCalls {UnityStats.drawCalls}, triangles {UnityStats.triangles}; center {at:F3}; hero {hero.transform.position:F3}");
            flow.CameraRig.SetZoom(8.5f);
            yield return UxExperienceRoute.Wait(.75f);
            yield return Capture(folder, "Media", new Vector2Int(1920, 1080));
            flow.Session.SetMode(PrototypeMode.Rts);
            flow.CameraRig.FocusOn(at);
            flow.CameraRig.SetZoom(17);
            yield return UxExperienceRoute.Wait(.75f);
            yield return Capture(folder, "RTS", new Vector2Int(1920, 1080));
            flow.Session.SetMode(PrototypeMode.Exploration);
            flow.CameraRig.FocusOn(at + new Vector3(0, 0, -.75f));
            flow.CameraRig.SetZoom(5.3f);
            if (installed == null)
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(Casa1Author.SourcePath);
                var material = AssetDatabase.LoadAssetAtPath<Material>(Casa1Author.MaterialPath);
                foreach (var renderer in cottage.GetComponentsInChildren<Renderer>()) renderer.enabled = false;
                var probe = TripoEnvironmentPipeline.Build(model, null, material, 4.5f, 0, TripoFootprint.VisualOnly, Vector2.zero, "Sonda temporal Casa 1");
                probe.transform.position = at;
                var box = probe.GetComponentInChildren<Renderer>().bounds;
                File.AppendAllText(folder + "/stats.txt", $"\nProbe 4.5 m: center={box.center:F3} size={box.size:F3}");
                foreach (var yaw in new[] { 0, 90, 180, 270 })
                {
                    probe.transform.rotation = Quaternion.Euler(0, yaw, 0);
                    yield return UxExperienceRoute.Wait(.45f);
                    yield return Capture(folder, $"Sonda-{yaw}", new Vector2Int(1366, 768));
                }
                Object.Destroy(probe);
            }
            else
            {
                var visual = installed.GetComponentsInChildren<MeshRenderer>();
                Assert.That(visual.Length, Is.EqualTo(1));
                Assert.IsTrue(visual[0].enabled && !visual[0].forceRenderingOff);
                var material = visual[0].sharedMaterial;
                Assert.That(material.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
                foreach (var map in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap" })
                    Assert.IsNotNull(material.GetTexture(map), map);
                Assert.IsTrue(visual[0].receiveShadows);
                Assert.That(visual[0].shadowCastingMode, Is.EqualTo(UnityEngine.Rendering.ShadowCastingMode.On));
                Assert.IsEmpty(installed.GetComponentsInChildren<Collider>().Where(c => c.enabled));
                Assert.IsTrue(cottage.GetComponent<BoxCollider>().enabled);
                Assert.IsTrue(cottage.GetComponent<NavMeshObstacle>().carving);
                Assert.IsNotNull(cottage.transform.Find("A01 · Jardín y sendero"));
                Assert.That(visual[0].bounds.size.y, Is.EqualTo(5).Within(.03f));
                var low = visual[0].bounds.min.y;
                Assert.That(low, Is.EqualTo(at.y + Casa1Author.FoundationY).Within(.02f), "the base meets the original lot");
                var commands = Object.FindAnyObjectByType<PlayerCommands>();
                var view = flow.CameraRig.GetComponent<Camera>();
                var trail = at + new Vector3(3.4f, 0, -3.12f);
                Assert.IsTrue(NavMesh.SamplePosition(trail, out var step, .4f, NavMesh.AllAreas));
                Assert.IsTrue(commands.IssuePointer(view.WorldToScreenPoint(step.position), false, false), "projected right-click on the cottage path");
                yield return UxExperienceRoute.Arrive(hero);
                Assert.That(Vector3.Distance(hero.transform.position, step.position), Is.LessThan(.4f));
                var north = at + new Vector3(3.4f, 0, 2.7f);
                Assert.IsTrue(NavMesh.SamplePosition(north, out var around, .65f, NavMesh.AllAreas));
                var route = new NavMeshPath();
                Assert.IsTrue(NavMesh.CalculatePath(hero.transform.position, around.position, NavMesh.AllAreas, route));
                Assert.That(route.status, Is.EqualTo(NavMeshPathStatus.PathComplete), "the east lane around the house is still connected");
                Assert.IsTrue(hero.Warp(walk.position));
                hero.transform.rotation = Quaternion.Euler(0, 215, 0);
                flow.CameraRig.FocusOn(at + new Vector3(.35f, 0, -1.8f));
                flow.CameraRig.SetZoom(3.65f);
                yield return UxExperienceRoute.Wait(.9f);
                yield return Capture(folder, "Guerrero-y-puerta", new Vector2Int(1920, 1080));
            }
            yield return new ExitPlayMode();
        }

        private static IEnumerator Capture(string folder, string label, Vector2Int size)
        {
            yield return DemoCapture.Save($"{folder}/{label}-{size.x}x{size.y}.png", size.x, size.y,
                validate: (camera, _, _) => File.AppendAllText(folder + "/camera.txt",
                    $"{label} {size.x}x{size.y} {camera.transform.position:F3} {camera.transform.eulerAngles:F3} zoom={camera.orthographicSize:F3}\n"));
        }
    }
}

