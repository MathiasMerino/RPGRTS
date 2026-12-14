using System;using System.Linq;using System.Reflection;using UnityEditor;using UnityEngine;using Object=UnityEngine.Object;
public static class RV3RepairPose{
 public static object Run(){
 const string path="Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior.fbx";
 var importer=(ModelImporter)AssetImporter.GetAtPath(path);var desc=importer.humanDescription;
 var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
 try{
 var type=typeof(ModelImporter).Assembly.GetType("UnityEditor.AvatarSetupTool",true);var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
 var wrapper=type.GetNestedType("BoneWrapper",BindingFlags.Public|BindingFlags.NonPublic);var bones=Array.CreateInstance(wrapper,HumanTrait.BoneCount);var transforms=go.GetComponentsInChildren<Transform>(true);
 for(int i=0;i<HumanTrait.BoneCount;i++){var name=HumanTrait.BoneName[i];var map=desc.human.FirstOrDefault(b=>b.humanName==name);var bone=transforms.FirstOrDefault(t=>t.name==map.boneName);bones.SetValue(Activator.CreateInstance(wrapper,new object[]{name,bone}),i);}
 type.GetMethod("SampleBindPose",flags).Invoke(null,new object[]{go});type.GetMethod("MakePoseValid",flags).Invoke(null,new object[]{bones});
 desc.skeleton=transforms.Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();importer.humanDescription=desc;importer.SaveAndReimport();return "Applied Unity Enforce T-Pose equivalent to pilot importer only; original humanoids untouched";
 }finally{Object.DestroyImmediate(go);}
 }
}