using System;using System.IO;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class A21Reproduce{
 public static async Task<object> Run(){
 if(!Application.isPlaying)throw new Exception("Play required");
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-nav.json");f.Director.SavePathOverride=f.SlotPath;
 if(!f.StartNew("QA Aethernia21","warrior","human"))throw new Exception("StartNew rejected");
 f.CompleteIntro();var frame=Time.frameCount;var until=Time.realtimeSinceStartup+15;while(Time.frameCount<frame+10&&Time.realtimeSinceStartup<until)await Task.Delay(75);
 var hero=f.Director.Hero.transform.position;var result=f.Director.Rts.BeginWithHero(f.Director.Hero);
 var data=new{frameAdvanced=Time.frameCount-frame,began=result,active=f.Director.Rts.Active,heroUnchanged=Vector3.Distance(hero,f.Director.Hero.transform.position)<.001f,f.Session.Mode};
 var json=Newtonsoft.Json.JsonConvert.SerializeObject(data);File.WriteAllText("Logs/Aethernia21/rts-before.json",json);return json;
 }
}