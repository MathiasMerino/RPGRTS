using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class WorldExpansion03FinalTests
    {
        [UnityTest,Timeout(600000)]public IEnumerator LegacySaveOptionalThreatUiAndActualOffscreenRenders()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Route();yield return new ExitPlayMode();
        }
        private static IEnumerator Route()
        {
            yield return null;yield return null;var flow=Object.FindAnyObjectByType<DemoFlow>();var d=flow.Director;var game=flow.Session;
            var folder="Logs/WorldExpansion03/final";Directory.CreateDirectory(folder);flow.SlotPath=folder+"/qa.json";d.SavePathOverride=flow.SlotPath;
            yield return WorldExpansion03Fixture.Prepare(flow,"warrior");
            var historical="Logs/KingdomEvolution02/Play-20261120-024303/evolution.json";
            Assert.IsTrue(PrototypeSaveStore.Load(historical,game.Rules,out var old),"actual prior Chapter II save loads with new code");
            Assert.That(old.Kingdom.Level,Is.EqualTo(3));Assert.IsFalse(old.Facts.Contains(WorldCampaignOperations.Intro));
            Assert.That(ProgressionOperations.MaximumExperienceFor(old,game.Rules.Progression),Is.EqualTo(game.Rules.Progression.MaximumExperience));
            var legacy=Regex.Replace(JsonUtility.ToJson(game.State,true),@"""Campaign03""\s*:\s*\{[^}]*\}\s*,","");
            File.WriteAllText(folder+"/missing-new-fields.json",legacy);
            Assert.IsTrue(PrototypeSaveStore.Load(folder+"/missing-new-fields.json",game.Rules,out var migrated));
            Assert.IsNotNull(migrated.Campaign03);Assert.That(migrated.Kingdom.Level,Is.EqualTo(3));
            Assert.That(migrated.Companions.Select(c=>c.Id),Is.EquivalentTo(game.State.Companions.Select(c=>c.Id)));
            var panel=flow.GetComponent<KingdomPanel>();panel.Open();yield return UxExperienceRoute.Wait(.3f);
            yield return DemoCapture.Save(folder+"/kingdom-768.png",1366,768,validate:(_,w,h)=>ValidatePanel(flow,"Kingdom administration"));
            yield return DemoCapture.Save(folder+"/kingdom-1080.png",1920,1080,validate:(_,w,h)=>ValidatePanel(flow,"Kingdom administration"));panel.Close();
            yield return RenderProbe("settlement");
            Assert.IsTrue(game.SettlementTravel.BeginTravel(false));yield return WorldExpansion03Fixture.Until(()=>!game.State.InPlayerSettlement&&!game.SettlementTravel.Pending,25,"village final");
            yield return WorldExpansion03ChapterDriver.FirstMission(flow,false);
            var map=flow.GetComponent<RegionalMapView>();map.Open();
            yield return DemoCapture.Save(folder+"/map-1080.png",1920,1080,validate:(_,w,h)=>ValidatePanel(flow,"Regional map"));map.Close();
            flow.CameraRig.FocusOn(new Vector3(8,0,-10));yield return RenderProbe("village");
            var dungeon=Object.FindAnyObjectByType<DungeonExpedition>();Assert.IsTrue(dungeon.Travel(true));dungeon.TestSeed=42;yield return UxExperienceRoute.Wait(.6f);
            flow.CameraRig.FocusOn(new Vector3(84,0,0));yield return RenderProbe("ruins");
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ThreatId);
            Assert.IsTrue(game.State.Facts.Contains("wge03:threat-active:1"));
            yield return WorldExpansion03Fixture.Until(()=>d.Encounter.GroupActive,15,"real patrol detects group after tracking");
            var until=Time.realtimeSinceStartup+150;
            while(d.Encounter.GroupActive&&Time.realtimeSinceStartup<until)
            {
                var g=d.Encounter.Group;
                if(g.Current.Hero)
                {
                    var target=g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0&&m.Id=="enemy-1")??g.Members.FirstOrDefault(m=>m.Hostile&&m.Health>0);
                    if(target!=null)d.Encounter.SelectGroupTarget(target.Id);
                    yield return WorldExpansion03CombatDriver.HeroTurn(d);
                }
                yield return UxExperienceRoute.Wait(.15f);
            }
            Assert.IsTrue(game.State.Facts.Contains("wge03:side-threat:1"));
            yield return WorldExpansion03ChapterDriver.Talk(flow,WorldExpansionChapter.ThreatId);
            Assert.That(game.State.Campaign03.ThreatRuns,Is.EqualTo(1));Assert.IsFalse(WorldCampaignOperations.CanStartThreat(game.State),"saved cooldown stops immediate farming");
            Assert.IsTrue(d.Save(flow.SlotPath));Assert.IsTrue(flow.Continue());
            Assert.That(game.State.Campaign03.ThreatRuns,Is.EqualTo(1));
            Assert.IsFalse(WorldCampaignOperations.ClaimThreat(game.State,game.Settlement),"no duplicate reward after reload");
            File.WriteAllText(folder+"/compatibility.txt","Prior Chapter II save: PASS\nMissing Campaign03 field: PASS\nIDs and old cap preserved: PASS\nOptional threat real detection/combat/claim/load: PASS\n");
            LogAssert.NoUnexpectedReceived();
            IEnumerator RenderProbe(string region)
            {
                var camera=Camera.main;var oldTarget=camera.targetTexture;var rt=RenderTexture.GetTemporary(1366,768,24);
                var pixels=new Texture2D(1,1,TextureFormat.RGB24,false);var watch=new Stopwatch();var times=new List<double>();var renders=0;
                void Rendered(ScriptableRenderContext context,Camera rendered){if(rendered==camera)renders++;}
                camera.targetTexture=rt;RenderPipelineManager.endCameraRendering+=Rendered;
                try{
                    for(var i=0;i<8;i++)yield return null;
                    for(var i=0;i<40;i++)
                    {
                        watch.Restart();yield return null;
                        var previous=RenderTexture.active;RenderTexture.active=rt;pixels.ReadPixels(new Rect(683,384,1,1),0,0,false);pixels.Apply(false);RenderTexture.active=previous;
                        watch.Stop();times.Add(watch.Elapsed.TotalMilliseconds);
                    }
                    Assert.That(renders,Is.GreaterThanOrEqualTo(40),"actual URP camera renders, not hidden Unity iteration count");
                    var sorted=times.OrderBy(t=>t).ToArray();
                    var header="region,width,height,samples,camera_renders,median_render_sync_ms,p95_render_sync_ms,allocated_mb,gpu,context\n";
                    var path=folder+"/offscreen-render.csv";if(!File.Exists(path))File.WriteAllText(path,header);
                    File.AppendAllText(path,$"{region},1366,768,40,{renders},{sorted[20].ToString("F2",System.Globalization.CultureInfo.InvariantCulture)},{sorted[37].ToString("F2",System.Globalization.CultureInfo.InvariantCulture)},{Profiler.GetTotalAllocatedMemoryLong()/1048576},\"{SystemInfo.graphicsDeviceName}\",offscreen-editor-with-readback-not-interactive-fps\n");
                }
                finally{RenderPipelineManager.endCameraRendering-=Rendered;camera.targetTexture=oldTarget;Object.Destroy(pixels);RenderTexture.ReleaseTemporary(rt);}
            }
        }
        private static void ValidatePanel(DemoFlow flow,string name)
        {
            var panel=flow.ExistingHud.GetComponentsInChildren<RectTransform>().First(t=>t.name==name);
            foreach(var text in panel.GetComponentsInChildren<TMP_Text>())
            {text.ForceMeshUpdate();Assert.IsFalse(text.isTextOverflowing,"clipped "+text.name+": "+text.text);}
        }
    }
}
