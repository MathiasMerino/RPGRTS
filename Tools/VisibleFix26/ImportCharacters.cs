using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26ImportCharacters{
 const string Root="Assets/LocalOnly/Tripo/DerivedRaces26";
 static string Source(string id)=>id=="warrior"?"WarriorHuman":id=="monk"?"MonkHuman":id=="mage"?"MageHuman":"VillagerMan";
 public static object Pilot()=>Import("elf_monk");
 public static object All()=>string.Join("; ",new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage","human_guard"}.Select(Import));
 static Material SharedMaterial(string source){var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/"+source+"/"+source+"_Visual.prefab");return p.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial;}
 public static object Import(string name){
 var cls=name.Split('_')[1];var src=Source(cls);var folder=Root+"/"+name;var path=folder+"/"+name+".fbx";var output=folder+"/"+name+"_Visual.prefab";
 if(AssetDatabase.LoadAssetAtPath<GameObject>(output)!=null){Finish(output,name,src);return name+" already prepared/identity updated";}
 AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
 var original=(ModelImporter)AssetImporter.GetAtPath("Assets/LocalOnly/Tripo/"+src+"/"+src+".fbx");
 var imp=(ModelImporter)AssetImporter.GetAtPath(path);imp.animationType=ModelImporterAnimationType.Human;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.globalScale=1;imp.importAnimation=false;imp.optimizeGameObjects=false;imp.materialImportMode=ModelImporterMaterialImportMode.None;imp.isReadable=false;
 var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var desc=imp.humanDescription;desc.human=original.humanDescription.human;
 desc.skeleton=model.GetComponentsInChildren<Transform>(true).Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
 imp.humanDescription=desc;imp.SaveAndReimport();
 model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var sample=Object.Instantiate(model);
 var a=sample.GetComponentInChildren<Animator>();if(a?.avatar==null||!a.avatar.isValid||!a.avatar.isHuman){Object.DestroyImmediate(sample);throw new Exception("Humanoid invalid "+name);}
 var bounds=BoundsOf(sample);
 var forward=a.GetBoneTransform(HumanBodyBones.LeftToes).position-a.GetBoneTransform(HumanBodyBones.LeftFoot).position;forward.y=0;
 var yaw=180f; // Calibrated against the existing Tripo visual and creation camera.
 Object.DestroyImmediate(sample);
 var expected=name.StartsWith("dwarf")?1.35f:name.StartsWith("elf")?1.881f:1.8f;
 if(Mathf.Abs(bounds.size.y-expected)>.12f)throw new Exception("Unexpected imported height "+bounds.size.y+" expected "+expected);
 var root=new GameObject(name+"_Visual");
 try{
 var body=(GameObject)PrefabUtility.InstantiatePrefab(model,root.transform);body.transform.localRotation=Quaternion.Euler(0,yaw,0);
 var animator=body.GetComponentInChildren<Animator>();animator.applyRootMotion=false;animator.fireEvents=false;animator.enabled=false;
 var sourcePrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/"+src+"/"+src+"_Visual.prefab");
 foreach(var renderer in body.GetComponentsInChildren<Renderer>())renderer.sharedMaterials=Enumerable.Repeat(SharedMaterial(src),renderer.sharedMaterials.Length).ToArray();
 var rig=root.AddComponent<HumanoidVisualRig>();rig.Configure(animator);
 root.AddComponent<HumanoidAnimationDriver>().Configure(rig,sourcePrefab.GetComponent<HumanoidAnimationDriver>().Profile);
 var visual=root.AddComponent<CharacterVisualModel>();
 var builder=AppDomain.CurrentDomain.GetAssemblies().Select(x=>x.GetType("Aethernia.Editor.Characters.HumanoidPipelineBuilder")).First(x=>x!=null);
 var args=new object[]{root.transform,animator,null};
 var binding=builder.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Single(m=>m.Name=="CreateSockets"&&m.GetParameters().Length==3).Invoke(null,args);
 visual.ConfigureBindings((EquipmentVisualBinding[])binding);visual.ConfigureAnchor((Transform)args[2]);
 if(!CharacterVisualContract.CanUse(root,true,out var why,true))throw new Exception(name+" contract "+why);
 PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
 PrefabUtility.SaveAsPrefabAsset(root,output);
 }finally{Object.DestroyImmediate(root);}
 Finish(output,name,src);File.AppendAllText("Logs/VisibleFix26/character-imports.txt",$"PASS {name} Humanoid, height={bounds.size.y:F3} yaw={yaw:F1} source={src}\n");
 return name+" imported Humanoid "+bounds.size.y.ToString("F3")+"m";
 }
 static Material DetailMaterial(string name,Color color,float metal){
 var path=Root+"/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat!=null)return mat;
 mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};mat.SetColor("_BaseColor",color);mat.SetFloat("_Metallic",metal);mat.SetFloat("_Smoothness",metal>.1f?.35f:.15f);AssetDatabase.CreateAsset(mat,path);return mat;
 }
 static void Finish(string path,string name,string source){
 var go=PrefabUtility.LoadPrefabContents(path);
 try{var bits=name.Split('_');var id=go.GetComponent<RacialVisualIdentity>()??go.AddComponent<RacialVisualIdentity>();id.RaceId=bits[0];id.ClassId=bits[1];id.HeightMeters=BoundsOf(go).size.y;
 foreach(var renderer in go.GetComponentsInChildren<Renderer>()){
 var mat=renderer.name.Contains("beard")?DetailMaterial("Shared_FacialHair",new Color(.11f,.052f,.023f),0):renderer.name.Contains("guard_helmet")||renderer.name.Contains("guard_buckler")?DetailMaterial("Shared_GuardSteel",new Color(.22f,.25f,.27f),.75f):renderer.name.Contains("guard_leather")?DetailMaterial("Shared_GuardLeather",new Color(.18f,.075f,.03f),0):SharedMaterial(source);
 renderer.sharedMaterials=Enumerable.Repeat(mat,renderer.sharedMaterials.Length).ToArray();PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
 }PrefabUtility.SaveAsPrefabAsset(go,path);
 }finally{PrefabUtility.UnloadPrefabContents(go);}
 }
 static Bounds BoundsOf(GameObject go){
 bool first=true;var b=new Bounds();
 foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>()){var mesh=new Mesh();skin.BakeMesh(mesh);foreach(var v in mesh.vertices){var p=skin.transform.TransformPoint(v);if(first){b=new Bounds(p,Vector3.zero);first=false;}else b.Encapsulate(p);}Object.DestroyImmediate(mesh);}return b;
 }
}