using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    internal static class WorldExpansion03ChapterDriver
    {
        internal static IEnumerator Talk(DemoFlow flow,string id,bool confirm=true,bool alternate=false)
        {
            var world=flow.GetComponent<WorldExploration>();if(world.DialogueOpen)world.Close();
            InteractionPoint point=null;
            yield return WorldExpansion03Fixture.Until(()=>{point=Object.FindObjectsByType<InteractionPoint>().FirstOrDefault(p=>p.FactId==id);return point!=null;},4,"region point activated "+id);
            Assert.IsNotNull(point,"active point "+id);
            var commands=Object.FindAnyObjectByType<PlayerCommands>();var party=Object.FindAnyObjectByType<PartyWorld>();var reached=false;
            for(var i=0;i<12;i++)
            {
                var request=point.transform.position+Quaternion.Euler(0,i*30,0)*Vector3.back*1.35f;
                if(!NavMesh.SamplePosition(request,out var at,.35f,NavMesh.AllAreas))continue;
                if(!flow.Director.Hero.Warp(at.position))continue;
                Physics.SyncTransforms();yield return null;
                if(commands.HasInteractionSight(point)&&Vector3.Distance(flow.Director.Hero.transform.position,point.transform.position)<point.Reach){if(party!=null&&!party.Regroup(flow.Director.Hero.transform.position))continue;reached=true;break;}
            }
            Assert.IsTrue(reached,"physical sight and reach for "+id);
            Assert.IsTrue(point.TryInteract(flow.Director.Hero,flow.Session),"real interaction "+id+" "+flow.Session.LastMessage);
            Assert.IsTrue(world.DialogueOpen,"dialogue "+id);
            if(confirm)
            {
                if(alternate){Assert.IsTrue(world.AlternativeButton.gameObject.activeSelf);world.AlternativeButton.onClick.Invoke();}
                else{Assert.IsTrue(world.ConfirmButton.gameObject.activeSelf,"action "+id);world.ConfirmButton.onClick.Invoke();}
                yield return null;
            }
        }
        internal static IEnumerator FirstMission(DemoFlow flow,bool captures)
        {
            yield return WorldExpansion03Fixture.Until(()=>flow.GetComponent<WorldExpansionChapter>().Points.Count==6,8,"six actual POIs");
            yield return Talk(flow,WorldExpansionChapter.ScoutId);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.Intro));
            var map=flow.GetComponent<RegionalMapView>();map.Open();Assert.IsTrue(map.IsOpen);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.Map));
            Assert.IsFalse(map.Travel("settlement"),"map cannot teleport from the scout to a distant gate");
            if(captures)yield return DemoCapture.Save("Logs/WorldExpansion03/regional-map.png",1366,768);
            map.Close();
            yield return Talk(flow,WorldExpansionChapter.ScoutId);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.Supplies));
            yield return Talk(flow,WorldExpansionChapter.CampId);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.Camp));
            if(captures)yield return DemoCapture.Save("Logs/WorldExpansion03/abandoned-camp.png",1920,1080);
            yield return Talk(flow,WorldExpansionChapter.ScoutId);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.ScoutReward));
            Assert.IsTrue(flow.Session.State.Items.Any(i=>i.Id=="field-bow"));
            yield return Talk(flow,WorldExpansionChapter.ScoutId);
            Assert.IsTrue(flow.Session.State.Facts.Contains(WorldCampaignOperations.Convoy));
        }
    }
}
