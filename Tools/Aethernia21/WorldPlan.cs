using System;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21WorldPlan{
 public static object Run(){
 string[] paths={"Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/house-pagan.prefab","Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/house-viking.prefab","Assets/06_Environment/ArtEnv01/Prefabs/Mercado_Toldo_Lona.prefab"};
 var items=paths.Select(path=>{var go=PrefabUtility.LoadPrefabContents(path);try{var rs=go.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return new{path,scale=go.transform.localScale.ToString(),size=b.size.ToString(),center=b.center.ToString(),tri=go.GetComponentsInChildren<MeshFilter>().Sum(m=>(long)Enumerable.Range(0,m.sharedMesh.subMeshCount).Sum(i=>(long)m.sharedMesh.GetIndexCount(i)/3)),materials=rs.SelectMany(r=>r.sharedMaterials).Distinct().Count()};}finally{PrefabUtility.UnloadPrefabContents(go);}}).ToArray();
 var e=Object.FindAnyObjectByType<TurnEncounter>();var so=new SerializedObject(e);var asset=so.FindProperty("enemyVisualPrefab").objectReferenceValue;
 return Newtonsoft.Json.JsonConvert.SerializeObject(new{items,enemy=AssetDatabase.GetAssetPath(asset)});
 }
}