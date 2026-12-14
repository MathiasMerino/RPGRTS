using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21Capture{
 public static async Task<object> Before(){return await Save("village-before",true);}
 public static async Task<object> After(){return await Save("village-after",true);}
 public static async Task<object> Catalog(){return await Save("construction-cards",false);}
 public static async Task<object> Hud(){return await Save("hud",false);}
 public static async Task<object> Save(string label,bool profile){
 var f=Object.FindAnyObjectByType<DemoFlow>();var cam=Camera.main;var was=f.Session.Paused;f.Session.Paused=false;
 var f0=Time.frameCount;await Task.Delay(300);
 foreach(var size in new[]{new[]{1920,1080},new[]{1366,768}}){
 bool done=false;
 IEnumerator Capture(){yield return DemoPlayerCapture.Save("Logs/Aethernia21/"+label+"-"+size[0]+".png",size[0],size[1]);done=true;}
 f.StartCoroutine(Capture());var end=Time.realtimeSinceStartup+20;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(75);if(!done)throw new Exception("Capture timeout");
 }
 if(profile){f.Session.Paused=true;File.WriteAllText("Logs/Aethernia21/"+label+"-camera.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {position=new[]{cam.transform.position.x,cam.transform.position.y,cam.transform.position.z},rotation=new[]{cam.transform.rotation.x,cam.transform.rotation.y,cam.transform.rotation.z,cam.transform.rotation.w},cam.orthographic,cam.orthographicSize,cam.fieldOfView,quality=QualitySettings.GetQualityLevel()}));
 var lines=new List<string>{"frame,cpu_ms,gpu_ms,draw_calls,triangles,context"};var sample=new FrameTiming[1];
 for(int i=0;i<45;i++){FrameTimingManager.CaptureFrameTimings();await Task.Delay(40);var n=FrameTimingManager.GetLatestTimings(1,sample);lines.Add($"{Time.frameCount},{(n>0?sample[0].cpuFrameTime:0)},{(n>0?sample[0].gpuFrameTime:0)},{UnityStats.drawCalls},{UnityStats.triangles},Editor paused same viewpoint");}
 File.WriteAllLines("Logs/Aethernia21/"+label+"-performance.csv",lines);
 }
 f.Session.Paused=was;
 return "Captured "+label+"; advancing frames "+(Time.frameCount-f0);
 }
 public static async Task<object> EnterLand(){
 var f=Object.FindAnyObjectByType<DemoFlow>();var s=f.Session.State;
 foreach(var fact in new[]{"ch01:camp-brief","ch01:captain",PlayerSettlementTravel.Charter,PlayerSettlementTravel.Discovered})
 if(!s.Facts.Contains(fact))s.Facts.Add(fact);
 s.Demo.Chapter=DemoChapter.Settlement;s.Gold=95;s.Wood=60;s.Food=30;
 if(!f.Session.SettlementTravel.BeginTravel(true))throw new Exception("Travel refused");
 var end=Time.realtimeSinceStartup+20;while(f.Session.SettlementTravel.Pending&&Time.realtimeSinceStartup<end)await Task.Delay(100);
 if(!f.Session.SettlementTravel.InTerritory)throw new Exception("Land not loaded");
 f.GetComponent<DemoSettlementPanel>().Open();await Task.Delay(300);
 return await Save("construction-cards",false);
 }
}