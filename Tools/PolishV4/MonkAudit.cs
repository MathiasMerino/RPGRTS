using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V4MonkAudit{
 const string Pilot="Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab";
 public static object Run(){
 var rows=new System.Collections.Generic.List<object>();int total=0;
 foreach(var path in new[]{"Assets/LocalOnly/Tripo/RacialV3/ElfClasses/ELF_monk_Visual.prefab","Assets/LocalOnly/Tripo/PolishV4/ElfMonk/ElfMonk_V4_Visual.prefab"}){
 var preview=new PreviewRenderUtility();preview.camera.orthographic=true;preview.camera.orthographicSize=1.12f;preview.camera.nearClipPlane=.1f;preview.camera.farClipPlane=20;preview.camera.clearFlags=CameraClearFlags.SolidColor;preview.camera.backgroundColor=new Color(.15f,.17f,.19f);preview.lights[0].intensity=1.5f;preview.lights[0].transform.rotation=Quaternion.Euler(40,210,0);preview.lights[1].intensity=.8f;preview.lights[1].transform.rotation=Quaternion.Euler(20,30,0);preview.ambientColor=new Color(.35f,.35f,.35f);
 try{
 var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));preview.AddSingleGO(go);go.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
 var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();var model=go.GetComponent<CharacterVisualModel>();model.ApplyEquipment(new PrototypeState{Weapon="training-sword",Armour="cloth"});model.SetCombatPresentation(false);
 foreach(var t in go.GetComponentsInChildren<Transform>(true))if(t.name.ToLowerInvariant().Contains("shield"))t.gameObject.SetActive(false);
 foreach(var state in new[]{"Idle","Walk","Run","Attack","Hit"}){
 int layer=a.layerCount>1&&(state=="Attack"||state=="Hit")?1:0; if(a.layerCount>1){a.Play("Base locomotion",1,0);a.Play("Locomotion",0,0);} var actual=state=="Idle"||state=="Walk"||state=="Run"?"Locomotion":state;var speed=state=="Walk"?1.4f:state=="Run"?4.6f:0;a.SetFloat("Speed",speed);a.SetInteger("Locomotion",speed>3?2:speed>0?1:0);a.SetFloat("GaitRate",1);
 if(!d.Profile.HasClip((CharacterMotion)Enum.Parse(typeof(CharacterMotion),state))||!a.HasState(layer,Animator.StringToHash(actual)))throw new Exception("Missing state/clip "+state);
 foreach(var time in new[]{.15f,.45f,.75f}){
 a.Play(actual,layer,time);a.Update(.02f);var pts=new System.Collections.Generic.List<Vector3>();
 foreach(var r in go.GetComponentsInChildren<SkinnedMeshRenderer>()){var m=new Mesh();r.BakeMesh(m);pts.AddRange(m.vertices.Select(v=>go.transform.InverseTransformPoint(r.transform.TransformPoint(v))));Object.DestroyImmediate(m);}
 if(pts.Any(v=>!float.IsFinite(v.x)||!float.IsFinite(v.y)||!float.IsFinite(v.z)))throw new Exception("Nonfinite mesh "+path);
 var lo=new Vector3(pts.Min(v=>v.x),pts.Min(v=>v.y),pts.Min(v=>v.z));var hi=new Vector3(pts.Max(v=>v.x),pts.Max(v=>v.y),pts.Max(v=>v.z));var size=hi-lo;
 if(size.magnitude>5||size.y>3.2f)throw new Exception("Exploded mesh "+state+size);
 if((state=="Idle"||state=="Walk"||state=="Run")&&(lo.y<-.12f||size.y<(state=="Run"?1.25f:1.60f)||size.y>2.1f))throw new Exception("Scale/ground "+state+" "+lo+" "+size);
 var clips=a.GetCurrentAnimatorClipInfo(layer);rows.Add(new{model=go.name,state,time,min=lo.ToString(),size=size.ToString(),humanScale=a.humanScale,clips=clips.Select(c=>new{c.clip.name,c.weight}).ToArray()});total++;
 if(time==.45f){
 var frozen=new System.Collections.Generic.List<GameObject>();var bakedMeshes=new System.Collections.Generic.List<Mesh>();var rendered=go.GetComponentsInChildren<SkinnedMeshRenderer>();foreach(var skin in rendered){var mesh=new Mesh();skin.BakeMesh(mesh);var node=new GameObject("Actual Animator pose snapshot");node.transform.SetParent(skin.transform,false);node.AddComponent<MeshFilter>().sharedMesh=mesh;node.AddComponent<MeshRenderer>().sharedMaterials=skin.sharedMaterials;skin.enabled=false;frozen.Add(node);bakedMeshes.Add(mesh);} var delta=state=="Walk"||state=="Run"||state=="Defeat"?new Vector3(4,.08f,0):new Vector3(0,.08f,4);var center=new Vector3(0,.96f,0);preview.camera.transform.SetPositionAndRotation(center+delta,Quaternion.LookRotation(-delta));preview.BeginStaticPreview(new Rect(0,0,1024,1024));preview.Render(true);var image=preview.EndStaticPreview();File.WriteAllBytes("Logs/PolishV4/"+(Path.GetFileNameWithoutExtension(path).Replace("_Visual","")+"-")+state+".png",image.EncodeToPNG());Object.DestroyImmediate(image);foreach(var node in frozen)Object.DestroyImmediate(node);foreach(var mesh in bakedMeshes)Object.DestroyImmediate(mesh);foreach(var skin in rendered)skin.enabled=true;
 }
 }
 }
 }finally{preview.Cleanup();}
 }
 File.WriteAllText("Logs/PolishV4/monk-poses.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return "PASS "+total+" animated baked-mesh samples: original and candidate, five motions, three samples each; bounded finite skinning/scale/feet";
 }
}