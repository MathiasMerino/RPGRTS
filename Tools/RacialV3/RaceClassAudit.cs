using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3RaceClassAudit{
 const string Pilot="Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab";
 public static object Run(){
 var rows=new System.Collections.Generic.List<object>();int total=0;var issues=new System.Collections.Generic.List<string>();
 foreach(var path in new[]{"dwarf_warrior","dwarf_mage","dwarf_monk","orc_warrior","orc_mage","orc_monk"}.Select(id=>"Assets/LocalOnly/Tripo/RacialV3/RaceClasses/"+id+"/"+id+"_Visual.prefab")){
 var preview=new PreviewRenderUtility();preview.camera.orthographic=true;preview.camera.orthographicSize=1.12f;preview.camera.nearClipPlane=.1f;preview.camera.farClipPlane=20;preview.camera.clearFlags=CameraClearFlags.SolidColor;preview.camera.backgroundColor=new Color(.15f,.17f,.19f);preview.lights[0].intensity=1.5f;preview.lights[0].transform.rotation=Quaternion.Euler(40,210,0);preview.lights[1].intensity=.8f;preview.lights[1].transform.rotation=Quaternion.Euler(20,30,0);preview.ambientColor=new Color(.35f,.35f,.35f);
 try{
 var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));preview.AddSingleGO(go);go.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
 var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();var model=go.GetComponent<CharacterVisualModel>();model.ApplyEquipment(new PrototypeState{Weapon="training-sword",Armour="cloth"});model.SetCombatPresentation(false);
 
 foreach(var state in new[]{"Idle","Walk","Run","Attack"}){
 var actual=state=="Idle"||state=="Walk"||state=="Run"?"Locomotion":state;var speed=state=="Walk"?1.4f:state=="Run"?4.6f:0;a.SetFloat("Speed",speed);a.SetInteger("Locomotion",speed>3?2:speed>0?1:0);a.SetFloat("GaitRate",1);
 if(!d.Profile.HasClip((CharacterMotion)Enum.Parse(typeof(CharacterMotion),state))||!a.HasState(0,Animator.StringToHash(actual)))throw new Exception("Missing state/clip "+state);
 foreach(var time in new[]{.45f}){
 a.Play(actual,0,time);a.Update(.02f);var pts=new System.Collections.Generic.List<Vector3>();
 foreach(var r in go.GetComponentsInChildren<SkinnedMeshRenderer>()){var m=new Mesh();r.BakeMesh(m);pts.AddRange(m.vertices.Select(v=>go.transform.InverseTransformPoint(r.transform.TransformPoint(v))));Object.DestroyImmediate(m);}
 if(pts.Any(v=>!float.IsFinite(v.x)||!float.IsFinite(v.y)||!float.IsFinite(v.z)))throw new Exception("Nonfinite mesh "+path);
 var lo=new Vector3(pts.Min(v=>v.x),pts.Min(v=>v.y),pts.Min(v=>v.z));var hi=new Vector3(pts.Max(v=>v.x),pts.Max(v=>v.y),pts.Max(v=>v.z));var size=hi-lo;
 if(size.magnitude>5||size.y>3.2f)throw new Exception("Exploded mesh "+state+size);
 if((state=="Idle"||state=="Walk"||state=="Run")&&(lo.y<-.12f||size.y<go.GetComponent<RacialVisualIdentity>().HeightMeters*.65f||size.y>go.GetComponent<RacialVisualIdentity>().HeightMeters+.18f))issues.Add(path+" Scale/ground "+state+" "+lo+" "+size);
 var clips=a.GetCurrentAnimatorClipInfo(0);rows.Add(new{model=go.name,state,time,min=lo.ToString(),size=size.ToString(),humanScale=a.humanScale,clips=clips.Select(c=>new{c.clip.name,c.weight}).ToArray()});total++;
 if(time==.45f){
 var frozen=new System.Collections.Generic.List<GameObject>();var bakedMeshes=new System.Collections.Generic.List<Mesh>();var rendered=go.GetComponentsInChildren<SkinnedMeshRenderer>();foreach(var skin in rendered){var mesh=new Mesh();skin.BakeMesh(mesh);var node=new GameObject("Actual Animator pose snapshot");node.transform.SetParent(skin.transform,false);node.AddComponent<MeshFilter>().sharedMesh=mesh;node.AddComponent<MeshRenderer>().sharedMaterials=skin.sharedMaterials;skin.enabled=false;frozen.Add(node);bakedMeshes.Add(mesh);} var delta=state=="Walk"||state=="Run"||state=="Defeat"?new Vector3(4,.08f,0):new Vector3(0,.08f,4);var center=new Vector3(0,.96f,0);preview.camera.transform.SetPositionAndRotation(center+delta,Quaternion.LookRotation(-delta));preview.BeginStaticPreview(new Rect(0,0,1024,1024));preview.Render(true);var image=preview.EndStaticPreview();File.WriteAllBytes("../LocalProduction/RacialV3/References/"+(Path.GetFileNameWithoutExtension(path).Replace("_Visual","")+"-")+state+".png",image.EncodeToPNG());Object.DestroyImmediate(image);foreach(var node in frozen)Object.DestroyImmediate(node);foreach(var mesh in bakedMeshes)Object.DestroyImmediate(mesh);foreach(var skin in rendered)skin.enabled=true;
 }
 }
 }
 }finally{preview.Cleanup();}
 }
 File.WriteAllText("../LocalProduction/RacialV3/race-class-audit.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));File.WriteAllText("../LocalProduction/RacialV3/race-class-summary.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{sampleCount=total,passed=issues.Count==0,issues}));return new{sampleCount=total,passed=issues.Count==0,issues};
 }
}