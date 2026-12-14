using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;
namespace Aethernia
{
 // Enabled only by the existing explicit standalone QA flag; never installed in an ordinary game.
 public sealed class WorldV10PlayerObservation:MonoBehaviour
 {
  readonly List<double> frames=new();int last=-1;string folder;double began;bool sawRegions;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Install(){var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-aetherniaMasterV8Smoke");if(Application.isEditor||at<0||at+1>=args.Length)return;var g=new GameObject("Explicit V10 player observation");var p=g.AddComponent<WorldV10PlayerObservation>();p.folder=args[at+1];}
  void Awake(){Application.runInBackground=true;began=Time.realtimeSinceStartupAsDouble;RenderPipelineManager.endCameraRendering+=Rendered;DontDestroyOnLoad(gameObject);}
  void Update(){if(WorldV10.Instance?.Ready==true)sawRegions=true;}
  void Rendered(ScriptableRenderContext context,Camera camera){if(camera!=Camera.main||camera.targetTexture!=null||last==Time.frameCount)return;last=Time.frameCount;frames.Add(Time.realtimeSinceStartupAsDouble);}
  void OnApplicationQuit()
  {
   if(string.IsNullOrEmpty(folder))return;Directory.CreateDirectory(folder);var ms=frames.Zip(frames.Skip(1),(a,b)=>(b-a)*1000).OrderBy(n=>n).ToArray();
   var data=new{allFiveRegionsLoaded=sawRegions,screen=new{Screen.width,Screen.height},graphics=SystemInfo.graphicsDeviceName,api=SystemInfo.graphicsDeviceType.ToString(),cpu=SystemInfo.processorType,memoryBytes=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),elapsed=Time.realtimeSinceStartupAsDouble-began,renderedFrames=frames.Count,observedFps=frames.Count>30?(double?)(frames.Count-1)/(frames.Last()-frames.First()):null,p95ms=ms.Length>30?(double?)ms[(int)(ms.Length*.95)]:null,limits="Native player camera callbacks during mixed menu/exploration/RTS smoke, potentially hidden/batch. Not an interactive sustained 1080p RTS benchmark or FPS acceptance."};
   File.WriteAllText(Path.Combine(folder,"world-v10-observation.json"),JsonUtility.ToJson(new Record{regions=sawRegions,renderedFrames=frames.Count,graphics=SystemInfo.graphicsDeviceName,report=Newtonsoft.Json.JsonConvert.SerializeObject(data)},true));
  }
  [Serializable]sealed class Record{public bool regions;public int renderedFrames;public string graphics,report;}
  void OnDestroy(){RenderPipelineManager.endCameraRendering-=Rendered;}
 }
}