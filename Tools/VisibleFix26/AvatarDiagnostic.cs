using System;using System.Linq;using System.Reflection;using UnityEditor;using UnityEngine;using Object=UnityEngine.Object;
public static class V26AvatarDiagnostic{
 public static object Run(){return string.Join("\n",new[]{"Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman.fbx","Assets/LocalOnly/Tripo/DerivedRaces26/elf_warrior/elf_warrior.fbx"}.Select(p=>{
 var i=(ModelImporter)AssetImporter.GetAtPath(p);var d=i.humanDescription;var model=AssetDatabase.LoadAssetAtPath<GameObject>(p);
 return p+" global="+i.globalScale+" file="+i.fileScale+" usefile="+i.useFileScale+" desc="+string.Join(";",typeof(HumanDescription).GetFields(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).Where(f=>!f.FieldType.IsArray).Select(f=>f.Name+"="+f.GetValue(d)))+" bones="+string.Join(";",model.GetComponentsInChildren<Transform>().Take(5).Select(t=>t.name+" wp="+t.position+" lp="+t.localPosition+" r="+t.localEulerAngles+" s="+t.localScale));
 }));}
}