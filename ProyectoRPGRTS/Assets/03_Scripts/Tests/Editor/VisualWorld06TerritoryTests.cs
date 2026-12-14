using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class VisualWorld06TerritoryTests
    {
        const string Comparison="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Comparison_06.unity";
        const string Folder="Logs/VisualWorld06";
        [UnityTest,Timeout(360000)]public IEnumerator ThreeTiersPlacementCoverSaveAndRuinsBeforeAfter()
        {
            Directory.CreateDirectory(Folder);
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route("before");yield return new ExitPlayMode();
            EditorSceneManager.OpenScene(Comparison);yield return new EnterPlayMode();yield return Route("after");yield return new ExitPlayMode();
        }
        static IEnumerator Route(string variant)
        {
            yield return null;yield return null;
            var flow=Object.FindAnyObjectByType<DemoFlow>();var game=flow.Session;var d=flow.Director;
            flow.SlotPath=Folder+"/territory-"+variant+".json";d.SavePathOverride=flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Estudio del reino","warrior","human"));flow.CompleteIntro();
            // Explicit post-Chapter-I fixture; quests and encounters receive separate regression coverage.
            foreach(var m in Chapter01Log.For(game.State))
            {foreach(var o in m.Objectives)Add(o.Key);Add(m.Completion);game.AwardForFact(m.Completion);}
            Add("demo-camp-secured");game.State.Demo.Chapter=DemoChapter.Settlement;
            game.State.Gold=900;game.State.Wood=700;game.State.Food=200;
            var load=Time.realtimeSinceStartup;
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"territory loaded");
            File.AppendAllText(Folder+"/territory-load.txt",variant+" additive seconds="+(Time.realtimeSinceStartup-load).ToString("F3")+"\n");
            var panel=flow.GetComponent<DemoSettlementPanel>();
            var ids=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            var points=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            for(var i=0;i<ids.Length;i++)
            {Assert.IsTrue(panel.SelectBlueprint(ids[i]));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+points[i]),ids[i]+game.LastMessage);}
            d.Execute("explore");Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            yield return UxExperienceRoute.Wait(.8f);yield return Picture("kingdom-1",PlayerSettlementTravel.Origin+new Vector3(0,0,3),10.5f);
            if(variant=="after")ValidateCover();
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,game.State.Buildings[2],true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.Demo.Produced>=2,40,"physical worker delivers farm produce");
            Assert.IsTrue(KingdomOperations.Promote(game.State,game.Settlement));
            foreach(var b in game.State.Buildings)Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,b));
            yield return UxExperienceRoute.Wait(.8f);yield return Picture("kingdom-2",PlayerSettlementTravel.Origin+new Vector3(0,0,3),10.5f);
            Assert.IsTrue(Object.FindObjectsByType<BuildingLevelMarker>().All(m=>m.ImprovedVisual!=null));
            Add(KingdomEvolutionOps.DefenseReported);Assert.IsTrue(KingdomEvolutionOps.Fortify(game.State,game.Settlement));
            yield return UxExperienceRoute.Wait(.8f);yield return Picture("kingdom-3",PlayerSettlementTravel.Origin+new Vector3(0,0,3),10.5f);
            Assert.IsTrue(Object.FindObjectsByType<BuildingLevelMarker>().Any(m=>m.VisualTier==3));
            if(variant=="after")
            {
                Assert.That(Object.FindObjectsByType<VisualWorld06Building>().Length,Is.EqualTo(6));
                foreach(var marker in Object.FindObjectsByType<VisualWorld06Building>())
                    Assert.IsNotNull(marker.transform.Find("VWE06 · detalles de nivel 2"));
            }
            var count=game.State.Buildings.Count;
            Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());
            yield return UxExperienceRoute.Wait(.8f);
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(3));Assert.That(game.State.Buildings.Count,Is.EqualTo(count));
            Assert.That(game.State.Buildings.All(b=>b.Level==2),Is.True);
            if(variant=="after")ValidateCover();
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));
            yield return WorldExpansion03Fixture.Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"back to village");
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));
            yield return UxExperienceRoute.Wait(.4f);
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(72,0,-3)));yield return UxExperienceRoute.Arrive(d.Hero);
            Assert.That(Mathf.Abs(d.Hero.transform.position.y),Is.LessThan(.2f),"ground contact retained");
            yield return Picture("ruins",new Vector3(80,0,0),8.5f);
            if(variant=="after")
            {
                var art=GameObject.Find("VWE06 · sotobosque del Umbral");Assert.IsNotNull(art);
                Assert.IsEmpty(art.GetComponentsInChildren<Collider>());
            }
            Assert.IsTrue(dungeon.Travel(false));LogAssert.NoUnexpectedReceived();
            void Add(string fact){if(!game.State.Facts.Contains(fact))game.State.Facts.Add(fact);}
            IEnumerator Picture(string name,Vector3 at,float zoom)
            {
                flow.CameraRig.FollowTarget=null;flow.CameraRig.SetRegion(at.x< -100?PlayerSettlementTravel.Origin:at.x>60?new Vector3(80,0,0):Vector3.zero);
                flow.CameraRig.SetZoom(zoom);flow.CameraRig.FocusOn(at);yield return UxExperienceRoute.Wait(.35f);
                yield return DemoCapture.Save(Folder+"/"+name+"-"+variant+"-1080.png",1920,1080);
            }
            void ValidateCover()
            {
                var cover=GameObject.Find("VWE06 · hierba de lindes");Assert.IsNotNull(cover);
                Assert.IsEmpty(cover.GetComponentsInChildren<Collider>());
                foreach(Transform child in cover.transform)
                {
                    if(!child.gameObject.activeSelf)continue;var local=child.position-PlayerSettlementTravel.Origin;
                    Assert.IsFalse(game.State.Buildings.Any(b=>Mathf.Abs(b.Position.x-local.x)<2.15f&&Mathf.Abs(b.Position.z-local.z)<2.15f),"cover overlaps occupied plot");
                }
            }
        }
    }
}
