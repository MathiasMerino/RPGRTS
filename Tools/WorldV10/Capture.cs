using System;using System.Collections;using System.Threading.Tasks;using UnityEngine;using Aethernia;
public static class V10Capture
{
 public static async Task<object> Forest()
 {
  var f=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();var w=f.GetComponent<WorldV10>();if(!w.TravelForest(true))throw new Exception("Forest entry");
  if(!f.Director.Hero.TryMoveTo(new Vector3(0,0,65)))throw new Exception("Forest path");
  float until=Time.realtimeSinceStartup+15;while(f.Director.Hero.IsMoving&&Time.realtimeSinceStartup<until)await Task.Delay(80);
  f.CameraRig.FocusOn(f.Director.Hero.transform.position);await Task.Delay(300);
  bool done=false;IEnumerator Shot(){yield return DemoPlayerCapture.Save("Logs/WorldV10/forest-unity-1920.png",1920,1080);done=true;}
  f.StartCoroutine(Shot());while(!done)await Task.Delay(60);w.TravelForest(false);return new{capture="Logs/WorldV10/forest-unity-1920.png"};
 }
}