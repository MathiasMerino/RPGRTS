using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26ScaleCheck{
 static Bounds B(GameObject g){var b=new Bounds();bool first=true;foreach(var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()){var m=new Mesh();r.BakeMesh(m);foreach(var v in m.vertices){var p=g.transform.InverseTransformPoint(r.transform.TransformPoint(v));if(first){b=new Bounds(p,Vector3.zero);first=false;}else b.Encapsulate(p);}Object.DestroyImmediate(m);}return b;}
 public static object Run(){
 var names=new[]{"WarriorHuman","MonkHuman","elf_warrior","elf_monk","dwarf_warrior","human_guard"};var lines=new System.Collections.Generic.List<string>();
 foreach(var n in names){var p="Assets/LocalOnly/Tripo/"+(n.Contains("_")?"DerivedRaces26/":"")+n+"/"+n+"_Visual.prefab";var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(p));
 try{var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=go.GetComponentInChildren<Animator>();var before=B(go);var transforms=string.Join(";",go.GetComponentsInChildren<Transform>().Take(5).Select(t=>t.name+" pos="+t.localPosition+" scale="+t.localScale));a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();a.Update(0);a.Play("Locomotion",0,.2f);a.Update(0);var after=B(go);
 lines.Add(n+" pre="+before+" post="+after+" humanScale="+a.humanScale+" rootScale="+a.transform.localScale+" hips="+a.GetBoneTransform(HumanBodyBones.Hips).position+" head="+a.GetBoneTransform(HumanBodyBones.Head).position+" hier="+transforms);
 }finally{Object.DestroyImmediate(go);}
 }File.WriteAllLines("Logs/VisibleFix26/scale-diagnostic.txt",lines);return string.Join("\n",lines);
 }
}