using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class V26IntegrateCharacters{
 const string Root="Assets/LocalOnly/Tripo/DerivedRaces26";
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean stopped main required");
 if(File.Exists("Logs/VisibleFix26/characters-integrated.json"))return "Already integrated";
 var names=new[]{"elf_warrior","elf_monk","elf_mage","dwarf_warrior","dwarf_monk","dwarf_mage","human_guard"};
 foreach(var name in names){
 var path=Root+"/"+name+"/"+name+"_Visual.prefab";var node=PrefabUtility.LoadPrefabContents(path);
 try{
 var a=node.GetComponentInChildren<Animator>(true);
 // Imported toe splay must not become a model yaw. FBX axes are cardinal.
 a.transform.localRotation=Quaternion.Euler(0,Mathf.Round(a.transform.localEulerAngles.y/90)*90,0);PrefabUtility.RecordPrefabInstancePropertyModifications(a);
 if(!CharacterVisualContract.CanUse(node,true,out var reason,true))throw new Exception(name+" "+reason);
 PrefabUtility.SaveAsPrefabAsset(node,path);
 }finally{PrefabUtility.UnloadPrefabContents(node);}
 }
 var flow=Object.FindAnyObjectByType<DemoFlow>();var original=flow.Front.Catalog;
 var catalog=Object.Instantiate(original);
 catalog.RacialVariants=names.Take(6).Select(n=>new CharacterVisualCatalog.RacialEntry{RaceId=n.Split('_')[0],ClassId=n.Split('_')[1],Prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/"+n+"/"+n+"_Visual.prefab")}).ToArray();
 AssetDatabase.CreateAsset(catalog,Root+"/CharacterCatalog26.asset");
 int references=0;
 foreach(var mono in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).Where(m=>m!=null)){
 var so=new SerializedObject(mono);var it=so.GetIterator();bool changed=false;
 while(it.Next(true))if(it.propertyType==SerializedPropertyType.ObjectReference&&it.objectReferenceValue==original){it.objectReferenceValue=catalog;changed=true;references++;}
 if(changed)so.ApplyModifiedPropertiesWithoutUndo();
 }
 var content=Object.Instantiate(flow.Content);content.VisualNotice="Humanos Tripo originales; elfos y enanos derivados en Blender con geometría y esqueleto propios. Revisión artística pendiente.";AssetDatabase.CreateAsset(content,Root+"/DemoContent26.asset");flow.Content=content;EditorUtility.SetDirty(flow);
 var guard=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/human_guard/human_guard_Visual.prefab");int guards=0;
 foreach(var point in Object.FindObjectsByType<InteractionPoint>().Where(p=>p.FactId=="ux02-guard"||p.FactId=="demo-patrol"||p.FactId==Chapter01Log.Commander)){
 foreach(var old in point.GetComponentsInChildren<CharacterVisualModel>()){old.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(old.gameObject);}
 var visual=(GameObject)PrefabUtility.InstantiatePrefab(guard,point.transform);visual.GetComponent<CharacterVisualModel>().BindActor(point.GetComponent<ExplorationUnit>());guards++;
 }
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 var result=new{derivedFbx=7,playableRacialVariants=6,guardNpcInstances=guards,catalogReferences=references,sourceCatalogPreserved=AssetDatabase.GetAssetPath(original),catalog=AssetDatabase.GetAssetPath(catalog),source="local Blender derivation; no Tripo credit usage"};
 File.WriteAllText("Logs/VisibleFix26/characters-integrated.json",Newtonsoft.Json.JsonConvert.SerializeObject(result));return Newtonsoft.Json.JsonConvert.SerializeObject(result);
 }
}