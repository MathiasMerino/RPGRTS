using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
namespace Aethernia
{
    // Opt-in release-player QA; never installed in ordinary play.
    public sealed class WindowsPlayable01Probe:MonoBehaviour
    {
        public static string Folder;
        private readonly List<string> errors=new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Install()
        {
            var args=Environment.GetCommandLineArgs();var i=Array.IndexOf(args,"-aetherniaWindows01Qa");
            if(i<0||i+1>=args.Length)return;
            Folder=Path.GetFullPath(args[i+1]);Directory.CreateDirectory(Folder);
            DemoPreferences.SessionStorageKey="Aethernia.Windows01.QA.v1";
            new GameObject("Explicit Windows 01 QA").AddComponent<WindowsPlayable01Probe>();
        }
        void OnEnable(){Application.logMessageReceived+=Logged;}
        void OnDestroy(){Application.logMessageReceived-=Logged;}
        void Logged(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(text);}
        IEnumerator Start()
        {
            Application.runInBackground=true;
            yield return null;yield return null;
            var flow=FindAnyObjectByType<DemoFlow>();
            if(flow==null){File.WriteAllText(Path.Combine(Folder,"result.txt"),"FAIL missing DemoFlow");Application.Quit(2);yield break;}
            File.WriteAllText(Path.Combine(Folder,"environment.txt"),$"unity={Application.unityVersion}\nproduct={Application.productName}\npersistent={Application.persistentDataPath}\nslot={flow.SlotPath}\nresolution={Screen.width}x{Screen.height}\ngpu={SystemInfo.graphicsDeviceName}\nscene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}\neditor={Application.isEditor}");
            var resume=Array.IndexOf(Environment.GetCommandLineArgs(),"-demoResume")>=0;
            var stack=new Stack<IEnumerator>();stack.Push(resume?WindowsPlayable01Route.Resume(flow):WindowsPlayable01Route.Run(flow));
            var deadline=Time.realtimeSinceStartup+840;
            while(stack.Count>0)
            {
                object step;
                try
                {
                    if(Time.realtimeSinceStartup>deadline)throw new TimeoutException("QA route exceeded 14 minutes");
                    var top=stack.Peek();if(!top.MoveNext()){stack.Pop();continue;}
                    step=top.Current;if(step is IEnumerator nested){stack.Push(nested);continue;}
                }
                catch(Exception e){File.WriteAllText(Path.Combine(Folder,"result.txt"),"FAIL "+e);Application.Quit(2);yield break;}
                yield return step;
            }
            File.WriteAllLines(Path.Combine(Folder,"runtime-errors.txt"),errors);
            File.WriteAllText(Path.Combine(Folder,"result.txt"),errors.Count==0?"PASS Windows standalone "+(resume?"Continue exact persistent contract":"fresh menu/classes/Chapter I/building/production/RPG/RTS/ruins/save"):"FAIL runtime errors: "+errors.Count);
            Application.Quit(errors.Count==0?0:2);
        }
        public static void Check(bool ok,string step)
        {File.AppendAllText(Path.Combine(Folder,"steps.txt"),(ok?"PASS ":"FAIL ")+step+"\n");if(!ok)throw new InvalidOperationException(step);}
        public static IEnumerator Capture(string name)=>DemoPlayerCapture.Save(Path.Combine(Folder,name+".png"),1920,1080);
        public static IEnumerator Measure(DemoFlow flow)
        {
            var camera=Camera.main;var count=0;var samples=new List<float>();float previous=Time.realtimeSinceStartup;
            void Rendered(ScriptableRenderContext c,Camera actual)
            {if(actual!=camera||actual.targetTexture!=null)return;var now=Time.realtimeSinceStartup;samples.Add(now-previous);previous=now;count++;}
            yield return UxExperienceRoute.Wait(1);
            var start=Time.realtimeSinceStartup;previous=start;RenderPipelineManager.endCameraRendering+=Rendered;
            try{yield return UxExperienceRoute.Wait(5);}
            finally{RenderPipelineManager.endCameraRendering-=Rendered;}
            var duration=Time.realtimeSinceStartup-start;
            if(count<=10&&Array.IndexOf(Environment.GetCommandLineArgs(),"-aetherniaHiddenQa")>=0)
            {
                File.WriteAllText(Path.Combine(Folder,"performance.txt"),$"status=NOT_MEASURED\nrendered_frames={count}\nreason=Hidden player does not continuously render its window; offscreen captures do not measure gameplay FPS.");
                yield break;
            }
            Check(count>10,"normal player main-camera frames rendered without offscreen target");
            samples.Sort();
            File.WriteAllText(Path.Combine(Folder,"performance.txt"),$"rendered_frames={count}\nseconds={duration:F3}\nrendered_fps={count/duration:F2}\nmedian_frame_ms={samples[samples.Count/2]*1000:F2}\np95_frame_ms={samples[(int)(samples.Count*.95f)]*1000:F2}\nallocated_mb={Profiler.GetTotalAllocatedMemoryLong()/1048576}\nresolution={Screen.width}x{Screen.height}\ncontext=normal Windows player static village automatic QA, no readback during measurement, not a human traversal or GPU-only timing");
        }
    }
}
