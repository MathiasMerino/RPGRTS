using System;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor;using Aethernia;using Aethernia.Editor.Characters;using Object=UnityEngine.Object;
public static class RV3NativeImport{
 public const string Root="Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior";
 public const string Prefab=Root+"/ELF_Warrior_Native_Visual.prefab";
 static string Norm(string s)=>s.Replace("_","").Replace(" ","").Replace("Little","Pinky").ToLowerInvariant();
 public static object Run(){
 if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Clean stopped Editor required");
 if(File.Exists(Prefab))throw new Exception("Already authored, inspect instead");
 AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
 var path=Root+"/ELF_Warrior_Native.fbx";var imp=(ModelImporter)AssetImporter.GetAtPath(path);HumanoidImportPipeline.ConfigureFbx(imp,ModelImporterAnimationType.Generic);imp.globalScale=1.8888521f;imp.importAnimation=false;imp.isReadable=false;imp.avatarSetup=ModelImporterAvatarSetup.NoAvatar;imp.SaveAndReimport();
 var imported=AssetDatabase.LoadAssetAtPath<GameObject>(path);var transforms=imported.GetComponentsInChildren<Transform>(true);
 var desc=imp.humanDescription;desc.human=HumanTrait.BoneName.Select(name=>new{name,bone=transforms.FirstOrDefault(t=>Norm(t.name)==Norm(name))}).Where(x=>x.bone!=null).Select(x=>new HumanBone{humanName=x.name,boneName=x.bone.name,limit=new HumanLimit{useDefaultValues=true}}).ToArray();
 desc.skeleton=transforms.Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();desc.armStretch=0;desc.legStretch=0;desc.feetSpacing=0;
 imp.humanDescription=desc;imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.SaveAndReimport();
 var fbx=AssetDatabase.LoadAssetAtPath<GameObject>(path);var avatar=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault(a=>a.isHuman&&a.isValid);if(avatar==null)throw new Exception("Humanoid invalid");
 var t=typeof(TripoWarriorPipeline);var flags=BindingFlags.NonPublic|BindingFlags.Static;
 foreach(var name in new[]{"BaseColor","Normal","Metallic","Roughness"})t.GetMethod("ConfigureTexture",flags).Invoke(null,new object[]{Root+"/Textures/"+name+".jpg",name=="BaseColor",name=="Normal",name=="BaseColor"?4096:2048});
 var mask=Root+"/Textures/MetallicSmoothness.png";var matPath=Root+"/ELF_Warrior_URP.mat";t.GetMethod("BuildMask",flags).Invoke(null,new object[]{Root,mask});var mat=(Material)t.GetMethod("BuildMaterial",flags).Invoke(null,new object[]{Root,matPath,mask});
 var profile=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman_Visual.prefab").GetComponent<HumanoidAnimationDriver>().Profile;
 var prefab=HumanoidImportPipeline.CreateCandidate(fbx,profile,mat,Prefab,180);
 var go=PrefabUtility.LoadPrefabContents(Prefab);
 try{
 var identity=go.AddComponent<RacialVisualIdentity>();identity.RaceId="elf";identity.ClassId="warrior";identity.HeightMeters=1.88f;identity.DerivedFromExisting=false;identity.PreserveNativeScale=true;identity.ProvisionalFallback=false;
 var model=go.GetComponent<CharacterVisualModel>();model.ConfigureContextualEquipment(true);
 var animator=go.GetComponent<HumanoidVisualRig>().Animator;
 var args=new object[]{animator,true,null,null,null};var hand=(Transform)t.GetMethod("HandFrame",flags).Invoke(null,args);var fingers=(Vector3)args[2];var palm=(Vector3)args[3];var thumb=(Vector3)args[4];
 var socket=model.WeaponAnchor;socket.name="Socket_RightHand";socket.SetPositionAndRotation(hand.position+fingers*.085f+palm*.03f,Quaternion.LookRotation(thumb,fingers));
 var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/PresentationFix27/Warrior_Clean_Base.prefab").GetComponent<CharacterVisualModel>();var so=new SerializedObject(source);var bs=so.FindProperty("bindings");GameObject swordSource=null;
 for(int i=0;i<bs.arraySize;i++){var b=bs.GetArrayElementAtIndex(i);if(b.FindPropertyRelative("ItemId").stringValue=="training-sword")swordSource=(GameObject)b.FindPropertyRelative("Visual").objectReferenceValue;}
 if(swordSource==null)throw new Exception("Existing weapon missing");var sword=Object.Instantiate(swordSource);sword.name="Training sword - existing shared asset";sword.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
 var pieces=sword.GetComponentsInChildren<Renderer>(true);var bounds=pieces[0].bounds;foreach(var r in pieces)bounds.Encapsulate(r.bounds);var axis=bounds.size.x>bounds.size.y?(bounds.size.x>bounds.size.z?Vector3.right:Vector3.forward):(bounds.size.y>bounds.size.z?Vector3.up:Vector3.forward);var grip=(pieces.FirstOrDefault(r=>r.name.Contains("Leather"))??pieces[0]).bounds.center;if(Vector3.Dot(bounds.center-grip,axis)<0)axis=-axis;
 sword.transform.SetParent(socket,false);sword.transform.localRotation=Quaternion.FromToRotation(axis,Vector3.forward);sword.transform.localPosition=-(sword.transform.localRotation*grip);sword.SetActive(false);
 model.ConfigureBindings(new[]{new EquipmentVisualBinding{Slot=VisualEquipmentSlot.Weapon,Source=EquipmentStateSource.Weapon,ItemId="training-sword",Visual=sword}});
 foreach(var bone in new[]{HumanBodyBones.Head,HumanBodyBones.Chest,HumanBodyBones.Hips}){var marker=new GameObject("Socket_"+(bone==HumanBodyBones.Chest?"Back":bone==HumanBodyBones.Hips?"Hip":"Head"));marker.transform.SetParent(animator.GetBoneTransform(bone),false);}
 if(!CharacterVisualContract.CanUse(go,true,out var why,true))throw new Exception(why);
 PrefabUtility.SaveAsPrefabAsset(go,Prefab);
 }finally{PrefabUtility.UnloadPrefabContents(go);}
 AssetDatabase.SaveAssets();return new{prefab=Prefab,human=avatar.isHuman,valid=avatar.isValid,mappedBones=desc.human.Length,profile=AssetDatabase.GetAssetPath(profile),mainUntouched=true};
 }
}