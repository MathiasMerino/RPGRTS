using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using Aethernia;using Object=UnityEngine.Object;
public static class PF27SkeletonPhotos{
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/PresentationFix27/qa-skeleton-photo.json");f.Director.SavePathOverride=f.SlotPath;f.StartNew("QA esqueleto","warrior","human");f.CompleteIntro();f.GetComponent<GuidedIntroduction>().Skip();f.Director.Hero.Warp(new Vector3(-31,0,-12));
 var e=f.Director.Encounter;if(!e.BeginAt(new Vector3(-31,0,-5),42))throw new Exception("Encounter");
 var v=Object.FindAnyObjectByType<EnemyCombatVisual>().Visual;var a=v.GetComponent<HumanoidVisualRig>().Animator;var oldCull=a.cullingMode;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
 var nodes=v.GetComponentsInChildren<Transform>(true);var layers=nodes.Select(t=>t.gameObject.layer).ToArray();foreach(var t in nodes)t.gameObject.layer=31;
 var cam=Camera.main;var pos=cam.transform.position;var rot=cam.transform.rotation;var size=cam.orthographicSize;var mask=cam.cullingMask;var clear=cam.clearFlags;var bg=cam.backgroundColor;var target=cam.targetTexture;var oldRig=f.CameraRig.enabled;f.CameraRig.enabled=false;
 var lamp=new GameObject("QA inspection lamp");var light=lamp.AddComponent<Light>();light.type=LightType.Point;light.range=8;light.intensity=6;light.color=new Color(1,.94f,.88f);light.cullingMask=1<<31;var rows=new System.Collections.Generic.List<object>();
 try{foreach(var gait in new[]{"Idle","Walk","Run"}){
 e.Enemy.Stop();if(gait!="Idle"){e.Enemy.Agent.speed=gait=="Walk"?1.4f:4.8f;if(!e.Enemy.TryMoveTo(new Vector3(-31,0,gait=="Walk"?-8:-2)))throw new Exception("Gait path");}
 await Task.Delay(gait=="Idle"?200:600);var center=v.transform.position+Vector3.up*.9f;
 cam.cullingMask=1<<31;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.08f,.1f,.12f);cam.orthographicSize=1.05f;cam.transform.position=center+v.transform.rotation*new Vector3(1,.35f,3);cam.transform.rotation=Quaternion.LookRotation(center-cam.transform.position);lamp.transform.position=cam.transform.position+Vector3.up;
 var clips=a.GetCurrentAnimatorClipInfo(0);if(!clips.Any(c=>c.clip.name.Contains(gait)&&c.weight>.1f))throw new Exception("Expected clip "+gait+" got "+string.Join(",",clips.Select(c=>c.clip.name+":"+c.weight)));
 var rt=RenderTexture.GetTemporary(960,960,24);cam.targetTexture=rt;RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});var prev=RenderTexture.active;RenderTexture.active=rt;var pixels=new Texture2D(960,960,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,960,960),0,0);pixels.Apply();File.WriteAllBytes("Logs/PresentationFix27/skeleton-"+gait+".png",pixels.EncodeToPNG());Object.Destroy(pixels);RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
 rows.Add(new{gait,speed=a.GetFloat("Speed"),clips=clips.Select(c=>new{c.clip.name,c.weight}).ToArray(),height=v.GetComponentsInChildren<SkinnedMeshRenderer>().Max(r=>r.bounds.size.y)});
 }
 File.WriteAllText("Logs/PresentationFix27/skeleton-photos.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return "PASS actual scene enemy rendered in Idle/Walk/Run with existing clips, no new controller";
 }finally{cam.transform.SetPositionAndRotation(pos,rot);cam.orthographicSize=size;cam.cullingMask=mask;cam.clearFlags=clear;cam.backgroundColor=bg;cam.targetTexture=target;f.CameraRig.enabled=oldRig;for(int i=0;i<nodes.Length;i++)nodes[i].gameObject.layer=layers[i];a.cullingMode=oldCull;Object.Destroy(lamp);e.Clear();f.Session.SetMode(PrototypeMode.Exploration);}
 }
}