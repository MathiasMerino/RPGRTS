using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class KingdomManagement08SelectionTests
    {
        [UnityTest,Timeout(180000)]public IEnumerator ThreeClassesSprintAndCulturePanelRemainUsable()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();
            yield return Route();yield return new ExitPlayMode();
        }
        static IEnumerator Route()
        {
            yield return null;yield return null;var f=Object.FindAnyObjectByType<DemoFlow>();
            var hero=f.Director.Hero;var motor=Object.FindAnyObjectByType<DemoHeroMotor>();
            foreach(var id in new[]{"warrior","mage","monk"})
            {
                f.SlotPath="Logs/KingdomManagement08/selection-"+id+".json";f.Director.SavePathOverride=f.SlotPath;
                Assert.IsTrue(f.StartNew("Selección 08",id,"human"));f.CompleteIntro();yield return UxExperienceRoute.Wait(.5f);
                Assert.That(f.Session.State.ClassId,Is.EqualTo(id));Assert.IsTrue(hero.Agent.isOnNavMesh);
                var origin=new Vector3(1.5f,0,-1.8f);Assert.IsTrue(hero.Warp(origin));yield return null;
                var from=hero.Agent.nextPosition;Assert.IsTrue(motor.ApplyInput(Vector2.right,.1f,false));
                var walk=Vector3.Distance(from,hero.Agent.nextPosition);
                Assert.IsTrue(hero.Warp(origin));yield return null;from=hero.Agent.nextPosition;
                Assert.IsTrue(motor.ApplyInput(Vector2.right,.1f,false,true));
                var run=Vector3.Distance(from,hero.Agent.nextPosition);
                Assert.That(walk,Is.GreaterThan(.05f));Assert.That(run/walk,Is.InRange(1.3f,1.6f),"same NavMesh and collision motor; sprint x1.45");
                hero.Stop();
            }
            foreach(var mission in Chapter01Log.For(f.Session.State))
            {foreach(var objective in mission.Objectives)Add(objective.Key);Add(mission.Completion);}
            Add("demo-camp-secured");f.Session.State.Demo.Chapter=DemoChapter.Settlement;
            Assert.IsTrue(f.Session.SettlementTravel.BeginTravel(true));
            yield return WorldExpansion03Fixture.Until(()=>f.Session.State.InPlayerSettlement&&!f.Session.SettlementTravel.Pending,25,"culture management at camp");
            var panel=Object.FindAnyObjectByType<ExpeditionPanel>();panel.Open();panel.Controls["culture-tab"].onClick.Invoke();
            yield return UxExperienceRoute.Wait(.5f);
            Assert.IsTrue(panel.Controls["culture-frontier"].gameObject.activeInHierarchy);Assert.IsTrue(panel.Controls["open-context-recruitment"].gameObject.activeInHierarchy);
            yield return DemoCapture.Save("Logs/KingdomManagement08/08-Culturas-1366.png",1366,768);
            panel.Close();LogAssert.NoUnexpectedReceived();
            void Add(string fact){if(!f.Session.State.Facts.Contains(fact))f.Session.State.Facts.Add(fact);}
        }
    }
}
