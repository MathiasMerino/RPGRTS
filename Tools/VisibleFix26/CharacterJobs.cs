using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class V26CharacterJobs{
 public static object Run(){
 var root=Path.GetFullPath("..").Replace('\\','/');var keys=new[]{"WarriorHuman","MonkHuman","MageHuman","VillagerMan"};
 var jobs=keys.Select(key=>{
 var dir="Assets/LocalOnly/Tripo/"+key;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"/"+key+"_Visual.prefab");var animator=prefab.GetComponentInChildren<Animator>(true);var rig=prefab.GetComponent<HumanoidVisualRig>();
 var body=prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).First();
 var source=AssetDatabase.GetAssetPath(body.sharedMesh);var importer=(ModelImporter)AssetImporter.GetAtPath(source);
 return new{key,source=Path.GetFullPath(source),prefab=AssetDatabase.GetAssetPath(prefab),texture=Path.GetFullPath(dir+"/Textures/BaseColor.jpg"),human=animator.avatar.isHuman,
 map=animator.avatar.humanDescription.human.Select(h=>new{h.boneName,h.humanName}).ToArray(),
 importer.globalScale,profile=AssetDatabase.GetAssetPath(prefab.GetComponent<HumanoidAnimationDriver>().Profile),yaw=animator.transform.localEulerAngles.y};
 }).ToArray();
 Directory.CreateDirectory("../LocalTools/CharacterDerived26");File.WriteAllText("../LocalTools/CharacterDerived26/jobs.json",Newtonsoft.Json.JsonConvert.SerializeObject(jobs,Newtonsoft.Json.Formatting.Indented));return Newtonsoft.Json.JsonConvert.SerializeObject(jobs.Select(j=>new{j.key,j.human,j.globalScale,j.yaw}));
 }
}