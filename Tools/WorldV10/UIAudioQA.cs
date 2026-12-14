using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.UI;using TMPro;using Aethernia;using Object=UnityEngine.Object;
public static class V10UIAudioQA
{
 static readonly List<string> checks=new();static DemoFlow f;
 static void Check(bool b,string label){if(!b)throw new Exception(label);checks.Add(label);}
 static async Task Wait(Func<bool> p,int seconds=15){float end=Time.realtimeSinceStartup+seconds;while(!p()&&Time.realtimeSinceStartup<end)await Task.Delay(60);Check(p(),"asynchronous action complete");}
 public static async Task<object> Run()
 {
  f=Object.FindAnyObjectByType<DemoFlow>();checks.Clear();var w=f.GetComponent<WorldV10>();await Wait(()=>w.Ready);
  Check(f.IsPlaying,"native session playing");f.GetComponent<WorldExploration>().Close();f.ExistingHud.ClosePanels();
  f.ExistingHud.FindControl("page-overview").onClick.Invoke();await Task.Delay(250);
  var browse=f.ExistingHud.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Browse chapters");
  for(int n=0;n<5;n++){browse.onClick.Invoke();await Task.Delay(180);var panel=browse.transform.parent;foreach(var text in panel.GetComponentsInChildren<TMP_Text>().Where(t=>t.gameObject.activeInHierarchy)){text.ForceMeshUpdate();Check(!text.isTextOverflowing,"journal no overflow "+text.name);}}
  foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1366,768)}){
   bool done=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/WorldV10/journal-"+size.x+".png",size.x,size.y);done=true;}f.StartCoroutine(Take());await Wait(()=>done);
  }
  f.ExistingHud.ClosePanels();var a=AudioDirector.Instance;Check(a!=null&&Object.FindObjectsByType<AudioDirector>().Length==1,"one AudioDirector");
  await Task.Delay(1200);Check(a.CurrentMusic!=null&&a.CurrentAmbience!=null,"region music and ambience assigned");
  var sources=a.GetComponentsInChildren<AudioSource>();Check(sources.Any(s=>s.isPlaying&&s.clip==a.CurrentMusic),"music source actually playing");Check(sources.Any(s=>s.isPlaying&&s.clip==a.CurrentAmbience),"ambience source actually playing");
  float[] data=new float[2048];double energy=0;int samples=0;
  for(int n=0;n<10;n++){AudioListener.GetOutputData(data,0);foreach(var sample in data){energy+=sample*sample;samples++;}await Task.Delay(50);}
  double rms=Math.Sqrt(energy/Math.Max(1,samples));Check(rms>1e-6,"non-silent audio RMS");
  var result=new{passed=checks.Count,checks,rms,voices=sources.Length,music=a.CurrentMusic.name,ambience=a.CurrentAmbience.name,limits="Editor playback and listener output; not a hardware speaker audibility guarantee or volume sweep."};
  File.WriteAllText("Logs/WorldV10/ui-audio-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }
}