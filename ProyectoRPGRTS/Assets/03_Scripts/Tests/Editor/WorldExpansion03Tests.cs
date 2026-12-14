using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class WorldExpansion03GroundTests
    {
        [UnityTest,Timeout(240000)]
        public IEnumerator RuinsAlignmentThreeClassesWalkingAndOriginalTerrainPreserved()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();
        }
        private static IEnumerator Inspect()
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            var rules=WorldExpansionRules.Shared;Assert.IsNotNull(rules);
            var fix=Object.FindAnyObjectByType<RuinsGroundAlignment>();Assert.IsNotNull(fix);Assert.IsTrue(fix.Applied);Assert.IsTrue(fix.ContinuousFloor);
            var tile=Terrain.activeTerrains.Single(t=>t.name=="Tripo 03 · reserva oriental");
            var source=rules.EasternTerrain;var patched=rules.RuinsOpeningTerrain;
            var assetPath=AssetDatabase.GetAssetPath(source);
            var before=Hash(assetPath);var meta=Hash(assetPath+".meta");
            var report=new StringBuilder();report.AppendLine("Source asset "+assetPath);
            foreach(var p in new[]{new Vector3(71,0,-4),new Vector3(75,0,-2),new Vector3(78,0,1.5f),new Vector3(85,0,3)})
            {
                var x=Mathf.Clamp(Mathf.FloorToInt((p.x-tile.transform.position.x)/patched.size.x*patched.holesResolution),0,patched.holesResolution-1);
                var z=Mathf.Clamp(Mathf.FloorToInt((p.z-tile.transform.position.z)/patched.size.z*patched.holesResolution),0,patched.holesResolution-1);
                Assert.IsTrue(source.GetHoles(x,z,1,1)[0,0],"source remains intact");
                Assert.IsFalse(patched.GetHoles(x,z,1,1)[0,0],"overlap opened at "+p);
                Assert.IsTrue(NavMesh.SamplePosition(p,out var nav,.5f,NavMesh.AllAreas));
                Assert.That(nav.position.y,Is.EqualTo(.05f).Within(.08f));
                report.AppendLine("Opening "+p+" navigation "+nav.position);
            }
            Assert.IsFalse(tile.GetComponent<TerrainCollider>().enabled);
            for(var z=0;z<source.heightmapResolution;z+=32)for(var x=0;x<source.heightmapResolution;x+=32)
                Assert.That(patched.GetHeight(x,z),Is.EqualTo(source.GetHeight(x,z)),"height is unchanged");
            Directory.CreateDirectory("Logs/WorldExpansion03");
            foreach(var classId in new[]{"warrior","mage","monk"})
            {
                flow.SlotPath="Logs/WorldExpansion03/ground-"+classId+".json";d.SavePathOverride=flow.SlotPath;
                Assert.IsTrue(flow.StartNew("Prueba de suelo",classId,"human"));flow.CompleteIntro();
                foreach(var m in Chapter01Log.For(game.State))
                {foreach(var o in m.Objectives)if(!game.State.Facts.Contains(o.Key))game.State.Facts.Add(o.Key);
                 if(!game.State.Facts.Contains(m.Completion))game.State.Facts.Add(m.Completion);game.AwardForFact(m.Completion);}
                if(!game.State.Facts.Contains("demo-camp-secured"))game.State.Facts.Add("demo-camp-secured");
                game.State.Demo.Chapter=DemoChapter.Settlement;
                var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));
                Assert.IsTrue(d.Hero.Warp(new Vector3(75,0,-2)));yield return UxExperienceRoute.Wait(.5f);
                var animator=d.Hero.GetComponentsInChildren<Animator>().First(a=>a.isHuman&&a.avatar!=null&&a.avatar.isValid);
                var foot=Mathf.Min(animator.GetBoneTransform(HumanBodyBones.LeftFoot).position.y,animator.GetBoneTransform(HumanBodyBones.RightFoot).position.y);
                Assert.That(foot,Is.InRange(d.Hero.transform.position.y-.08f,d.Hero.transform.position.y+.45f));
                report.AppendLine(classId+" root="+d.Hero.transform.position+" lowest foot="+foot);
                flow.CameraRig.FocusOn(d.Hero.transform.position);
                yield return DemoCapture.Save("Logs/WorldExpansion03/ground-final-"+classId+".png",classId=="mage"?1366:1920,classId=="mage"?768:1080);
                var start=d.Hero.transform.position;Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(78,0,-2)));
                yield return UxExperienceRoute.Wait(.3f);
                Assert.That(Vector3.Distance(start,d.Hero.transform.position),Is.GreaterThan(.1f));
                yield return UxExperienceRoute.Arrive(d.Hero);
                Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());
                Assert.IsTrue(fix.Applied);
            }
            Assert.That(Hash(assetPath),Is.EqualTo(before));Assert.That(Hash(assetPath+".meta"),Is.EqualTo(meta));
            File.WriteAllText("Logs/WorldExpansion03/ground-final-metrics.txt",report.ToString());
            LogAssert.NoUnexpectedReceived();
        }
        private static string Hash(string path){using var sha=SHA256.Create();return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path)));}
    }
}
