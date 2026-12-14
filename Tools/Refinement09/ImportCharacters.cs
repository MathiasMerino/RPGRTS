using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class Refine09ImportCharacters{
 const string D="Assets/LocalOnly/Tripo/Refinement09/Characters/";
 static string Norm(string s)=>new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant().Replace("little","pinky");
 static Transform Socket(Transform parent,string name,Vector3 position,Quaternion rotation){var t=new GameObject(name).transform;t.SetParent(parent,false);t.SetPositionAndRotation(position,rotation);return t;}
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Edit only");AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);var rows=new List<object>();
 foreach(var name in new[]{"ELF_Warrior","ELF_Mage","ELF_Monk"}){
 var folder=D+name;var path=folder+"/"+name+"_Humanoid_Forward.fbx";var dest=folder+"/"+name+"_Playable.prefab";if(!File.Exists(path)||File.Exists(dest))continue;
 string cls=name.Split('_')[1].ToLowerInvariant(),race="elf";float height=1.88f;

 foreach(var file in new[]{"BaseColor","Normal","MetallicSmoothness","AO"}){
 var ti=(TextureImporter)AssetImporter.GetAtPath(folder+"/Textures/"+file+".png");if(ti==null)throw new Exception("Missing texture "+file);
 ti.textureType=file=="Normal"?TextureImporterType.NormalMap:TextureImporterType.Default;ti.sRGBTexture=file=="BaseColor";ti.mipmapEnabled=true;ti.isReadable=false;ti.maxTextureSize=file=="AO"?2048:4096;ti.textureCompression=TextureImporterCompression.CompressedHQ;ti.crunchedCompression=false;
 var setting=ti.GetPlatformTextureSettings("Standalone");setting.name="Standalone";setting.overridden=true;setting.maxTextureSize=ti.maxTextureSize;setting.format=file=="Normal"?TextureImporterFormat.BC5:TextureImporterFormat.BC7;setting.compressionQuality=100;ti.SetPlatformTextureSettings(setting);ti.SaveAndReimport();
 }
 var imp=(ModelImporter)AssetImporter.GetAtPath(path);imp.materialImportMode=ModelImporterMaterialImportMode.None;imp.animationType=ModelImporterAnimationType.Generic;imp.importAnimation=false;imp.bakeAxisConversion=true;imp.optimizeGameObjects=false;imp.isReadable=true;imp.importNormals=ModelImporterNormals.Import;imp.importTangents=ModelImporterTangents.CalculateMikk;imp.SaveAndReimport();
 var fbx=AssetDatabase.LoadAssetAtPath<GameObject>(path);var bones=fbx.GetComponentsInChildren<Transform>(true);var desc=imp.humanDescription;
 desc.human=HumanTrait.BoneName.Select(n=>new{n,b=bones.FirstOrDefault(t=>Norm(t.name)==Norm(n))}).Where(x=>x.b!=null).Select(x=>new HumanBone{humanName=x.n,boneName=x.b.name,limit=new HumanLimit{useDefaultValues=true}}).ToArray();
 desc.skeleton=bones.Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();desc.armStretch=0;desc.legStretch=0;imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.humanDescription=desc;imp.SaveAndReimport();fbx=AssetDatabase.LoadAssetAtPath<GameObject>(path);
 var matPath=folder+"/"+name+"_PBR.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
 if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+"_PBR"};mat.SetColor("_BaseColor",Color.white);mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Textures/BaseColor.png"));mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Textures/Normal.png"));mat.EnableKeyword("_NORMALMAP");mat.SetFloat("_BumpScale",1);mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Textures/MetallicSmoothness.png"));mat.EnableKeyword("_METALLICSPECGLOSSMAP");mat.SetFloat("_Smoothness",.65f);mat.SetFloat("_Cull",0);mat.SetTexture("_OcclusionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Textures/AO.png"));mat.EnableKeyword("_OCCLUSIONMAP");mat.SetFloat("_OcclusionStrength",.35f);AssetDatabase.CreateAsset(mat,matPath);}
 var root=new GameObject(name+"_Playable");try{
 var facing=new GameObject("ModelFacing - isolated from clip root").transform;facing.SetParent(root.transform,false);facing.localRotation=Quaternion.Euler(0,180,0);var body=(GameObject)PrefabUtility.InstantiatePrefab(fbx,facing);var a=body.GetComponentInChildren<Animator>();if(a==null||!a.avatar.isValid||!a.avatar.isHuman)throw new Exception(name+" invalid Avatar");
 foreach(var r in body.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(_=>mat).ToArray();
 var profile=AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(cls=="warrior"?"Assets/LocalOnly/Tripo/MasterV8/OrcWarrior/Animation/OrcWarrior.asset":"Assets/LocalOnly/Tripo/MasterV8/SharedAnimations/"+cls+".asset");
 var rig=root.AddComponent<HumanoidVisualRig>();rig.Configure(a);var d=root.AddComponent<HumanoidAnimationDriver>();d.Configure(rig,profile);d.enabled=false;a.enabled=true;a.Rebind();a.Play("Locomotion",0,0);a.Update(.02f);
 var model=root.AddComponent<CharacterVisualModel>();model.Configure(null,null);var list=new List<EquipmentVisualBinding>();var hand=a.GetBoneTransform(HumanBodyBones.RightHand);var finger=a.GetBoneTransform(HumanBodyBones.RightMiddleProximal);var at=Vector3.Lerp(hand.position,finger.position,.60f);
 if(cls=="warrior"){
 var socket=Socket(hand,"Socket_RightHand",at,Quaternion.Euler(0,180,0));model.ConfigureAnchor(socket);var sword=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/PolishV5/Weapons/Aethernia_Sword_V5.prefab"),socket);sword.transform.localScale=Vector3.one*(height/1.98f*1.1f);
 var fore=a.GetBoneTransform(HumanBodyBones.LeftLowerArm);var left=a.GetBoneTransform(HumanBodyBones.LeftHand);var mount=Socket(fore,"Socket_LeftShield",Vector3.Lerp(fore.position,left.position,.65f)+Vector3.back*.07f,Quaternion.Euler(0,180,0));var shield=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/PolishV5/Weapons/Aethernia_Shield_V5.prefab"),mount);shield.transform.localScale=Vector3.one*(height/1.98f*1.1f);
 list.Add(new EquipmentVisualBinding{ItemId="training-sword",Source=EquipmentStateSource.Weapon,Slot=VisualEquipmentSlot.Weapon,Visual=sword});list.Add(new EquipmentVisualBinding{ItemId="frontier-shield",Source=EquipmentStateSource.Offhand,Slot=VisualEquipmentSlot.Accessory,Visual=shield});root.AddComponent<HumanoidEquipmentGrip>().Configure(a,model,true);
 }else if(cls=="mage"){
 var socket=Socket(hand,"Socket_Staff",at,Quaternion.identity);model.ConfigureAnchor(socket);var staff=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/PolishV5/Weapons/Staff_NativeCrystal_V5.prefab"),socket);staff.transform.localScale=Vector3.one*(height/1.86f*.94f);
 foreach(var item in new[]{"training-sword","runic-focus"})list.Add(new EquipmentVisualBinding{ItemId=item,Source=EquipmentStateSource.Weapon,Slot=VisualEquipmentSlot.Staff,Visual=staff});root.AddComponent<HumanoidEquipmentGrip>().Configure(a,model,false);root.AddComponent<HumanoidStaffGrip>().Configure(a,model,socket);
 }
 model.ConfigureBindings(list.ToArray());model.ConfigureContextualEquipment(true);model.ApplyEquipment(new PrototypeState{Weapon=cls=="monk"?"novice-wraps":cls=="mage"?"apprentice-staff":"training-sword",Armour="cloth"});model.SetCombatPresentation(false);
 foreach(var b in new[]{HumanBodyBones.Chest,HumanBodyBones.Hips}){var t=new GameObject(b==HumanBodyBones.Chest?"Socket_Back":"Socket_Hip").transform;t.SetParent(a.GetBoneTransform(b),false);}
 var id=root.AddComponent<RacialVisualIdentity>();id.RaceId=race;id.ClassId=cls;id.HeightMeters=height;id.PreserveNativeScale=true;id.DerivedFromExisting=false;id.ProvisionalFallback=false;d.enabled=true;
 if(!CharacterVisualContract.CanUse(root,true,out var why,true))throw new Exception(name+": "+why);var prefab=PrefabUtility.SaveAsPrefabAsset(root,dest);AssetDatabase.SetLabels(prefab,new[]{"REFINEMENT09","QA_CANDIDATE"});
 rows.Add(new{name,prefab=dest,humanBones=desc.human.Length,height,triangles=body.GetComponentsInChildren<SkinnedMeshRenderer>().Sum(s=>(int)s.sharedMesh.GetIndexCount(0)/3),published=false});
 }finally{Object.DestroyImmediate(root);}
 }
 AssetDatabase.SaveAssets();File.WriteAllText("Logs/Refinement09/import-latest.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return rows;
 }}