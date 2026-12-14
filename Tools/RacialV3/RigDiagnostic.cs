using System;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3RigDiagnostic{
 public static object Run(){var rows=new System.Collections.Generic.List<object>();foreach(var path in new[]{"Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman.fbx","Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior/ELF_Warrior.fbx"}){
 var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));try{var a=go.GetComponentInChildren<Animator>();a.enabled=false;
 var bones=new[]{HumanBodyBones.Hips,HumanBodyBones.Head,HumanBodyBones.LeftUpperArm,HumanBodyBones.RightUpperArm,HumanBodyBones.LeftHand,HumanBodyBones.RightHand,HumanBodyBones.LeftFoot,HumanBodyBones.LeftToes}.Select(b=>new{bone=b.ToString(),position=a.GetBoneTransform(b).position.ToString(),rot=a.GetBoneTransform(b).rotation.eulerAngles.ToString()}).ToArray();
 rows.Add(new{path,humanScale=a.humanScale,bones,root=go.transform.localEulerAngles.ToString(),children=go.GetComponentsInChildren<Transform>().Take(4).Select(t=>new{t.name,scale=t.localScale.ToString(),rotation=t.localEulerAngles.ToString()}).ToArray()});}finally{Object.DestroyImmediate(go);}}
 return rows;}
}