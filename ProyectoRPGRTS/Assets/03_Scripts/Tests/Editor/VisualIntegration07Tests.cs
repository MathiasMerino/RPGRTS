using System;
using System.Collections;
using System.IO;
using System.Linq;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class VisualIntegration07BaselineTests
    {
        [UnityTest,Timeout(360000)]public IEnumerator BaselineRoadKingdomAndActiveAssetEvidence()
        {VisualIntegration07Evidence.TreeData();EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return VisualIntegration07Route.Run("before",false);yield return new ExitPlayMode();}
    }
    public sealed class VisualIntegration07ComparisonTests
    {
        [UnityTest,Timeout(360000)]public IEnumerator ImprovedRoadKingdomAndNativeAssetEvidence()
        {EditorSceneManager.OpenScene(VisualIntegration07Author.Comparison);yield return new EnterPlayMode();yield return VisualIntegration07Route.Run("comparison",true);yield return new ExitPlayMode();}
    }
    public sealed class VisualIntegration07ProductionTests
    {
        [UnityTest,Timeout(360000)]public IEnumerator MainRoadKingdomAndNativeAssetEvidence()
        {EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return VisualIntegration07Route.Run("after",true);yield return new ExitPlayMode();}
    }
    internal static class VisualIntegration07Route
    {
        internal static IEnumerator Run(string label,bool fixedVisuals)
        {
            var folder="Logs/VisualIntegration07";Directory.CreateDirectory(folder);yield return null;yield return null;
            var f=Object.FindAnyObjectByType<DemoFlow>();var game=f.Session;var d=f.Director;
            f.SlotPath=folder+"/"+label+"-qa.json";d.SavePathOverride=f.SlotPath;
            Assert.IsTrue(f.StartNew("Integración 07","warrior","human"));f.CompleteIntro();
            Assert.IsTrue(d.Hero.Warp(new Vector3(1.5f,0,-1.8f)));
            yield return Picture("village",new Vector3(5,0,4.5f),9.5f);
            VisualIntegration07Evidence.Ground(label);VisualIntegration07Evidence.WriteUsage(f,label+"-village");
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(-2,0,-3)));yield return UxExperienceRoute.Arrive(d.Hero);
            Assert.That(Vector3.Distance(d.Hero.transform.position,new Vector3(-2,0,-3)),Is.LessThan(.8f));
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(11,0,-.5f)));yield return UxExperienceRoute.Arrive(d.Hero);
            Assert.That(Vector3.Distance(d.Hero.transform.position,new Vector3(11,0,-.5f)),Is.LessThan(.8f),"passage by the new props remains navigable");
            Assert.IsTrue(d.Hero.Warp(new Vector3(1.5f,0,-1.8f)));
            yield return Picture("road",new Vector3(-6,0,-5),5.5f);
            foreach(var m in Chapter01Log.For(game.State))
            {foreach(var o in m.Objectives)Add(o.Key);Add(m.Completion);game.AwardForFact(m.Completion);}
            Add("demo-camp-secured");game.State.Demo.Chapter=DemoChapter.Settlement;
            game.State.Gold=1000;game.State.Wood=800;game.State.Food=200;
            Assert.IsTrue(game.SettlementTravel.BeginTravel(true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"land");
            var panel=f.GetComponent<DemoSettlementPanel>();var ids=new[]{"townhall","house","farm","workshop","barracks","warehouse"};
            var points=new[]{Vector3.zero,new Vector3(5,0,0),new Vector3(0,0,6),new Vector3(5,0,6),new Vector3(-5,0,0),new Vector3(-5,0,6)};
            for(var i=0;i<ids.Length;i++){Assert.IsTrue(panel.SelectBlueprint(ids[i]));Assert.IsTrue(d.Construction.Place(PlayerSettlementTravel.Origin+points[i]),ids[i]+game.LastMessage);}
            d.Execute("explore");Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            yield return UxExperienceRoute.Wait(.8f);var markers=Object.FindObjectsByType<BuildingLevelMarker>();
            var center=markers.Single(m=>m.name.Contains("townhall"));var house=markers.Single(m=>Vector3.Distance(m.transform.position,PlayerSettlementTravel.Origin+new Vector3(5,0,0))<.2f);var barracks=markers.Single(m=>m.name.Contains("barracks"));
            var physics=string.Join(";",markers.SelectMany(m=>m.GetComponents<Collider>()).Select(c=>c.bounds.ToString()).OrderBy(x=>x));
            yield return Picture("center-1",PlayerSettlementTravel.Origin+new Vector3(0,0,0),5.2f);
            Assert.IsTrue(SettlementOperations.SetProduction(game.State,game.Settlement,game.State.Buildings[2],true));
            yield return WorldExpansion03Fixture.Until(()=>game.State.Demo.Produced>=2,40,"farm delivery");
            Assert.IsTrue(KingdomOperations.Promote(game.State,game.Settlement));yield return UxExperienceRoute.Wait(.8f);
            Assert.That(game.State.Buildings.All(b=>b.Level==1),Is.True,"realm promotion does not buy individual upgrades");
            if(fixedVisuals){Assert.That(center.VisualTier,Is.EqualTo(2));Assert.IsNotNull(center.ImprovedVisual);Assert.IsTrue(center.ImprovedVisual.activeInHierarchy);}
            if(fixedVisuals)
            {
                Assert.That(house.VisualTier,Is.EqualTo(1));Assert.That(barracks.VisualTier,Is.EqualTo(1));
                Assert.IsTrue(d.Save(f.SlotPath));Assert.IsTrue(f.Continue());yield return UxExperienceRoute.Wait(.8f);
                markers=Object.FindObjectsByType<BuildingLevelMarker>();center=markers.Single(m=>m.name.Contains("townhall"));
                house=markers.Single(m=>Vector3.Distance(m.transform.position,PlayerSettlementTravel.Origin+new Vector3(5,0,0))<.2f);barracks=markers.Single(m=>m.name.Contains("barracks"));
                Assert.That(center.VisualTier,Is.EqualTo(2));Assert.That(game.State.Buildings[0].Level,Is.EqualTo(1));
                Assert.IsTrue(center.ImprovedVisual.activeInHierarchy);Assert.IsTrue(d.Hero.Warp(PlayerSettlementTravel.Origin+new Vector3(-4,0,-5)));
            }
            yield return Picture("center-2",PlayerSettlementTravel.Origin,5.2f);
            VisualIntegration07Evidence.WriteUsage(f,label+"-realm2");
            yield return Picture("house-1",PlayerSettlementTravel.Origin+new Vector3(5,0,0),4.7f);
            var gold=game.State.Gold;Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,game.State.Buildings[1]));
            Assert.That(game.State.Gold,Is.EqualTo(gold-game.Settlement.UpgradeGold));yield return UxExperienceRoute.Wait(.8f);
            Assert.That(house.VisualTier,Is.EqualTo(2));Assert.That(barracks.VisualTier,Is.EqualTo(1));
            yield return Picture("house-2",PlayerSettlementTravel.Origin+new Vector3(5,0,0),4.7f);
            yield return Picture("barracks-1",PlayerSettlementTravel.Origin+new Vector3(-5,0,0),4.7f);
            Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,game.State.Buildings[4]));yield return UxExperienceRoute.Wait(.8f);
            Assert.That(barracks.VisualTier,Is.EqualTo(2));
            yield return Picture("barracks-2",PlayerSettlementTravel.Origin+new Vector3(-5,0,0),4.7f);
            Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,game.State.Buildings[0]));
            Assert.IsTrue(KingdomOperations.Upgrade(game.State,game.Settlement,game.State.Buildings[2]));
            Add(KingdomEvolutionOps.DefenseReported);
            Assert.IsTrue(KingdomEvolutionOps.Fortify(game.State,game.Settlement));yield return UxExperienceRoute.Wait(.8f);
            Assert.That(center.VisualTier,Is.EqualTo(3));
            yield return Picture("center-3",PlayerSettlementTravel.Origin,5.2f);
            VisualIntegration07Evidence.WriteUsage(f,label+"-realm3");
            Assert.That(physics,Is.EqualTo(string.Join(";",markers.SelectMany(m=>m.GetComponents<Collider>()).Select(c=>c.bounds.ToString()).OrderBy(x=>x))));
            Assert.That(Object.FindObjectsByType<BuildingLevelMarker>().Length,Is.EqualTo(6));
            foreach(var b in game.State.Buildings.Where(b=>!b.ProductionPaused).ToArray())SettlementOperations.SetProduction(game.State,game.Settlement,b,false);
            Assert.IsTrue(d.Save(f.SlotPath));Assert.IsTrue(f.Continue());yield return UxExperienceRoute.Wait(.8f);
            Assert.That(game.State.Kingdom.Level,Is.EqualTo(3));Assert.That(game.State.Buildings.Count,Is.EqualTo(6));
            Assert.That(game.State.Buildings[1].Level,Is.EqualTo(2));Assert.That(game.State.Buildings[4].Level,Is.EqualTo(2));
            Assert.That(Object.FindObjectsByType<BuildingLevelMarker>().Count(m=>m.VisualTier==3),Is.EqualTo(1));
            yield return Picture("reload",PlayerSettlementTravel.Origin,5.2f);LogAssert.NoUnexpectedReceived();
            void Add(string fact){if(!game.State.Facts.Contains(fact))game.State.Facts.Add(fact);}
            IEnumerator Picture(string name,Vector3 at,float zoom)
            {
                f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(at.x< -100?PlayerSettlementTravel.Origin:Vector3.zero);
                f.CameraRig.SetZoom(zoom);f.CameraRig.FocusOn(at);yield return UxExperienceRoute.Wait(.7f);
                yield return DemoCapture.Save(folder+"/"+label+"-"+name+".png",1920,1080);
            }
        }
    }
}
