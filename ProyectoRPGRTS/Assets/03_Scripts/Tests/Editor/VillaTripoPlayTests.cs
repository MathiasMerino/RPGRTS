using System;
using System.Collections;
using System.IO;
using System.Linq;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Profiling;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    public sealed class VillaTripoPlayTests
    {
        [Test]
        public void TripoPartsUseTheirOwnImportedColorAndNormals()
        {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(VillaTripoAuthor.Reference);
            Assert.That(model,Is.Not.Null);
            var parts=model.GetComponentsInChildren<MeshRenderer>();
            Assert.That(parts.Length,Is.EqualTo(153));
            foreach(var part in parts)
            {
                var id=part.name.Split('_').Last();
                var material=part.sharedMaterial;
                Assert.That(material.shader.name,Is.EqualTo("Universal Render Pipeline/Lit"));
                var albedo=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(material.GetTexture("_BaseMap")));
                var normal=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(material.GetTexture("_BumpMap")));
                Assert.That(albedo.assetPath,Does.EndWith($"_{id}_basecolor.jpg"));
                Assert.That(normal.assetPath,Does.EndWith($"_{id}_normal.jpg"));
                Assert.IsTrue(albedo.sRGBTexture && !normal.sRGBTexture && normal.textureType==TextureImporterType.NormalMap);
            }
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator PlayableVillageUsesRealMovementPanelsAndExistingCombatModes()
        {
            EditorSceneManager.OpenScene(VillaTripoAuthor.Scene);
            yield return new EnterPlayMode();
            yield return ValidateVillage();
        }

        private static IEnumerator ValidateVillage()
        {
            yield return null;
            yield return null;
            var world=GameObject.Find(VillaTripoAuthor.WorldName);
            Assert.That(world,Is.Not.Null);
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            Assert.That(flow.Front.Screen,Is.EqualTo(DemoScreen.Main));
            Assert.That(Path.GetFileName(flow.SlotPath),Is.EqualTo("villa-tripo-test-v1.json"));
            var report=$"Logs/VillaTripo/Play-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(report);
            flow.SlotPath=report+"/qa-slot.json";
            flow.Director.SavePathOverride=flow.SlotPath;
            flow.Front.Controls["new"].onClick.Invoke();
            flow.Front.Controls["class-warrior"].onClick.Invoke();
            flow.Front.Controls["begin"].onClick.Invoke();
            flow.Front.Controls["skip"].onClick.Invoke();
            var hero=flow.Director.Hero;
            var commands=Object.FindAnyObjectByType<PlayerCommands>();
            var camera=flow.CameraRig.GetComponent<Camera>();
            Assert.That(hero.GetComponent<CharacterVisualPresenter>().Model.name,Does.StartWith("WarriorHuman_Visual"));
            Assert.IsTrue(hero.Agent.isOnNavMesh && camera.orthographic);
            Assert.That(camera.transform.eulerAngles.x,Is.EqualTo(40).Within(.25f));
            var terrain=world.GetComponentInChildren<Terrain>();
            Assert.That(terrain.terrainData.terrainLayers.Length,Is.EqualTo(4));
            Assert.IsTrue(terrain.TryGetComponent<TerrainCollider>(out _));
            var landmarks=world.transform.Find("Anclajes RPG y RTS");
            foreach(var name in new[]{"Plaza","Mercado","Capilla","Patrulla","Residencias","Cultivos","Acceso oeste","Acceso este","Reserva de construcción"})
            {
                var at=landmarks.Find(name).position;
                Assert.IsTrue(NavMesh.SamplePosition(at,out var hit,1.25f,NavMesh.AllAreas),name);
                var route=new NavMeshPath();
                Assert.IsTrue(hero.Agent.CalculatePath(hit.position,route),name);
                Assert.That(route.status,Is.EqualTo(NavMeshPathStatus.PathComplete),name);
            }
            foreach(Transform lot in world.transform.Find("Casas Tripo · lotes de muestra"))
            {
                Assert.IsTrue(lot.TryGetComponent<BoxCollider>(out var box));
                Assert.IsFalse(NavMesh.SamplePosition(lot.TransformPoint(box.center)-Vector3.up*box.center.y,out _,.2f,NavMesh.AllAreas),lot.name);
                Assert.That(lot.GetComponentsInChildren<MeshRenderer>().Length,Is.GreaterThan(0));
            }
            Assert.IsFalse(NavMesh.SamplePosition(new Vector3(-69,0,0),out _,.3f,NavMesh.AllAreas));
            yield return UxExperienceRoute.Wait(.55f);
            var target=landmarks.Find("Plaza").position;
            var pathPoint=Vector3.Lerp(hero.transform.position,target,.64f);
            Assert.IsTrue(commands.IssuePointer(camera.WorldToScreenPoint(pathPoint),false,false),"right-click order projected into the Game View");
            yield return UxExperienceRoute.Arrive(hero);
            Assert.That(Vector3.Distance(hero.transform.position,pathPoint),Is.LessThan(.60f));
            yield return WorldExplorationRoute.MoveTo(flow,target);
            yield return UxExperienceRoute.Wait(.5f);
            Assert.That(Vector3.Distance(flow.CameraRig.Focus,hero.transform.position),Is.LessThan(.65f));
            var hud=flow.ExistingHud;
            foreach(var item in new[]{("page-character",ExplorationPage.Character),("page-inventory",ExplorationPage.Inventory),
                ("page-overview",ExplorationPage.Overview),("page-session",ExplorationPage.Session)})
            {
                var button=hud.FindControl(item.Item1);
                Assert.That(button,Is.Not.Null);
                button.onClick.Invoke();yield return null;
                Assert.That(hud.ActivePage,Is.EqualTo(item.Item2));Assert.IsTrue(hud.CompactView.WindowOpen);
                hud.FindControl("close").onClick.Invoke();yield return null;
                Assert.IsFalse(hud.CompactView.WindowOpen);
            }
            hud.FindControl("help").onClick.Invoke();
            yield return null;
            Assert.IsTrue(hud.CompactView.HelpOpen);
            hud.FindControl("help").onClick.Invoke();
            yield return null;
            Assert.IsFalse(hud.CompactView.HelpOpen);
            flow.CameraRig.FollowTarget=null;
            flow.CameraRig.FocusOn(new Vector3(-9.4f,0,-4.1f));
            flow.CameraRig.SetZoom(9.2f);
            yield return UxExperienceRoute.Wait(.9f);
            yield return Capture(report,"Villa",1920,1080);
            yield return Capture(report,"Villa",1366,768);
            yield return Capture(report,"Villa",1280,960);
            Assert.IsTrue(hero.Warp(new Vector3(-14.4f,0,-10.4f)));
            hero.transform.rotation=Quaternion.Euler(0,215,0);
            flow.CameraRig.FocusOn(new Vector3(-13.8f,0,-6.5f));
            flow.CameraRig.SetZoom(6.7f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return Capture(report,"Casa y sendero",1920,1080);
            flow.CameraRig.FocusOn(new Vector3(3.2f,0,13.7f));
            flow.CameraRig.SetZoom(7.6f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return Capture(report,"Camino de la capilla",1920,1080);
            Assert.IsTrue(hero.Warp(target));
            flow.CameraRig.FocusOn(new Vector3(-9.4f,0,-4.1f));
            flow.CameraRig.SetZoom(9.2f);
            yield return UxExperienceRoute.Wait(.85f);
            var frames=new float[90];
            for(var i=0;i<frames.Length;i++){yield return null;frames[i]=Time.unscaledDeltaTime*1000;}
            Array.Sort(frames);
            File.WriteAllText(report+"/performance.txt",$"Editor batch con gráficos, 90 fotogramas; p50={frames[45]:F2} ms, p95={frames[85]:F2} ms; {UnityStats.drawCalls} llamadas, {UnityStats.triangles} triángulos; memoria asignada total {Profiler.GetTotalAllocatedMemoryLong()/1048576f:F0} MiB.");
            Assert.IsTrue(flow.Director.Encounter.BeginAt(hero.transform.position+Vector3.left*2,42));
            yield return UxExperienceRoute.Wait(.25f);
            Assert.That(flow.Session.Mode,Is.EqualTo(PrototypeMode.TurnCombat));
            Assert.That(flow.Director.Encounter.Battle,Is.Not.Null);
            flow.Director.Encounter.Clear();flow.Session.SetMode(PrototypeMode.Exploration);
            Assert.IsTrue(flow.Director.Rts.BeginPreparation(hero));
            flow.CameraRig.SetRegion(Vector3.zero);flow.CameraRig.FocusOn(new Vector3(-41,0,-4));flow.CameraRig.SetZoom(15);
            yield return UxExperienceRoute.Wait(.85f);
            Assert.IsTrue(flow.Director.Rts.Preparing);
            yield return Capture(report,"Patrulla RTS",1920,1080);
            flow.Director.Rts.Clear();flow.Session.SetMode(PrototypeMode.Exploration);
            Assert.IsTrue(hero.Warp(target));
            Assert.IsTrue(flow.Director.Save(flow.SlotPath) && flow.Continue());
            Assert.That(Vector3.Distance(hero.transform.position,target),Is.LessThan(.5f));
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }

        private static IEnumerator Capture(string report,string name,int w,int h)
        {
            yield return DemoCapture.Save($"{report}/{name}-{w}x{h}.png",w,h,validate:(_,width,height)=>
            {
                var portrait=GameObject.Find("Marco del retrato");
                Assert.IsNotNull(portrait);
                var image=portrait.GetComponentInChildren<UnityEngine.UI.RawImage>();
                Assert.IsNotNull(image?.texture);
                Assert.IsTrue(image.isActiveAndEnabled);
                var overflow=Object.FindObjectsByType<TextMeshProUGUI>().Where(t=>t.isActiveAndEnabled && t.canvas!=null && t.canvas.rootCanvas.enabled && !string.IsNullOrWhiteSpace(t.text) && t.isTextOverflowing);
                Assert.That(overflow.Select(t=>t.name+"="+t.text),Is.Empty,$"{name} {width}x{height}");
            });
        }
    }
}
