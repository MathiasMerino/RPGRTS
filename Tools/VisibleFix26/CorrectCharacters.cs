using System;using System.Linq;using UnityEditor;using UnityEngine;using Object=UnityEngine.Object;
public static class V26CorrectCharacters{
 const string Root="Assets/LocalOnly/Tripo/DerivedRaces26/";
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Stop Play first");
 foreach(var fix in new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage"}){string path=Root+fix+"/"+fix+".fbx";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
 var imp=(ModelImporter)AssetImporter.GetAtPath(path);imp.animationType=ModelImporterAnimationType.Generic;imp.avatarSetup=ModelImporterAvatarSetup.NoAvatar;imp.SaveAndReimport();
 var source=(ModelImporter)AssetImporter.GetAtPath("Assets/LocalOnly/Tripo/"+(fix.EndsWith("monk")?"MonkHuman":fix.EndsWith("mage")?"MageHuman":"WarriorHuman")+"/"+(fix.EndsWith("monk")?"MonkHuman":fix.EndsWith("mage")?"MageHuman":"WarriorHuman")+".fbx");
 var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var desc=imp.humanDescription;desc.human=source.humanDescription.human;
 desc.skeleton=model.GetComponentsInChildren<Transform>(true).Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
 imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.humanDescription=desc;imp.SaveAndReimport();}
 foreach(var name in new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage","human_guard"}){
 var p=Root+name+"/"+name+"_Visual.prefab";var go=PrefabUtility.LoadPrefabContents(p);
 try{var a=go.GetComponentInChildren<Animator>(true);a.transform.localRotation=Quaternion.Euler(0,180,0);PrefabUtility.RecordPrefabInstancePropertyModifications(a.transform);
 if(!a.avatar.isValid||!a.avatar.isHuman)throw new Exception(name+" bad avatar");
 PrefabUtility.SaveAsPrefabAsset(go,p);
 }finally{PrefabUtility.UnloadPrefabContents(go);}
 }return "Rebuilt corrected elf monk Humanoid rest skeleton; seven animator bodies face front (180)";
 }
}