using System;using System.IO;using System.Linq;using System.Reflection;using UnityEditor;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class PF27AssetDetail{
 public static object Run(){
 var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Tripo3D.UnityBridge.Editor.TripoWebSocketWindow")).First(t=>t!=null);
 var windows=Resources.FindObjectsOfTypeAll(type);
 var bridge=windows.Select(w=>new{connected=type.GetField("_isConnected",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(w),running=type.GetField("_server",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(w)?.GetType().GetProperty("IsRunning")?.GetValue(type.GetField("_server",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(w))}).ToArray();
 var names=new[]{"WarriorHuman","VillagerMan","VillagerWoman","DerivedRaces26/human_guard"};
 var items=names.Select(n=>{var file=n.Split('/').Last();var p="Assets/LocalOnly/Tripo/"+n+"/"+file+"_Visual.prefab";var g=AssetDatabase.LoadAssetAtPath<GameObject>(p);var so=new SerializedObject(g.GetComponent<CharacterVisualModel>());
 return new{path=p,sword=so.FindProperty("trainingSword").objectReferenceValue?.name,bindings=so.FindProperty("bindings").arraySize,renderers=g.GetComponentsInChildren<Renderer>(true).Select(v=>new{v.name,mesh=v is SkinnedMeshRenderer sk?sk.sharedMesh.name:v.GetComponent<MeshFilter>()?.sharedMesh?.name,active=v.gameObject.activeSelf,asset=v is SkinnedMeshRenderer k?AssetDatabase.GetAssetPath(k.sharedMesh):null}).ToArray()};}).ToArray();
 var j=Newtonsoft.Json.JsonConvert.SerializeObject(new{bridge,items},Newtonsoft.Json.Formatting.Indented);File.WriteAllText("Logs/PresentationFix27/asset-detail.json",j);return j;
 }
}