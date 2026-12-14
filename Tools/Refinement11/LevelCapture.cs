using System;using System.IO;using System.Collections;using UnityEngine;using Aethernia;
public static class R11LevelCapture{
public static object Arm(){var f=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();f.StartCoroutine(Capture(f));return "Armed for next real native level notice; no XP injected.";}
static IEnumerator Capture(DemoFlow f){float end=Time.realtimeSinceStartup+500;while(Time.realtimeSinceStartup<end){var n=UnityEngine.Object.FindAnyObjectByType<KingdomManagementWorld>();if(n!=null&&n.NoticeVisible){yield return new WaitForSecondsRealtime(.6f);if(n.NoticeVisible){yield return DemoPlayerCapture.Save("Logs/Refinement11/after-level-up.png",1920,1080);File.WriteAllText("Logs/Refinement11/level-capture.txt","Captured native LevelNotices="+n.LevelNotices+"; HeroLevel="+f.Session.State.HeroLevel+"; XP="+f.Session.State.Experience);yield break;}}yield return null;}}
}
