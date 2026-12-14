using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEngine.UI;using TMPro;using Aethernia;using Object=UnityEngine.Object;
public static class A21FinalUi{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/final-ui-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 static async Task Wait(Func<bool> ready,string s){var end=Time.realtimeSinceStartup+20;while(!ready()&&Time.realtimeSinceStartup<end)await Task.Delay(75);Check(ready(),s);}
 static async Task Capture(DemoFlow f,string name){foreach(var w in new[]{1920,1366}){bool done=false;IEnumerator Save(){yield return DemoPlayerCapture.Save("Logs/Aethernia21/"+name+"-"+w+".png",w,w==1920?1080:768);done=true;}f.StartCoroutine(Save());await Wait(()=>done,"capture "+name+" "+w);}}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-final-ui.json");f.Director.SavePathOverride=f.SlotPath;
 Check(f.StartNew("Viajero","warrior","human"),"fresh private UI game");f.CompleteIntro();await Task.Delay(200);
 var guide=f.GetComponent<GuidedIntroduction>();guide.Skip();f.ExistingHud.ClosePanels();
 var help=f.ExistingHud.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Ayuda");help.onClick.Invoke();await Task.Delay(150);
 var hud=f.ExistingHud.CompactView;var replay=hud.HelpPanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Replay introduction");
 Check(hud.HelpOpen&&replay.gameObject.activeInHierarchy,"actual Ayuda opens replay button");await Capture(f,"help-replay");
 replay.onClick.Invoke();await Task.Delay(150);
 Check(!hud.HelpOpen&&!hud.HelpPanel.activeInHierarchy&&guide.Visible&&guide.Step==0,"replay closes actual help panel and restarts guide");
 var skip=f.ExistingHud.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Skip introduction");
 var label=skip.GetComponentInChildren<TMP_Text>();label.ForceMeshUpdate();
 Check(label.text=="Omitir"&&label.textInfo.characterCount==6&&!label.isTextOverflowing,"skip label renders completely");
 var gold=f.Session.State.Gold;var wood=f.Session.State.Wood;skip.onClick.Invoke();await Task.Delay(100);
 Check(!guide.Visible&&f.Session.State.Gold==gold&&f.Session.State.Wood==wood,"actual Skip button has no resource cost");
 var s=f.Session.State;foreach(var fact in new[]{"ch01:camp-brief","ch01:captain","demo-camp-secured",PlayerSettlementTravel.Charter,PlayerSettlementTravel.Discovered,PlayerSettlementTravel.Arrived})if(!s.Facts.Contains(fact))s.Facts.Add(fact);
 s.Demo.Chapter=DemoChapter.Settlement;s.Gold=95;s.Wood=60;s.Food=30;
 Check(f.Session.SettlementTravel.BeginTravel(true),"settlement opens");await Wait(()=>!f.Session.SettlementTravel.Pending,"settlement loaded");
 f.GetComponent<DemoSettlementPanel>().Open();await Task.Delay(100);
 var panel=f.ExistingHud.transform.Find("Settlement management");
 Button Tab(string id)=>panel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Category "+id);
 int Cards()=>panel.GetComponentsInChildren<Button>().Count(b=>b.name.StartsWith("Build "));
 Tab("farm").onClick.Invoke();Check(Cards()==3,"economic category shows farm workshop warehouse");
 Tab("barracks").onClick.Invoke();Check(Cards()==2,"military category shows barracks palisade");
 Tab("").onClick.Invoke();Check(Cards()==7,"all seven existing plans available");
 foreach(var t in panel.GetComponentsInChildren<TMP_Text>().Where(t=>t.name=="Building title"||t.name=="Build action")){t.ForceMeshUpdate();Check(!t.isTextOverflowing,"card text fits "+t.text);}
 f.Session.SetMode(PrototypeMode.Exploration);
 Check(f.Session.SettlementTravel.BeginTravel(false),"return through existing travel");await Wait(()=>!f.Session.SettlementTravel.Pending,"returned");
 f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(7);
 f.CameraRig.FocusOn(new Vector3(-8,1,14));await Task.Delay(650);await Capture(f,"weaver-courtyard");
 f.CameraRig.FocusOn(new Vector3(22,1,17));await Task.Delay(650);await Capture(f,"orchard-courtyard");
 return "PASS real help/replay/skip, seven cards, categories and full labels; actual courtyard detail captures";
 }
}