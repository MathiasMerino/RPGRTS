using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;
public static class RV3PublishRaces{
public static object Run(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty||EditorUtility.scriptCompilationFailed)throw new Exception("Stopped clean compiled required");
var play=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/RacialV3/races-gameplay-result.json"));var animation=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("../LocalProduction/RacialV3/race-class-summary.json"));if((int)play["passed"]!=112||!(bool)animation["passed"]||(int)animation["sampleCount"]!=24)throw new Exception("Current real proof missing");
const string path="Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset";var c=AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(path);var humans=c.Entries.Select(e=>c.Find(e.ClassId)).ToArray();
var rows=(from race in new[]{"dwarf","orc"} from cls in new[]{"warrior","mage","monk"} select new CharacterVisualCatalog.RacialEntry{RaceId=race,ClassId=cls,Prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/RacialV3/RaceClasses/"+race+"_"+cls+"/"+race+"_"+cls+"_Visual.prefab")}).ToArray();foreach(var row in rows)if(!CharacterVisualContract.CanUse(row.Prefab,true,out var why,true))throw new Exception(why);
c.RacialVariants=c.RacialVariants.Where(e=>e.RaceId!="dwarf"&&e.RaceId!="orc").Concat(rows).ToArray();EditorUtility.SetDirty(c);AssetDatabase.SaveAssetIfDirty(c);
if(c.RacialVariants.Length!=9||c.Entries.Where((e,i)=>c.Find(e.ClassId)!=humans[i]).Any())throw new Exception("Catalogue count or human preservation failed");
foreach(var row in c.RacialVariants){if(c.RaceCandidate(row.ClassId,row.RaceId)!=row.Prefab)throw new Exception("Lookup failed");AssetDatabase.SetLabels(row.Prefab,new[]{"AETHERNIA_RACIAL_V3","BASIC_VALIDATED","PROVISIONAL_ART"});}
var result=new{published=c.RacialVariants.Length,humansPreserved=true,noSceneRewrite=true,entries=c.RacialVariants.Select(e=>new{e.RaceId,e.ClassId,prefab=AssetDatabase.GetAssetPath(e.Prefab)}).ToArray()};File.WriteAllText("../LocalProduction/RacialV3/races-published.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
}
}