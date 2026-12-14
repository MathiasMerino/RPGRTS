using System;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;
public static class V10ApplyOak
{
 public static object Run()
 {
  if(Application.isPlaying)throw new Exception("Edit mode required");
  const string root="Assets/06_Environment/WorldV10";AssetDatabase.ImportAsset(root+"/Models/DeadOak.fbx",ImportAssetOptions.ForceSynchronousImport);
  var source=AssetDatabase.LoadAssetAtPath<GameObject>(root+"/Models/DeadOak.fbx");
  var tree=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Aethernia/VisualIntegration07/Prefabs/tree03.prefab");
  var bark=tree.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).FirstOrDefault(m=>m!=null&&(m.name.ToLowerInvariant().Contains("bark")||m.name.ToLowerInvariant().Contains("trunk")));
  var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="DeadOak bark"};
  var fallback=AssetDatabase.LoadAssetAtPath<Material>("Assets/06_Environment/VillageE07/Materials/DarkOak.mat");
  mat.SetTexture("_BaseMap",(bark??fallback).mainTexture);mat.SetColor("_BaseColor",new Color(.65f,.6f,.54f));mat.SetFloat("_Smoothness",.12f);
  AssetDatabase.CreateAsset(mat,root+"/Materials/DeadOak.mat");
  var path=root+"/Prefabs/DeadTree_5m.prefab";var contents=PrefabUtility.LoadPrefabContents(path);
  try{
   foreach(Transform child in contents.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
   var model=(GameObject)PrefabUtility.InstantiatePrefab(source,contents.transform);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;model.transform.localScale=Vector3.one;
   foreach(var r in model.GetComponentsInChildren<Renderer>())r.sharedMaterial=mat;
   PrefabUtility.SaveAsPrefabAsset(contents,path);
  }finally{PrefabUtility.UnloadPrefabContents(contents);}
  var ribbon=AssetDatabase.LoadAssetAtPath<Mesh>(root+"/Meshes/Sendero.asset");var vs=ribbon.vertices;
  for(int row=0;row<11;row++){float z=52+row*2.6f,center=Mathf.Sin(row*.55f)*.6f,width=1.12f+Mathf.PerlinNoise(row*.73f,3)*.45f;vs[row*2]=new Vector3(center-width,.006f,z);vs[row*2+1]=new Vector3(center+width,.006f,z);}
  ribbon.vertices=vs;ribbon.RecalculateBounds();ribbon.RecalculateNormals();EditorUtility.SetDirty(ribbon);AssetDatabase.SaveAssets();
  return new{model="Smooth curved trunk, tapered limbs and roots, cylindrical bark UV",bark=bark?.name??fallback.name,path="Irregular-width dirt path",triangles=source.GetComponentsInChildren<MeshFilter>().Sum(m=>(int)m.sharedMesh.GetIndexCount(0)/3)};
 }
}