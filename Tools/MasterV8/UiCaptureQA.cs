using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.UI;using Aethernia;using Object=UnityEngine.Object;
public static class MasterV8UiQA{
 public static string Tag="before";static List<string> checks=new();static void Check(bool b,string s){if(!b)throw new Exception(s);checks.Add(s);}
 static async Task Shot(DemoFlow f,string tag,int w,int h){bool done=false;Exception error=null;IEnumerator Take(){var e=DemoPlayerCapture.Save("Logs/MasterV8/UI/"+Tag+"-"+tag+"-"+w+".png",w,h);while(true){bool next;try{next=e.MoveNext();}catch(Exception ex){error=ex;break;}if(!next)break;yield return e.Current;}done=true;}f.StartCoroutine(Take());var until=Time.realtimeSinceStartup+20;while(!done&&Time.realtimeSinceStartup<until)await Task.Delay(40);if(error!=null)throw error;Check(done,"capture "+tag+" "+w);}
 public static async Task<object> Before(){Tag="before";return await Run();}
 public static async Task<object> After(){Tag="after";return await Run();}
 public static async Task<object> Run(){
 Check(Application.isPlaying,"actual MAIN Play");var f=Object.FindAnyObjectByType<DemoFlow>();Check(f.Front.AlphaLayout,"active Alpha frontend");f.ShowMain();await Task.Delay(300);
 foreach(var key in new[]{"new","continue","load","options","credits","quit"})Check(f.Front.Controls.ContainsKey(key),"menu action "+key);
 foreach(var size in new[]{new[]{1920,1080},new[]{1366,768}})await Shot(f,"main",size[0],size[1]);
 f.CreateCharacter();foreach(var race in new[]{"human","elf","dwarf","orc"}){f.Front.ChooseRace(race);f.Front.ChooseClass(race=="dwarf"?"mage":race=="elf"?"monk":"warrior");await Task.Delay(350);Check(ProductionUiSkin.Head(race,f.Front.ChosenClass)!=null,"live portrait "+race);await Shot(f,"creation-"+race,1366,768);}
 await Shot(f,"creation-orc",1920,1080);
 var texts=f.Front.GetComponentsInChildren<TMPro.TMP_Text>().Where(t=>t.gameObject.activeInHierarchy).Select(t=>new{t.name,t.text,overflow=t.isTextOverflowing}).ToArray();
 File.WriteAllText("Logs/MasterV8/UI/"+Tag+"-qa.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=checks.Count,texts,limits="Actual Unity camera+Canvas capture at specified render target sizes, not OS desktop screenshot or pointer-event verification."},Newtonsoft.Json.Formatting.Indented));return new{passed=checks.Count,texts};
 }}