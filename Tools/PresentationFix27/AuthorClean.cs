using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class PF27AuthorClean{
 const string Root="Assets/LocalOnly/Tripo/PresentationFix27";
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean stopped main required");
 if(AssetDatabase.IsValidFolder(Root))throw new Exception("Already authored; inspect before reapplying");
 AssetDatabase.CreateFolder("Assets/LocalOnly/Tripo","PresentationFix27");
 var original="Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman_Visual.prefab";var path=Root+"/Warrior_Clean_Base.prefab";
 var go=PrefabUtility.LoadPrefabContents(original);int shields=0;
 try{
 go.name="Warrior Clean Base";
 foreach(var t in go.GetComponentsInChildren<Transform>(true).Where(t=>t.name.IndexOf("shield",StringComparison.OrdinalIgnoreCase)>=0||t.name.IndexOf("escudo",StringComparison.OrdinalIgnoreCase)>=0)){t.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);shields++;}
 if(shields==0)throw new Exception("Expected modular shield root not found");
 go.GetComponent<CharacterVisualModel>().ConfigureContextualEquipment(true);
 var id=go.GetComponent<RacialVisualIdentity>()??go.AddComponent<RacialVisualIdentity>();id.RaceId="human";id.ClassId="warrior";id.HeightMeters=1.8f;id.PreserveNativeScale=true;id.ProvisionalFallback=true;
 if(!CharacterVisualContract.CanUse(go,true,out var why,true))throw new Exception(why);
 PrefabUtility.SaveAsPrefabAsset(go,path);
 }finally{PrefabUtility.UnloadPrefabContents(go);}
 var clean=AssetDatabase.LoadAssetAtPath<GameObject>(path);var f=Object.FindAnyObjectByType<DemoFlow>();var previous=f.Front.Catalog;
 var catalog=Object.Instantiate(previous);catalog.name="Class visuals - clean presentation";
 var entry=catalog.FindEntry("warrior");entry.PreviousPrefab=catalog.Find("warrior");entry.ReplacementPrefab=clean;entry.UseReplacement=true;entry.ReplacementRequiresAnimation=true;entry.EquipmentPolicy="Base unarmed; actual sword binding in RPG/RTS. Shield preserved inactive: no matching equipped shield item.";
 var rejected=catalog.RacialVariants.Where(x=>x.ClassId=="warrior").Select(x=>AssetDatabase.GetAssetPath(x.Prefab)).ToArray();
 catalog.RacialVariants=catalog.RacialVariants.Where(x=>x.ClassId!="warrior").ToArray();
 AssetDatabase.CreateAsset(catalog,Root+"/ClassVisualsClean.asset");
 int refs=0;foreach(var mono in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<MonoBehaviour>(true)).Where(x=>x!=null)){
 var so=new SerializedObject(mono);var it=so.GetIterator();bool changed=false;while(it.Next(true))if(it.propertyType==SerializedPropertyType.ObjectReference&&it.objectReferenceValue==previous){it.objectReferenceValue=catalog;refs++;changed=true;}if(changed)so.ApplyModifiedPropertiesWithoutUndo();
 }
 int guards=0;foreach(var point in Object.FindObjectsByType<InteractionPoint>().Where(p=>p.FactId=="ux02-guard"||p.FactId=="demo-patrol"||p.FactId==Chapter01Log.Commander)){
 foreach(var old in point.GetComponentsInChildren<CharacterVisualModel>()){old.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(old.gameObject);}
 var model=(GameObject)PrefabUtility.InstantiatePrefab(clean,point.transform);model.GetComponent<CharacterVisualModel>().BindActor(point.GetComponent<ExplorationUnit>());guards++;
 }
 var content=Object.Instantiate(f.Content);content.name="Presentation clean notice";content.VisualNotice="Guerrero humano Tripo validado. Elfo, enano y orco: cuerpo humano temporal limpio, identidad y atributos conservados; bases Tripo raciales pendientes. Otras variantes son provisionales.";AssetDatabase.CreateAsset(content,Root+"/DemoContentClean.asset");f.Content=content;EditorUtility.SetDirty(f);
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 var result=new{catalog=AssetDatabase.GetAssetPath(catalog),cleanPrefab=path,shieldsHidden=shields,npcGuardsReplaced=guards,catalogReferences=refs,rejectedVisualsPreserved=rejected,sourceUntouched=original,racialWarriorArtwork="Pending Tripo; explicitly labeled clean human placeholder; no race/stat/save changes"};
 File.WriteAllText("Logs/PresentationFix27/clean-author.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));
 return Newtonsoft.Json.JsonConvert.SerializeObject(result);
 }
}