using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Aethernia.Editor.Characters;using Object=UnityEngine.Object;
public static class MasterV5ImportElfMage{
const string Folder="Assets/LocalOnly/Tripo/MasterV5/ElfMage";const string PathFbx=Folder+"/ElfMage_MasterV5.fbx";
static string Clean(string s)=>new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant().Replace("little","pinky");
static void Texture(string file,bool srgb,bool normal){var i=(TextureImporter)AssetImporter.GetAtPath(Folder+"/"+file);i.sRGBTexture=srgb;i.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;i.maxTextureSize=2048;i.mipmapEnabled=true;i.SaveAndReimport();}
public static object Run(){
if(Application.isPlaying)throw new Exception("Edit only");if(File.Exists(Folder+"/ElfMage_Candidate.prefab"))throw new Exception("Candidate already exists");
AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
Texture("BaseColor.jpg",true,false);Texture("Normal.jpg",false,true);Texture("MetallicSmoothness.png",false,false);
var imp=(ModelImporter)AssetImporter.GetAtPath(PathFbx);imp.importAnimation=false;imp.materialImportMode=ModelImporterMaterialImportMode.None;imp.animationType=ModelImporterAnimationType.Generic;imp.optimizeGameObjects=false;imp.bakeAxisConversion=true;imp.isReadable=true;imp.SaveAndReimport();
var model=AssetDatabase.LoadAssetAtPath<GameObject>(PathFbx);var bones=model.GetComponentsInChildren<Transform>(true);var desc=imp.humanDescription;
desc.human=HumanTrait.BoneName.Select(name=>new{name,bone=bones.FirstOrDefault(t=>Clean(t.name)==Clean(name))}).Where(x=>x.bone!=null).Select(x=>new HumanBone{humanName=x.name,boneName=x.bone.name,limit=new HumanLimit{useDefaultValues=true}}).ToArray();
desc.skeleton=bones.Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.humanDescription=desc;imp.SaveAndReimport();
model=AssetDatabase.LoadAssetAtPath<GameObject>(PathFbx);var preview=Object.Instantiate(model);var anim=preview.GetComponentInChildren<Animator>();if(anim?.avatar==null||!anim.avatar.isHuman||!anim.avatar.isValid)throw new Exception("Invalid Humanoid");
var bounds=HumanoidImportPipeline.MeasureSkinnedBounds(preview);var foot=anim.GetBoneTransform(HumanBodyBones.LeftToes).position-anim.GetBoneTransform(HumanBodyBones.LeftFoot).position;float yaw=0;Object.DestroyImmediate(preview);
if(bounds.size.y<1.75f||bounds.size.y>1.95f)throw new Exception("Height outside elf contract: "+bounds.size.y);
var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="ElfMage_MasterV5_PBR"};mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/BaseColor.jpg"));mat.SetColor("_BaseColor",Color.white);mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/Normal.jpg"));mat.EnableKeyword("_NORMALMAP");mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/MetallicSmoothness.png"));mat.EnableKeyword("_METALLICSPECGLOSSMAP");mat.SetFloat("_Smoothness",.72f);mat.SetFloat("_BumpScale",.7f);AssetDatabase.CreateAsset(mat,Folder+"/ElfMage_PBR.mat");
var cat=AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>("Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset");var profile=cat.Find("mage","human").GetComponent<HumanoidAnimationDriver>().Profile;
var prefab=HumanoidImportPipeline.CreateCandidate(model,profile,mat,Folder+"/ElfMage_Candidate.prefab",yaw);
var go=PrefabUtility.LoadPrefabContents(Folder+"/ElfMage_Candidate.prefab");try{var id=go.AddComponent<RacialVisualIdentity>();id.RaceId="elf";id.ClassId="mage";id.HeightMeters=bounds.size.y;PrefabUtility.SaveAsPrefabAsset(go,Folder+"/ElfMage_Candidate.prefab");}finally{PrefabUtility.UnloadPrefabContents(go);}
imp=(ModelImporter)AssetImporter.GetAtPath(PathFbx);imp.isReadable=false;imp.SaveAndReimport();AssetDatabase.SetLabels(prefab,new[]{"MASTER_V5","QA_CANDIDATE"});AssetDatabase.SaveAssets();
var report=new{prefab=AssetDatabase.GetAssetPath(prefab),height=bounds.size.y,yaw,humanBones=desc.human.Length,triangles=model.GetComponentsInChildren<SkinnedMeshRenderer>().Sum(s=>(int)s.sharedMesh.GetIndexCount(0)/3),replaced=false};File.WriteAllText("Logs/MasterV5/elf-mage-import.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));return report;}}
