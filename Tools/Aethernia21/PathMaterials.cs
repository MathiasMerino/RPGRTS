using System;using System.IO;using System.Linq;using UnityEditor;using UnityEngine;using Aethernia;using Object=UnityEngine.Object;
public static class A21PathMaterials{
 public static object Run(){
 return Newtonsoft.Json.JsonConvert.SerializeObject(AssetDatabase.FindAssets("t:Material",new[]{"Assets/06_Environment","Assets/Art/Environments","Assets/23_Production2"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>new[]{"soil","dirt","path","tierra","camino"}.Any(k=>p.ToLower().Contains(k))).Select(p=>new{path=p,map=AssetDatabase.LoadAssetAtPath<Material>(p).GetTexture("_BaseMap")?.name}).Where(p=>p.map!=null).Take(15).ToArray());
 }
}