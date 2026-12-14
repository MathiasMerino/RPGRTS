using System;using System.IO;using System.Linq;using System.Threading.Tasks;using System.Collections;using UnityEngine;using Aethernia;
public static class R11Baseline{
 public static async Task<object> Run(){
 var f=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Refinement11/qa-save.json");f.Director.SavePathOverride=f.SlotPath;f.EncounterSeed=71;
 await Shot(f,"before-menu");f.CreateCharacter();await Shot(f,"before-creation");
 if(!f.StartNew("QA V11","warrior","human"))throw new Exception("new game");f.CompleteIntro();await Task.Delay(500);f.ExistingHud.FindControl("page-session").onClick.Invoke();await Shot(f,"before-pause");f.ExistingHud.ClosePanels();return new{baseline=true,frame=Time.frameCount,slot=f.SlotPath};}
 static async Task Shot(DemoFlow f,string name){await Task.Delay(200);bool done=false;IEnumerator Take(){yield return DemoPlayerCapture.Save("Logs/Refinement11/"+name+".png",1920,1080);done=true;}f.StartCoroutine(Take());while(!done)await Task.Delay(60);}
}