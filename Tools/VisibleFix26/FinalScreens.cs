using System;using System.IO;using System.Linq;using System.Threading.Tasks;using System.Collections;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class V26FinalScreens{
 static async Task Shot(DemoFlow f,string name){foreach(var w in new[]{1920,1366}){bool done=false;IEnumerator Save(){yield return DemoPlayerCapture.Save("Logs/VisibleFix26/"+name+"-"+w+".png",w,w==1920?1080:768);done=true;}f.StartCoroutine(Save());var end=Time.realtimeSinceStartup+15;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(50);if(!done)throw new Exception("Capture "+name);}}
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/VisibleFix26/qa-final-captures.json");f.Director.SavePathOverride=f.SlotPath;
 f.Director.Encounter.Clear();f.Director.Rts.Clear();f.Session.SetMode(PrototypeMode.Exploration);
 if(!f.StartNew("Viajero","warrior","human"))throw new Exception("Private new game failed");
 f.CompleteIntro();await Task.Delay(250);f.GetComponent<GuidedIntroduction>().Skip();f.CameraRig.FollowTarget=null;
 var mill=GameObject.Find("V26 | Windmill of the frontier");
 f.CameraRig.FocusOn(mill.transform.position+Vector3.up*2);f.CameraRig.SetZoom(8);await Task.Delay(400);await Shot(f,"mill-fixed");
 var guard=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId=="ux02-guard");
 var camera=f.CameraRig.GetComponent<Camera>();var oldPos=camera.transform.position;var oldRot=camera.transform.rotation;var oldSize=camera.orthographicSize;var oldNear=camera.nearClipPlane;
 try{f.CameraRig.enabled=false;camera.nearClipPlane=1.95f;var look=guard.transform.position+Vector3.up*.9f;camera.transform.position=look+new Vector3(-4,3,5);camera.transform.rotation=Quaternion.LookRotation(look-camera.transform.position);camera.orthographicSize=3.4f;await Task.Delay(200);await Shot(f,"guard-inspection");}
 finally{camera.transform.SetPositionAndRotation(oldPos,oldRot);camera.orthographicSize=oldSize;camera.nearClipPlane=oldNear;f.CameraRig.enabled=true;}
 f.ShowMain();f.CreateCharacter();await Task.Delay(150);
 foreach(var race in new[]{"elf","dwarf"}){f.Front.Controls["race-"+race].onClick.Invoke();f.Front.Controls["class-warrior"].onClick.Invoke();await Task.Delay(300);await Shot(f,"creation-"+race);}
 return "Captured final textured roof/path, actual guard from inspection camera and full racial creation UI at1920/1366";
 }
}