using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class VisualIntegration07PreservationTests
    {
        [Test]public void RoadLayersPreserveHeightsHolesAndRouteFootprint()
        {
            var source=AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/Art/Environments/Aethernia/VillaTripo/Refinement02/Terrain Refinement 02.asset");
            var changed=AssetDatabase.LoadAssetAtPath<TerrainData>(VisualIntegration07Author.Root+"/Terrain/Village.asset");
            Assert.That(changed.size,Is.EqualTo(source.size));
            Assert.That(changed.GetHeights(0,0,changed.heightmapResolution,changed.heightmapResolution).Cast<float>()
                .SequenceEqual(source.GetHeights(0,0,source.heightmapResolution,source.heightmapResolution).Cast<float>()),Is.True);
            Assert.That(changed.GetHoles(0,0,changed.holesResolution,changed.holesResolution).Cast<bool>()
                .SequenceEqual(source.GetHoles(0,0,source.holesResolution,source.holesResolution).Cast<bool>()),Is.True);
            var a=source.GetAlphamaps(0,0,source.alphamapWidth,source.alphamapHeight);
            var b=changed.GetAlphamaps(0,0,changed.alphamapWidth,changed.alphamapHeight);
            double before=0,after=0;float max=0;
            for(var y=0;y<source.alphamapHeight;y++)for(var x=0;x<source.alphamapWidth;x++)
            {
                var old=a[y,x,1]+a[y,x,6]+a[y,x,7];var current=b[y,x,1]+b[y,x,6]+b[y,x,7];
                max=Mathf.Max(max,Mathf.Abs(old-current));before+=old;after+=current;
                foreach(var i in new[]{0,2,3,4,5})Assert.That(Mathf.Abs(a[y,x,i]-b[y,x,i]),Is.LessThan(.008f));
            }
            Assert.That(max,Is.LessThan(.016f));Assert.That(after,Is.GreaterThan(before*.98),"do not erase road masks");
            foreach(var index in new[]{1,6,7})
            {
                Assert.That(changed.terrainLayers[index].diffuseTexture.width,Is.GreaterThanOrEqualTo(2048));
                var normal=AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(changed.terrainLayers[index].normalMapTexture)) as TextureImporter;
                Assert.That(normal.textureType,Is.EqualTo(TextureImporterType.NormalMap));
            }
            File.WriteAllText("Logs/VisualIntegration07/terrain-preservation.txt",$"heights/holes exact; road weight before={before:F2}, after={after:F2}, max quantization delta={max:F6}; grass/stone preserved");
        }
        [Test]public void OriginalScenePhysicsIsPreservedWithOnlyDeclaredPropCollision()
        {
            var scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var before=File.ReadAllLines("Logs/VisualIntegration07/physics-before.txt").Where(s=>s.Length>0).ToArray();
            var after=EnvironmentPhysicsSnapshot.Capture(scene).Split('\n');
            foreach(var line in before)Assert.That(after.Contains(line),Is.True,"Original collider changed: "+line);
            var added=after.Except(before).ToArray();
            Assert.That(added.All(s=>s.StartsWith("VWE06 · visual world/")&&s.Contains("BoxCollider")),Is.True,string.Join("\n",added));
            File.WriteAllLines("Logs/VisualIntegration07/physics-after.txt",after);
            File.WriteAllText("Logs/VisualIntegration07/physics-preservation.txt","Original colliders exact: "+before.Length+"; new declared decorative prop colliders: "+added.Length);
        }
    }
    public sealed class VisualIntegration07PerformanceTests
    {
        [UnityTest,Timeout(240000)]public IEnumerator MatchedVillageCameraBeforeAndComparison()
        {
            File.WriteAllText("Logs/VisualIntegration07/render.csv","variant,width,height,samples,renders,median_ms,p95_ms,allocated_mb,context\n");
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Probe("before");yield return new ExitPlayMode();
            EditorSceneManager.OpenScene(VisualIntegration07Author.Comparison);yield return new EnterPlayMode();yield return Probe("comparison");yield return new ExitPlayMode();
        }
        static IEnumerator Probe(string label)
        {
            yield return null;yield return null;var f=Object.FindAnyObjectByType<DemoFlow>();
            f.SlotPath="Logs/VisualIntegration07/perf-"+label+".json";f.Director.SavePathOverride=f.SlotPath;
            Assert.IsTrue(f.StartNew("Rendimiento 07","warrior","human"));f.CompleteIntro();
            Assert.IsTrue(f.Director.Hero.Warp(new Vector3(1.5f,0,-1.8f)));
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(Vector3.zero);f.CameraRig.SetZoom(9.5f);f.CameraRig.FocusOn(new Vector3(5,0,4.5f));
            yield return UxExperienceRoute.Wait(.8f);
            var camera=Camera.main;var previous=camera.targetTexture;var rt=RenderTexture.GetTemporary(1920,1080,24);
            var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);var samples=new List<double>();var renders=0;
            var timer=new System.Diagnostics.Stopwatch();
            void Rendered(ScriptableRenderContext c,Camera r){if(r==camera)renders++;}
            camera.targetTexture=rt;RenderPipelineManager.endCameraRendering+=Rendered;
            try
            {
                for(var i=0;i<8;i++)yield return null;
                for(var i=0;i<30;i++)
                {
                    timer.Restart();yield return null;var old=RenderTexture.active;RenderTexture.active=rt;
                    pixel.ReadPixels(new Rect(960,540,1,1),0,0,false);pixel.Apply(false);RenderTexture.active=old;timer.Stop();samples.Add(timer.Elapsed.TotalMilliseconds);
                }
                samples.Sort();Assert.That(renders,Is.GreaterThanOrEqualTo(30));
                File.AppendAllText("Logs/VisualIntegration07/render.csv",$"{label},1920,1080,30,{renders},{samples[15].ToString("F2",CultureInfo.InvariantCulture)},{samples[28].ToString("F2",CultureInfo.InvariantCulture)},{Profiler.GetTotalAllocatedMemoryLong()/1048576},offscreen-editor-gpu-readback-not-interactive-fps\n");
            }
            finally{RenderPipelineManager.endCameraRendering-=Rendered;camera.targetTexture=previous;Object.Destroy(pixel);RenderTexture.ReleaseTemporary(rt);}
            LogAssert.NoUnexpectedReceived();
        }
    }
}
