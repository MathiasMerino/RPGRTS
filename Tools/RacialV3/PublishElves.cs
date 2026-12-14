using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;
public static class RV3PublishElves{
public static object Run(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty||EditorUtility.scriptCompilationFailed)throw new Exception("Stopped clean compiled required");
var result=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/RacialV3/elf-gameplay-result.json"));if((int)result["passed"]!=54)throw new Exception("Current real gameplay proof missing");
var basic=Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText("../LocalProduction/RacialV3/elf-basic-audit.json"));if(basic.Count!=12)throw new Exception("Basic motion proof missing");
const string path="Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset";var c=AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(path);
var rows=new[]{"warrior","mage","monk"}.Select(cls=>new CharacterVisualCatalog.RacialEntry{RaceId="elf",ClassId=cls,Prefab=AssetDatabase.LoadAssetAtPath<GameObject>(cls=="warrior"?"Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab":"Assets/LocalOnly/Tripo/RacialV3/ElfClasses/ELF_"+cls+"_Visual.prefab")}).ToArray();
foreach(var row in rows)if(!CharacterVisualContract.CanUse(row.Prefab,true,out var why,true))throw new Exception(why);
var human=c.Entries.Select(e=>new{e.ClassId,prefab=c.Find(e.ClassId)}).ToArray();
c.RacialVariants=c.RacialVariants.Where(e=>e.RaceId!="elf").Concat(rows).ToArray();EditorUtility.SetDirty(c);AssetDatabase.SaveAssetIfDirty(c);
foreach(var before in human)if(c.Find(before.ClassId)!=before.prefab)throw new Exception("Human entry changed");
foreach(var row in rows){if(c.RaceCandidate(row.ClassId,"elf")!=row.Prefab)throw new Exception("Published lookup mismatch");AssetDatabase.SetLabels(row.Prefab,new[]{"AETHERNIA_RACIAL_V3","BASIC_VALIDATED","PROVISIONAL_ART"});}
var data=new{catalogue=path,elfClasses=rows.Select(e=>new{e.RaceId,e.ClassId,prefab=AssetDatabase.GetAssetPath(e.Prefab)}).ToArray(),humansPreserved=true,noSceneRewrite=true,advancedClothPolish="Deferred by accelerated directive"};
File.WriteAllText("../LocalProduction/RacialV3/elf-published.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));return data;
}
}