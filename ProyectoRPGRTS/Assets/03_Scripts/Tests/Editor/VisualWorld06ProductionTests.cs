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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class VisualWorld06ProductionTests
    {
        [UnityTest,Timeout(180000)]public IEnumerator MainThreeClassesNativeShiftOrbitAndRenderedArt()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);yield return new EnterPlayMode();yield return null;yield return null;
            var f=Object.FindAnyObjectByType<DemoFlow>();var context=f.GetComponent<VisualWorld06Context>();Assert.IsNotNull(context);
            Assert.IsFalse(context.Comparison);Assert.IsNotNull(context.Library);
            f.SlotPath="Logs/VisualWorld06/production-qa.json";f.Director.SavePathOverride=f.SlotPath;
            foreach(var id in new[]{"mage","monk","warrior"})
            {
                Assert.IsTrue(f.StartNew("Producción visual",id,"human"));f.CompleteIntro();yield return UxExperienceRoute.Wait(.25f);
                Assert.That(f.Session.State.ClassId,Is.EqualTo(id));
                var rig=f.Director.Hero.GetComponentInChildren<HumanoidVisualRig>();
                Assert.IsNotNull(rig,id);Assert.IsTrue(rig.IsUsable,id);
            }
            var camera=Camera.main;
            Assert.IsTrue(f.Director.Hero.Warp(new Vector3(1.5f,0,-1.8f)));
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(Vector3.zero);f.CameraRig.SetZoom(9.5f);f.CameraRig.FocusOn(new Vector3(5,0,4.5f));
            yield return UxExperienceRoute.Wait(.5f);
            yield return DemoCapture.Save("Logs/VisualWorld06/production-1080.png",1920,1080);
            yield return Probe(camera);
            var keyboard=InputSystem.AddDevice<Keyboard>();var mouse=InputSystem.AddDevice<Mouse>();
            var background=InputSystem.settings.backgroundBehavior;var focus=InputSystem.settings.editorInputBehaviorInPlayMode;
            var update=InputSystem.settings.updateMode;var run=Application.runInBackground;
            try
            {
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;Application.runInBackground=true;
                var start=camera.transform.eulerAngles.y;Assert.IsTrue(f.CameraRig.CinematicControls);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.LeftShift));
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(Screen.width*.65f,Screen.height*.5f),buttons=4,delta=new Vector2(24,0)});
                InputSystem.Update();yield return UxExperienceRoute.Wait(.25f);
                Assert.That(Mathf.Abs(Mathf.DeltaAngle(start,camera.transform.eulerAngles.y)),Is.GreaterThan(2),"existing Shift + MMB orbit input");
                InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);InputSystem.RemoveDevice(keyboard);InputSystem.settings.backgroundBehavior=background;
                InputSystem.settings.editorInputBehaviorInPlayMode=focus;InputSystem.settings.updateMode=update;Application.runInBackground=run;
            }
            foreach(var entry in context.Library.Pieces)
            {
                Assert.IsNotNull(entry.Prefab,entry.Id);
                Assert.IsEmpty(entry.Prefab.GetComponentsInChildren<Collider>(true),entry.Id);
                foreach(var r in entry.Prefab.GetComponentsInChildren<Renderer>(true))
                    foreach(var m in r.sharedMaterials){Assert.IsNotNull(m,entry.Id);Assert.IsTrue(m.shader.isSupported,m.name);Assert.IsFalse(ShaderUtil.ShaderHasError(m.shader),m.name);}
            }
            LogAssert.NoUnexpectedReceived();yield return new ExitPlayMode();
        }
        static IEnumerator Probe(Camera camera)
        {
            var original=camera.targetTexture;var rt=RenderTexture.GetTemporary(1920,1080,24);var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
            var watch=new Stopwatch();var samples=new List<double>();var renders=0;
            void Rendered(ScriptableRenderContext context,Camera c){if(c==camera)renders++;}
            camera.targetTexture=rt;RenderPipelineManager.endCameraRendering+=Rendered;
            try
            {
                for(var i=0;i<8;i++)yield return null;
                for(var i=0;i<40;i++)
                {
                    watch.Restart();yield return null;var previous=RenderTexture.active;RenderTexture.active=rt;
                    pixel.ReadPixels(new Rect(960,540,1,1),0,0,false);pixel.Apply(false);RenderTexture.active=previous;watch.Stop();samples.Add(watch.Elapsed.TotalMilliseconds);
                }
                samples.Sort();Assert.That(renders,Is.GreaterThanOrEqualTo(40));
                File.WriteAllText("Logs/VisualWorld06/production-render.csv",
                    "width,height,samples,renders,median_ms,p95_ms,allocated_mb,draw_calls,set_pass,triangles,context\n"+
                    $"1920,1080,40,{renders},{samples[20].ToString("F2",CultureInfo.InvariantCulture)},{samples[37].ToString("F2",CultureInfo.InvariantCulture)},{Profiler.GetTotalAllocatedMemoryLong()/1048576},{UnityStats.drawCalls},{UnityStats.setPassCalls},{UnityStats.triangles},offscreen-editor-global-stats-readback-not-interactive-fps\n");
            }
            finally{RenderPipelineManager.endCameraRendering-=Rendered;camera.targetTexture=original;Object.Destroy(pixel);RenderTexture.ReleaseTemporary(rt);}
        }
    }
}
