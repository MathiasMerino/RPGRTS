using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class A21PathsRefine{
 public static object Run(){
 if(Application.isPlaying||SceneManager.GetActiveScene().path!=Chapter01Flow.ScenePath)throw new Exception("Main stopped required");
 var root=GameObject.Find("Aethernia21 | residential courts");
 var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/23_Production2/Environment/RefinementVillage/Materials/Tierra con limo.mat");if(material==null||material.mainTexture==null)throw new Exception("Existing textured soil unavailable");
 int n=0;foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
 if(!f.name.EndsWith("footpath"))continue;var mesh=f.sharedMesh;var v=mesh.vertices;
 for(int i=0;i<v.Length;i+=2){
 var c=(v[i]+v[i+1])*.5f;var side=(v[i+1]-v[i]).normalized;
 var wave=Mathf.Sin(i*.43f+n*.9f);if(i>0&&i<v.Length-2)c+=side*wave*.12f;
 var half=.9f*(1+wave*.10f);v[i]=c-side*half;v[i+1]=c+side*half;
 for(int j=i;j<i+2;j++){var p=v[j];var t=Object.FindObjectsByType<Terrain>().First(t=>p.x>=t.transform.position.x&&p.x<=t.transform.position.x+t.terrainData.size.x);p.y=t.SampleHeight(p)+t.transform.position.y+.028f;v[j]=p;}
 }
 mesh.vertices=v;mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);f.GetComponent<Renderer>().sharedMaterial=material;n++;
 }
 PrefabUtility.ApplyPrefabInstance(root,InteractionMode.AutomatedAction);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());return "Refined "+n+" new paths; existing shared Soil_Albedo material reused, no original materials changed";
 }
}