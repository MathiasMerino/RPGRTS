using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using Aethernia;using Object=UnityEngine.Object;
public static class RV3ReviewPlay{
 static void Shot(string name){var cam=Camera.main;var target=cam.targetTexture;var previous=RenderTexture.active;var rt=RenderTexture.GetTemporary(1920,1080,24);try{cam.targetTexture=rt;RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var pixels=new Texture2D(1920,1080,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,1920,1080),0,0);pixels.Apply();File.WriteAllBytes("../LocalProduction/RacialV3/References/"+name+".png",pixels.EncodeToPNG());Object.Destroy(pixels);}finally{RenderTexture.active=previous;cam.targetTexture=target;RenderTexture.ReleaseTemporary(rt);}}
 public static async Task<object> Run(){
 if(!Application.isPlaying)throw new Exception("Play required");var models=Object.FindObjectsByType<CharacterVisualModel>().OrderBy(m=>m.transform.position.x).ToArray();if(models.Length!=4)throw new Exception("Four real models required");Camera.main.orthographicSize=2.2f;
 foreach(var m in models){m.ApplyEquipment(new PrototypeState{Armour="cloth",Weapon="training-sword"});m.SetCombatPresentation(false);var driver=m.GetComponent<HumanoidAnimationDriver>();driver.enabled=false;var a=m.GetComponent<HumanoidVisualRig>().Animator;a.runtimeAnimatorController=driver.Profile.Controller;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();a.SetFloat("Speed",0);a.SetFloat("GaitRate",1);a.SetInteger("Locomotion",0);a.Play("Locomotion");a.Update(.02f);}
 await Task.Delay(700);Shot("comparison-live-idle");var results=new System.Collections.Generic.List<object>();
 foreach(var motion in new[]{"Walk","Run","Attack","Defend","Hit","Defeat"}){
 foreach(var m in models){var a=m.GetComponent<HumanoidVisualRig>().Animator;var locomotion=motion=="Walk"||motion=="Run";a.SetFloat("Speed",motion=="Walk"?1.4f:motion=="Run"?4.6f:0);a.SetInteger("Locomotion",motion=="Walk"?1:motion=="Run"?2:0);a.Play(locomotion?"Locomotion":motion,0,.3f);a.Update(.02f);}
 await Task.Delay(160);
 foreach(var m in models){var a=m.GetComponent<HumanoidVisualRig>().Animator;var clips=a.GetCurrentAnimatorClipInfo(0);if(clips.Length==0||clips.All(c=>c.weight<.1f))throw new Exception("No active motion "+m.name);results.Add(new{model=m.name,motion,clips=clips.Select(c=>new{c.clip.name,c.weight}).ToArray()});}
 if(motion=="Run"||motion=="Defend")Shot("comparison-live-"+motion);
 }
 File.WriteAllText("../LocalProduction/RacialV3/live-review.json",Newtonsoft.Json.JsonConvert.SerializeObject(results,Newtonsoft.Json.Formatting.Indented));return "PASS four actual models in isolated Play comparison, six active motion states plus Idle; visual clothing acceptance remains FAILED/pending, not gameplay approval";
 }
}