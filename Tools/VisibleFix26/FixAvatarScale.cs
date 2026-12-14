using System;using System.Linq;using UnityEngine;using UnityEditor;
public static class V26FixAvatarScale{
 const string Root="Assets/LocalOnly/Tripo/DerivedRaces26/";
 public static object Pilot()=>Fix("elf_warrior");
 public static object All()=>string.Join("\n",new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage","human_guard"}.Select(Fix));
 static object Fix(string name){
 if(Application.isPlaying)throw new Exception("Stop");
 var path=Root+name+"/"+name+".fbx";var imp=(ModelImporter)AssetImporter.GetAtPath(path);imp.animationType=ModelImporterAnimationType.Generic;imp.avatarSetup=ModelImporterAvatarSetup.NoAvatar;imp.SaveAndReimport();
 var cls=name.Split('_')[1];var src=cls=="warrior"?"WarriorHuman":cls=="mage"?"MageHuman":cls=="monk"?"MonkHuman":"VillagerMan";
 var source=((ModelImporter)AssetImporter.GetAtPath("Assets/LocalOnly/Tripo/"+src+"/"+src+".fbx")).humanDescription;
 // Preserve this model's private unit-scale metadata instead of copying the source importer struct.
 var desc=imp.humanDescription;desc.human=source.human;
 desc.upperArmTwist=source.upperArmTwist;desc.lowerArmTwist=source.lowerArmTwist;desc.upperLegTwist=source.upperLegTwist;desc.lowerLegTwist=source.lowerLegTwist;
 desc.armStretch=source.armStretch;desc.legStretch=source.legStretch;desc.feetSpacing=source.feetSpacing;desc.hasTranslationDoF=source.hasTranslationDoF;
 var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
 desc.skeleton=model.GetComponentsInChildren<Transform>(true).Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
 imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.humanDescription=desc;imp.SaveAndReimport();
 return name+" own importer unit metadata, public source bone mapping retained";
 }
}