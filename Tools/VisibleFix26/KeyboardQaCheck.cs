using System;using System.IO;using System.Collections;using System.Reflection;using System.Threading.Tasks;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class V26KeyboardQaCheck{
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/VisibleFix26/qa-keyboard.json");f.Director.SavePathOverride=f.SlotPath;WindowsPlayable01Probe.Folder=Path.GetFullPath("Logs/VisibleFix26");
 if(!f.StartNew("QA teclado","warrior","human"))throw new Exception("Start");f.CompleteIntro();await Task.Delay(300);f.GetComponent<GuidedIntroduction>().Skip();
 f.Director.Hero.Warp(new Vector3(-31,0,-12));var start=f.Director.Hero.transform.position;bool done=false;
 var method=typeof(WindowsPlayable01Route).GetMethod("KeyInput",BindingFlags.NonPublic|BindingFlags.Static);
 IEnumerator Run(){yield return (IEnumerator)method.Invoke(null,new object[]{UnityEngine.InputSystem.Key.W,.5f});done=true;}f.StartCoroutine(Run());
 var end=Time.realtimeSinceStartup+10;while(!done&&Time.realtimeSinceStartup<end)await Task.Delay(50);
 var distance=Vector3.Distance(start,f.Director.Hero.transform.position);
 File.WriteAllText("Logs/VisibleFix26/qa-keyboard-check.txt",$"completed={done}; distance={distance}; editor={Application.isEditor}");
 if(!done||distance<.2f)throw new Exception("QA virtual keyboard did not move hero "+distance);
 return "PASS exact Windows QA keyboard coroutine, real controller movement "+distance.ToString("F2")+"m in Editor; native follow-up required";
 }
}