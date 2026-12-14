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
    public sealed class WorldRebuildTests
    {
        [UnityTest]
        public IEnumerator RebuiltWorldKeepsRoutesAndRendersThreeRegions()
        {
            EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            yield return new EnterPlayMode();
            yield return VerifyInPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator RebuiltWorldCompletesCampaignAndContinues()
        {
            EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            yield return new EnterPlayMode();
            yield return RunCampaignInPlayMode();
        }

        private static IEnumerator RunCampaignInPlayMode()
        {
            yield return null;
            yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            var folder=$"Logs/WorldRebuild/Campaign-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(folder);
            flow.SlotPath=folder+"/qa-slot.json";
            flow.Director.SavePathOverride=flow.SlotPath;
            yield return WorldExplorationRoute.Run(flow,flow.SlotPath,"warrior","human",Stage,false);
            Assert.IsTrue(flow.Continue());
            yield return null;
            Assert.That(flow.Session.State.ClassId,Is.EqualTo("warrior"));
            Assert.That(flow.Session.State.Buildings.Count,Is.GreaterThanOrEqualTo(3));
            File.WriteAllText(folder+"/PASS.txt","RPG, RTS, construction, missions, save and Continue.");
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();

            IEnumerator Stage(string name)
            {
                File.AppendAllText(folder+"/stages.txt",name+" "+flow.Session.Mode+"\n");
                yield return null;
            }
        }

        private static IEnumerator VerifyInPlayMode()
        {
            yield return null;
            yield return null;
            var root = GameObject.Find(WorldRebuildAuthor.RootName);
            Assert.That(root, Is.Not.Null);
            Assert.That(root.GetComponentsInChildren<Collider>(), Is.Empty);
            var visuals = root.GetComponentsInChildren<MeshRenderer>();
            Assert.That(visuals.Length, Is.GreaterThan(20));
            Assert.IsTrue(visuals.All(r=>r.sharedMaterials.All(m=>m!=null && m.shader.name.StartsWith("Universal Render Pipeline/"))));
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var folder = $"Logs/WorldRebuild/{DateTime.UtcNow:yyyyMMdd-HHmmss}";
            Directory.CreateDirectory(folder);
            flow.SlotPath = folder + "/qa-slot.json";
            flow.Director.SavePathOverride = flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Viajero", "warrior", "human"));
            flow.CompleteIntro();
            var hero = flow.Director.Hero;
            Assert.That(hero.GetComponent<CharacterVisualPresenter>().Model.name, Does.StartWith("WarriorHuman_Visual"));
            var flowWorld = flow.GetComponent<WorldExploration>();
            var route = new NavMeshPath();
            var check = flowWorld.RoutePoints.Take(8).Select(p=>p.position).Concat(new[] { new Vector3(-11.6f,0,-10.12f), new Vector3(-11.6f,0,-4.3f) });
            foreach (var point in check)
            {
                Assert.IsTrue(NavMesh.SamplePosition(point,out var sampled,.65f,NavMesh.AllAreas),point.ToString());
                Assert.IsTrue(hero.Agent.CalculatePath(sampled.position,route),point.ToString());
                Assert.That(route.status, Is.EqualTo(NavMeshPathStatus.PathComplete),point.ToString());
            }
            var camera = flow.CameraRig.GetComponent<Camera>();
            Assert.IsTrue(NavMesh.SamplePosition(new Vector3(-14.4f,0,-10.5f),out var walk,.7f,NavMesh.AllAreas));
            Assert.IsTrue(hero.Warp(walk.position));
            hero.transform.rotation = Quaternion.Euler(0,215,0);
            flow.CameraRig.FollowTarget=null;
            flow.CameraRig.FocusOn(new Vector3(-10.5f,0,-3.9f));
            flow.CameraRig.SetZoom(8.4f);
            yield return UxExperienceRoute.Wait(1.1f);
            yield return DemoCapture.Save(folder+"/Aldea-1920x1080.png",1920,1080);
            yield return DemoCapture.Save(folder+"/Aldea-1366x768.png",1366,768);
            flow.CameraRig.FocusOn(new Vector3(-15,0,-7.75f));
            flow.CameraRig.SetZoom(5.3f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return DemoCapture.Save(folder+"/Casa-1920x1080.png",1920,1080);
            var commands = Object.FindAnyObjectByType<PlayerCommands>();
            Assert.IsTrue(NavMesh.SamplePosition(new Vector3(-11.6f,0,-10.12f),out var target,.45f,NavMesh.AllAreas));
            Assert.IsTrue(commands.IssuePointer(camera.WorldToScreenPoint(target.position),false,false));
            yield return UxExperienceRoute.Arrive(hero);
            Assert.That(Vector3.Distance(hero.transform.position,target.position),Is.LessThan(.5f));
            flow.CameraRig.FocusOn(new Vector3(-20.5f,0,-14.5f));
            flow.CameraRig.SetZoom(9.5f);
            yield return UxExperienceRoute.Wait(.85f);
            yield return DemoCapture.Save(folder+"/Bosque-y-ruinas.png",1920,1080);
            Assert.IsTrue(flow.Director.Rts.BeginPreparation(hero));
            flow.CameraRig.SetRegion(Vector3.zero);
            flow.CameraRig.FocusOn(new Vector3(-42.2f,0,1.4f));
            flow.CameraRig.SetZoom(15);
            yield return UxExperienceRoute.Wait(1.1f);
            yield return DemoCapture.Save(folder+"/Campamento-RTS.png",1920,1080);
            var frames = new float[90];
            for(var i=0;i<frames.Length;i++){yield return null;frames[i]=Time.unscaledDeltaTime*1000;}
            Array.Sort(frames);
            File.WriteAllText(folder+"/stats.txt",$"Editor batch con gráficos, campamento RTS, 90 muestras. {UnityStats.drawCalls} llamadas, {UnityStats.triangles} triángulos, p50={frames[45]:F2} ms, p95={frames[85]:F2} ms.");
            LogAssert.NoUnexpectedReceived();
            yield return new ExitPlayMode();
        }
    }
}
