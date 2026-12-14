using System;using System.IO;using System.Linq;using System.Collections;using System.Threading.Tasks;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using Aethernia;using Object=UnityEngine.Object;
public static class PF27NpcPhotos{
 public static async Task<object> Run(){
 var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath=Path.GetFullPath("Logs/PresentationFix27/qa-npc.json");f.Director.SavePathOverride=f.SlotPath;
 if(!f.StartNew("QA presentación","warrior","human"))throw new Exception("New game");f.CompleteIntro();await Task.Delay(300);f.GetComponent<GuidedIntroduction>().Skip();f.Session.Paused=true;
 var cam=Camera.main;var rig=f.CameraRig;var savedPos=cam.transform.position;var savedRot=cam.transform.rotation;var size=cam.orthographicSize;var ortho=cam.orthographic;var mask=cam.cullingMask;var clear=cam.clearFlags;var background=cam.backgroundColor;var oldTarget=cam.targetTexture;
 rig.enabled=false;
 var records=new System.Collections.Generic.List<object>();
 try{foreach(var id in new[]{Chapter01Log.Camp,Chapter01Log.Resident,"ux02-guard"}){
 var p=Object.FindObjectsByType<InteractionPoint>().Single(x=>x.FactId==id);var m=p.GetComponentInChildren<CharacterVisualModel>();var a=m.GetComponent<HumanoidVisualRig>().Animator;var oldCull=a.cullingMode;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
 var nodes=m.GetComponentsInChildren<Transform>(true);var layers=nodes.Select(t=>t.gameObject.layer).ToArray();foreach(var t in nodes)t.gameObject.layer=31;
 var lamp=new GameObject("Temporary NPC inspection light");var light=lamp.AddComponent<Light>();light.type=LightType.Point;light.range=8;light.intensity=5;light.color=new Color(1,.94f,.85f);light.cullingMask=1<<31;
 var center=p.transform.position+Vector3.up*.95f;lamp.transform.position=center+p.transform.forward*2+Vector3.up;
 try{
 cam.cullingMask=1<<31;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.08f,.10f,.12f);cam.orthographic=true;cam.orthographicSize=1.0f;
 foreach(var side in new[]{1,-1}){
 cam.transform.position=center+p.transform.forward*(side*3)+Vector3.up*.2f;cam.transform.rotation=Quaternion.LookRotation(center-cam.transform.position);await Task.Delay(160);
 var rt=RenderTexture.GetTemporary(960,960,24);cam.targetTexture=rt;RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});
 var prev=RenderTexture.active;RenderTexture.active=rt;var pixels=new Texture2D(960,960,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,960,960),0,0);pixels.Apply();File.WriteAllBytes("Logs/PresentationFix27/"+id+"-"+side+".png",pixels.EncodeToPNG());Object.Destroy(pixels);RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
 }
 records.Add(new{id,prefab=m.name,bodyHeight=m.GetComponentsInChildren<SkinnedMeshRenderer>().Select(r=>r.bounds.size.y).Max(),hands=new[]{HumanBodyBones.LeftHand,HumanBodyBones.RightHand}.Select(b=>new{bone=b.ToString(),position=m.transform.InverseTransformPoint(a.GetBoneTransform(b).position).ToString(),scale=a.GetBoneTransform(b).lossyScale.ToString()}).ToArray()});
 }finally{for(int i=0;i<nodes.Length;i++)nodes[i].gameObject.layer=layers[i];a.cullingMode=oldCull;Object.Destroy(lamp);}
 }
 }finally{cam.transform.SetPositionAndRotation(savedPos,savedRot);cam.orthographic=ortho;cam.orthographicSize=size;cam.cullingMask=mask;cam.clearFlags=clear;cam.backgroundColor=background;cam.targetTexture=oldTarget;rig.enabled=true;f.Session.Paused=false;}
 File.WriteAllText("Logs/PresentationFix27/npc-hands-live.json",Newtonsoft.Json.JsonConvert.SerializeObject(records,Newtonsoft.Json.Formatting.Indented));return "Actual live scene NPCs inspected from both sides, no prefab replacement; layers/camera restored";
 }
}