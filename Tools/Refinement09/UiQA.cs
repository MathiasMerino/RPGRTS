using System;using System.IO;using System.Collections;using System.Linq;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class Refine09UiQA
{
 static async Task Shot(DemoFlow f,string tag,int w){bool done=false;Exception err=null;IEnumerator Take(){var e=DemoPlayerCapture.Save("Logs/Refinement09/"+tag+"-"+w+".png",w,w==1920?1080:768);while(true){bool next;try{next=e.MoveNext();}catch(Exception x){err=x;break;}if(!next)break;yield return e.Current;}done=true;}f.StartCoroutine(Take());var until=Time.realtimeSinceStartup+20;while(!done&&Time.realtimeSinceStartup<until)await Task.Delay(40);if(err!=null)throw err;if(!done)throw new Exception("capture timeout");}
 public static async Task<object> Run()
 {
    if(!Application.isPlaying)throw new Exception("Play required");var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Refinement09/ui-private.json");f.Director.SavePathOverride=f.SlotPath;
    if(!f.StartNew("Revision visual","warrior","human"))throw new Exception("new game");f.CompleteIntro();f.GetComponent<GuidedIntroduction>().Skip();f.Session.Paused=false;await Task.Delay(350);
    var bar=f.ExistingHud.transform.Find("Title Bar/Settlement resource strip");if(bar==null||bar.GetComponent<UnityEngine.UI.Image>()?.sprite==null)throw new Exception("missing resource plate");
    foreach(int w in new[]{1920,1366})await Shot(f,"resource-plate",w);
    var amounts=bar.GetComponentsInChildren<TMPro.TMP_Text>().Where(t=>t.name.StartsWith("Amount")).ToArray();
    if(amounts.Length!=5||amounts.Any(t=>t.isTextOverflowing))throw new Exception("resource values clipped");
    var result=new{passed=7,counts=amounts.Select(t=>t.text).ToArray(),hasPanel=true,limits="Native resource plate and capture at two target resolutions; not a full gameplay route."};
    File.WriteAllText("Logs/Refinement09/resource-qa.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }
}