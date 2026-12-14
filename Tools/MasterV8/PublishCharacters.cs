using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class MasterV8PublishCharacters{
 const string P="Assets/LocalOnly/Tripo/MasterV8/OrcWarrior/OrcWarrior_Playable.prefab";
 const string R="Assets/LocalOnly/Tripo/MasterV8/Resources/AetherniaMasterV8/Portraits";
 static Texture2D Render(GameObject prefab,bool head){var p=new PreviewRenderUtility();try{
 var go=Object.Instantiate(prefab);p.AddSingleGO(go);var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=true;a.Rebind();a.Update(0);a.enabled=false;d.Profile.Idle.SampleAnimation(a.gameObject,.3f);
 foreach(var s in go.GetComponentsInChildren<SkinnedMeshRenderer>()){var m=new Mesh();s.BakeMesh(m,false);var frozen=new GameObject("Actual Humanoid portrait pose");frozen.transform.SetParent(s.transform,false);frozen.AddComponent<MeshFilter>().sharedMesh=m;frozen.AddComponent<MeshRenderer>().sharedMaterials=s.sharedMaterials;s.enabled=false;}
 var c=p.camera;c.orthographic=true;c.orthographicSize=head?.32f:1.16f;c.nearClipPlane=.01f;c.farClipPlane=30;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.025f,.035f,.04f,0);
 var at=head?a.GetBoneTransform(HumanBodyBones.Head).position:new Vector3(0,.99f,0);var offset=new Vector3(head?1:2,head?.12f:.3f,5);c.transform.SetPositionAndRotation(at+offset,Quaternion.LookRotation(-offset));p.lights[0].intensity=1.35f;p.lights[0].color=new Color(1,.96f,.9f);p.lights[0].transform.rotation=Quaternion.Euler(35,215,0);p.lights[1].intensity=.65f;p.lights[1].color=new Color(.8f,.86f,1);p.ambientColor=new Color(.30f,.31f,.33f);p.BeginStaticPreview(new Rect(0,0,head?256:512,head?256:768));p.Render(true,false);return p.EndStaticPreview();
 }finally{p.Cleanup();}}
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Edit only");var qa=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/MasterV8/new-gameplay-result.json"));if((int)qa["passed"]<141||(int)qa["combinations"]!=5)throw new Exception("Five native gameplay gates required");
 var cat=AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>("Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset");var rows=new System.Collections.Generic.List<object>();
 foreach(var name in new[]{"DWARF_Warrior","DWARF_Monk","DWARF_Mage","ORC_Mage","ORC_Monk"}){
 var pose=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/MasterV8/"+name+"-pose-qa.json"));if(!(bool)pose["success"]||(int)pose["passed"]<174)throw new Exception(name+" pose gate");
 var path="Assets/LocalOnly/Tripo/MasterV8/Characters/"+name+"/"+name+"_Playable.prefab";var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!CharacterVisualContract.CanUse(prefab,true,out var why,true))throw new Exception(why);
 var race=name.StartsWith("DWARF")?"dwarf":"orc";var cls=name.Split('_')[1].ToLowerInvariant();var entry=cat.RacialVariants.Single(e=>e.RaceId==race&&e.ClassId==cls);if(entry.Prefab==prefab)throw new Exception("Already published "+name);
 var previous=AssetDatabase.GetAssetPath(entry.Prefab);Directory.CreateDirectory(R);AssetDatabase.Refresh();
 foreach(var isHead in new[]{false,true}){var portrait=R+"/"+race+"_"+cls+(isHead?"_head":"")+".png";if(File.Exists(portrait))throw new Exception("Preserve portrait");var im=Render(prefab,isHead);File.WriteAllBytes(portrait,im.EncodeToPNG());Object.DestroyImmediate(im);AssetDatabase.ImportAsset(portrait,ImportAssetOptions.ForceSynchronousImport);var i=(TextureImporter)AssetImporter.GetAtPath(portrait);i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.alphaIsTransparency=true;i.mipmapEnabled=false;i.maxTextureSize=1024;i.SaveAndReimport();}
 entry.Prefab=prefab;entry.PortraitArt=AssetDatabase.LoadAssetAtPath<Texture2D>(R+"/"+race+"_"+cls+".png");EditorUtility.SetDirty(cat);AssetDatabase.SetLabels(prefab,new[]{"MASTER_V8","PLAYABLE","QA_TECHNICAL_PASS","ALPHA_ART"});rows.Add(new{name,previous,prefab=path});
 }
 AssetDatabase.SaveAssets();var result=new{published=rows.Count,portraits=10,rows,originalsPreserved=true,mainSceneChanged=false};File.WriteAllText("Logs/MasterV8/characters-publish.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }}