using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26AnimationCheck{
 public static async Task<object> Run(){
 var list=new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage","human_guard"};
 int samples=0;foreach(var n in list){
 var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/DerivedRaces26/"+n+"/"+n+"_Visual.prefab");var go=Object.Instantiate(p);go.transform.position=new Vector3(0,100,0);
 try{var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();a.Update(0);
 foreach(var state in new[]{"Idle","Walk","Run","Attack","Defend","Hit","Defeat"}){
 var actual=state=="Idle"||state=="Walk"||state=="Run"?"Locomotion":state;int gait=state=="Walk"?1:state=="Run"?2:0;a.SetInteger("Locomotion",gait);a.SetFloat("Speed",gait==2?4.6f:gait==1?1.4f:0);a.SetFloat("GaitRate",1);
 if(!a.HasState(0,Animator.StringToHash(actual)))throw new Exception(n+" state missing "+state);
 foreach(float time in new[]{.1f,.45f,.8f}){
 a.Play(actual,0,time);a.Update(0);
 var b=new Bounds();bool first=true;foreach(var r in go.GetComponentsInChildren<SkinnedMeshRenderer>()){
 var mesh=new Mesh();r.BakeMesh(mesh);foreach(var v in mesh.vertices){var q=go.transform.InverseTransformPoint(r.transform.TransformPoint(v));if(float.IsNaN(q.x)||float.IsNaN(q.y)||float.IsNaN(q.z))throw new Exception(n+" NaN");
 if(first){b=new Bounds(q,Vector3.zero);first=false;}else b.Encapsulate(q);}Object.Destroy(mesh);
 }
 var expected=go.GetComponent<RacialVisualIdentity>().HeightMeters; if(state=="Idle" && (b.size.y<expected*.9f || b.size.y>expected*1.12f || b.min.y < -.10f))throw new Exception(n+" runtime scale/ground mismatch "+b+" expected="+expected);
 if(b.size.magnitude>4.9f||b.size.y>3.2f)throw new Exception(n+" exploded "+state+" "+b);
 File.AppendAllText("Logs/VisibleFix26/animation-bounds.txt",$"PASS {n} {state} t={time} size={b.size}\n");samples++;
 }
 } }finally{Object.Destroy(go);}await Task.Delay(20);
 }return "PASS "+samples+" Humanoid animated mesh samples (seven models x seven motions x three times), finite vertices and bounded deformation";
 }
}