using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using UnityEngine.UI;using TMPro;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21UiCheck{
 static void Check(bool b,string s){File.AppendAllText("Logs/Aethernia21/ui-checks.txt",(b?"PASS ":"FAIL ")+s+"\n");if(!b)throw new Exception(s);}
 public static async Task<object> Start(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-ui.json");f.Director.SavePathOverride=f.SlotPath;
 Check(Application.isPlaying&&f.StartNew("Revisión Aethernia21","warrior","human"),"isolated game");f.CompleteIntro();await Task.Delay(300);
 var guide=f.GetComponent<GuidedIntroduction>();Check(guide!=null,"tutorial attached to actual campaign");
 var access=f.ExistingHud.transform.Find("Manage camp").GetComponent<Button>();
 Check(access.gameObject.activeInHierarchy&&access.GetComponentInChildren<TMP_Text>().text.Contains("CONSTRUIR"),"visible construction access");
 var r=(RectTransform)access.transform;Check(r.rect.width>100,"access nonzero size");
 var initial=f.Director.Hero.transform.position;Check(f.Director.Hero.Warp(new Vector3(-31,0,-12)),"QA navigation start");
 var start=f.Director.Hero.transform.position;
 Check(f.Director.Hero.TryMoveTo(start+Vector3.forward*4),"walk command");
 var end=Time.realtimeSinceStartup+12;while(f.Director.Hero.IsMoving&&Time.realtimeSinceStartup<end)await Task.Delay(75);
 await Task.Delay(1400);Check(guide.Step==1,"tutorial movement verified by actual travel");
 guide.Skip();await Task.Delay(100);Check(f.Session.State.Facts.Contains("tutorial21:skipped")&&!guide.Visible,"skip saved as additive fact");
 guide.Replay();await Task.Delay(100);Check(guide.Step==0&&guide.Visible,"tutorial replay");
 guide.Skip();f.Director.Hero.Warp(initial);
 return "PASS access / tutorial actual movement / skip / replay";
 }
 public static async Task<object> Catalog(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.Session.State.Demo.Chapter=DemoChapter.Settlement;
 // QA deliberately enables the existing settlement context; no normal save is touched.
 var panel=f.GetComponent<DemoSettlementPanel>();
 f.Session.SetMode(PrototypeMode.Construction);await Task.Delay(250);
 var root=f.ExistingHud.transform.Find("Settlement management");
 // Outside territory, the production restriction correctly hides the catalogue.
 return Newtonsoft.Json.JsonConvert.SerializeObject(new{active=root.gameObject.activeInHierarchy,territory=f.Session.SettlementTravel?.InTerritory,buttons=root.GetComponentsInChildren<Button>(true).Length,cards=root.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("Build ")),guide=f.GetComponent<GuidedIntroduction>().Step});
 }
}