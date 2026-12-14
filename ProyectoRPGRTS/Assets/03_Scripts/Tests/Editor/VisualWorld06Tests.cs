using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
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
    public sealed class VisualWorld06ComparisonTests
    {
        const string Comparison="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Comparison_06.unity";
        const string Folder="Logs/VisualWorld06";
        [UnityTest,Timeout(600000)]public IEnumerator SameCameraBeforeAfterMaterialsMovementAndRender()
        {
            Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/comparison-render.csv","variant,width,height,samples,renders,median_ms,p95_ms,allocated_mb,context\n");
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return Capture("before");yield return new ExitPlayMode();
            EditorSceneManager.OpenScene(Comparison);yield return new EnterPlayMode();yield return Capture("after");yield return new ExitPlayMode();
        }
        private static IEnumerator Capture(string variant)
        {
            yield return null;yield return null;var flow=Object.FindAnyObjectByType<DemoFlow>();var d=flow.Director;
            flow.SlotPath=Folder+"/comparison-"+variant+".json";d.SavePathOverride=flow.SlotPath;
            Assert.IsTrue(flow.StartNew("Comparación visual","warrior","human"));flow.CompleteIntro();
            Assert.IsTrue(d.Hero.Warp(new Vector3(1.5f,0,-1.8f)));
            flow.CameraRig.FollowTarget=null;flow.CameraRig.SetRegion(Vector3.zero);flow.CameraRig.SetZoom(9.5f);flow.CameraRig.FocusOn(new Vector3(5,0,4.5f));
            yield return UxExperienceRoute.Wait(1.2f);
            var camera=Camera.main;
            File.WriteAllText(Folder+"/camera-"+variant+".json",JsonUtility.ToJson(new CameraInfo{Position=camera.transform.position,Angles=camera.transform.eulerAngles,Ortho=camera.orthographicSize},true));
            yield return DemoCapture.Save(Folder+"/village-"+variant+"-1080.png",1920,1080);
            Assert.IsTrue(d.Hero.TryMoveTo(new Vector3(-2,0,-3)));yield return UxExperienceRoute.Arrive(d.Hero);
            Assert.That(Vector3.Distance(d.Hero.transform.position,new Vector3(-2,0,-3)),Is.LessThan(.8f));
            if(variant=="after")
            {
                var art=GameObject.Find("VWE06 · visual world");Assert.IsNotNull(art);
                Assert.That(art.GetComponentsInChildren<Collider>().Length,Is.Zero,"art cannot silently change authoritative navigation/collisions");
                var materials=art.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
                foreach(var m in materials)
                {Assert.IsNotNull(m.shader,m.name);Assert.IsTrue(m.shader.isSupported,m.name);Assert.IsFalse(ShaderUtil.ShaderHasError(m.shader),"shader error "+m.name);}
                File.WriteAllLines(Folder+"/active-materials.txt",materials.Select(m=>m.name+"|"+m.shader.name));
            }
            Assert.IsTrue(d.Hero.Warp(new Vector3(1.5f,0,-1.8f)));flow.CameraRig.FocusOn(new Vector3(5,0,4.5f));
            yield return UxExperienceRoute.Wait(.5f);yield return Probe(camera,variant);
            LogAssert.NoUnexpectedReceived();
        }
        [Serializable]private sealed class CameraInfo {public Vector3 Position,Angles;public float Ortho;}
        private static IEnumerator Probe(Camera camera,string variant)
        {
            var previous=camera.targetTexture;var rt=RenderTexture.GetTemporary(1920,1080,24);var probe=new Texture2D(1,1,TextureFormat.RGB24,false);
            var samples=new List<double>();var renders=0;var timer=new Stopwatch();
            void Rendered(ScriptableRenderContext context,Camera rendered){if(rendered==camera)renders++;}
            camera.targetTexture=rt;RenderPipelineManager.endCameraRendering+=Rendered;
            try
            {
                for(var i=0;i<8;i++)yield return null;
                for(var i=0;i<40;i++)
                {
                    timer.Restart();yield return null;var old=RenderTexture.active;RenderTexture.active=rt;
                    probe.ReadPixels(new Rect(960,540,1,1),0,0,false);probe.Apply(false);RenderTexture.active=old;timer.Stop();samples.Add(timer.Elapsed.TotalMilliseconds);
                }
                samples.Sort();Assert.That(renders,Is.GreaterThanOrEqualTo(40));
                File.AppendAllText(Folder+"/comparison-render.csv",$"{variant},1920,1080,40,{renders},{samples[20].ToString("F2",CultureInfo.InvariantCulture)},{samples[37].ToString("F2",CultureInfo.InvariantCulture)},{Profiler.GetTotalAllocatedMemoryLong()/1048576},offscreen-editor-plus-gpu-readback-not-interactive-fps\n");
            }
            finally{RenderPipelineManager.endCameraRendering-=Rendered;camera.targetTexture=previous;Object.Destroy(probe);RenderTexture.ReleaseTemporary(rt);}
        }
    }
}
