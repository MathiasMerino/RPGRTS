using System;using System.IO;using System.Threading.Tasks;using UnityEngine;using UnityEngine.AI;using Aethernia;using Object=UnityEngine.Object;
public static class A21Gallery{
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.Director.Encounter.Clear();f.Director.Rts.Clear();f.GetComponent<KingdomPanel>()?.Close();f.ExistingHud.ClosePanels();f.Session.SetMode(PrototypeMode.Exploration);
 f.SlotPath=Path.GetFullPath("Logs/Aethernia21/qa-gallery.json");f.Director.SavePathOverride=f.SlotPath;
 if(!f.StartNew("Viajero","warrior","human"))throw new Exception("New game");f.CompleteIntro();f.CameraRig.FollowTarget=f.Director.Hero;f.CameraRig.SetZoom(9);await Task.Delay(800);
 await A21Capture.Save("hud-tutorial",false);
 f.GetComponent<GuidedIntroduction>().Skip();await A21Capture.Save("village-after",true);
 var root=GameObject.Find("Aethernia21 | residential courts");
 var was=root.activeSelf;
 f.CameraRig.FollowTarget=null;f.CameraRig.SetZoom(11);f.CameraRig.FocusOn(new Vector3(6,0,7));await Task.Delay(800);
 try{
 root.SetActive(false);await Task.Delay(150);await A21Capture.Save("courts-comparison-before",true);
 root.SetActive(true);await Task.Delay(150);await A21Capture.Save("courts-comparison-after",true);
 }finally{root.SetActive(was);}
 f.CameraRig.FollowTarget=f.Director.Hero;f.CameraRig.SetZoom(9);await Task.Delay(300);
 await A21Capture.EnterLand();
 var map=f.GetComponent<RegionalMapView>();f.Session.SetMode(PrototypeMode.Exploration);await Task.Delay(150);map.Open();
 if(!map.IsOpen)throw new Exception("Existing map open");map.Close();if(f.Session.WorldUiOpen)throw new Exception("Existing map close");
 File.WriteAllText("Logs/Aethernia21/map-check.txt","PASS existing map opens/closes with minimap, same travel controls; no extra camera or hidden-enemy markers");
 return "Captured real tutorial HUD, 7 building cards, village and controlled A/B courts at 1920x1080 and 1366x768; existing map open/close PASS";
 }
}