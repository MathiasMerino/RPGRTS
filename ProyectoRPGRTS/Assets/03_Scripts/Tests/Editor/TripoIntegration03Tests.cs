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
    public sealed class TripoIntegration03Tests
    {
        [UnityTest, Timeout(160000)]
        public IEnumerator PlayablePilot()
        {
            var scene = EditorSceneManager.OpenScene(TripoIntegration03.ScenePath);
            Assert.IsTrue(scene.isLoaded);
            foreach (var path in new[] { TripoIntegration03.FullReference, TripoIntegration03.SegmentedReference })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var renderers = prefab.GetComponentsInChildren<MeshRenderer>();
                Assert.That(renderers.Length, Is.EqualTo(path == TripoIntegration03.FullReference ? 1 : 56));
                foreach (var renderer in renderers)
                {
                    var material = renderer.sharedMaterial;
                    Assert.That(material.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
                    foreach (var property in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap" })
                    {
                        var texture = material.GetTexture(property);
                        Assert.IsNotNull(texture, material.name + " " + property);
                        var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture));
                        Assert.That(importer.sRGBTexture, Is.EqualTo(property == "_BaseMap"));
                        if (property == "_BumpMap") Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.NormalMap));
                    }
                    if (path == TripoIntegration03.FullReference)
                        Assert.That(material.GetTexture("_BaseMap").width, Is.EqualTo(4096));
                }
            }
            Assert.That(AssetDatabase.FindAssets("t:Prefab", new[] { TripoIntegration03.Modules }).Length, Is.EqualTo(16));
            yield return new EnterPlayMode();
            yield return ValidatePlay();
        }

        private static IEnumerator ValidatePlay()
        {
            yield return null;
            yield return null;
            var world = GameObject.Find(VillaTripoAuthor.WorldName);
            var core = world.transform.Find("Terreno y caminos").GetComponentInChildren<Terrain>();
            var tile = GameObject.Find(TripoIntegration03.ExtensionName).GetComponent<Terrain>();
            Assert.That(tile.transform.position.x, Is.EqualTo(core.transform.position.x + core.terrainData.size.x).Within(.001));
            for (var index = 0; index <= 8; index++)
            {
                var seam = tile.transform.position + Vector3.forward * (core.terrainData.size.z * index / 8f);
                Assert.That(tile.SampleHeight(seam), Is.EqualTo(core.SampleHeight(seam)).Within(.005));
            }
            Assert.That(core.rightNeighbor, Is.SameAs(tile));
            Assert.That(tile.leftNeighbor, Is.SameAs(core));
            Assert.IsTrue(core.GetComponent<TerrainCollider>().enabled);
            Assert.IsFalse(tile.GetComponent<TerrainCollider>().enabled);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            Assert.That(Path.GetFileName(flow.SlotPath), Is.EqualTo(TripoIntegration03.Slot));
            var folder = TripoIntegration03.Evidence + $"/Play-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(folder);
            flow.SlotPath = folder + "/qa-slot.json";
            flow.Director.SavePathOverride = flow.SlotPath;
            flow.Front.Controls["new"].onClick.Invoke();
            flow.Front.Controls["class-warrior"].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();
            flow.Front.Controls["skip"].onClick.Invoke();

            var hero = flow.Director.Hero;
            var camera = flow.CameraRig.GetComponent<Camera>();
            var controls = Object.FindAnyObjectByType<PlayerCommands>();
            Assert.IsTrue(hero.Agent.isOnNavMesh && camera.orthographic);
            Assert.That(camera.transform.eulerAngles.x, Is.EqualTo(40).Within(.25));
            yield return UxExperienceRoute.Wait(.65f);
            var landmarks = world.transform.Find("Anclajes RPG y RTS");
            var plaza = landmarks.Find("Plaza").position;
            var destination = Vector3.Lerp(hero.transform.position, plaza, .64f);
            Assert.IsTrue(controls.IssuePointer(camera.WorldToScreenPoint(destination), false, false));
            yield return UxExperienceRoute.Arrive(hero);
            Assert.That(Vector3.Distance(hero.transform.position, destination), Is.LessThan(.65f));

            foreach (var name in new[] { "Plaza", "Mercado", "Capilla", "Cultivos", "Acceso este" })
            {
                var point = landmarks.Find(name).position;
                Assert.IsTrue(NavMesh.SamplePosition(point, out var hit, 1.25f, NavMesh.AllAreas), name);
                var path = new NavMeshPath();
                Assert.IsTrue(hero.Agent.CalculatePath(hit.position, path), name);
                Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete), name);
            }
            var house = world.transform.Find("Casas Tripo · lotes de muestra/Casa junto a los cultivos");
            var box = house.Find("14 Casa de la ribera").GetComponent<BoxCollider>();
            var centre = box.transform.TransformPoint(box.center);
            Assert.IsTrue(box.Raycast(new Ray(centre - box.transform.forward * 10, box.transform.forward), out _, 12));
            Assert.IsFalse(NavMesh.SamplePosition(new Vector3(centre.x, house.position.y, centre.z), out _, .22f, NavMesh.AllAreas));
            yield return WorldExplorationRoute.MoveTo(flow, landmarks.Find("Cultivos").position);
            var at = hero.transform.position;
            Assert.That(at.y - (core.SampleHeight(at) + core.transform.position.y), Is.InRange(-.15f, .65f));

            flow.ExistingHud.FindControl("page-inventory").onClick.Invoke();
            Assert.IsTrue(flow.ExistingHud.CompactView.WindowOpen);
            flow.ExistingHud.FindControl("close").onClick.Invoke();
            flow.CameraRig.FollowTarget = null;
            flow.CameraRig.FocusOn(new Vector3(20.1f, 0, -12.0f));
            flow.CameraRig.SetZoom(7.6f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return DemoCapture.Save(folder + "/Cultivos-1920x1080.png", 1920, 1080);

            Assert.IsTrue(hero.Warp(new Vector3(-14.4f, 0, -10.4f)));
            flow.CameraRig.FocusOn(new Vector3(-13.8f, 0, -6.5f));
            flow.CameraRig.SetZoom(6.7f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return DemoCapture.Save(folder + "/Casa-y-camino-1920x1080.png", 1920, 1080);
            var samples = new float[48];
            for (var i = 0; i < samples.Length; i++)
            {
                yield return null;
                samples[i] = Time.unscaledDeltaTime * 1000;
            }
            Array.Sort(samples);
            File.WriteAllText(folder + "/editor-render.txt",
                FormattableString.Invariant($"Unity Editor batch con gráficos, 48 fotogramas fijos; p50={samples[24]:F2} ms; p95={samples[45]:F2} ms; drawCalls={UnityStats.drawCalls}; triangles={UnityStats.triangles}."));
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }
    }
}