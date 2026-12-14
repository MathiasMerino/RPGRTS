using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class V26MillApproach{
 const string Dir="Assets/Art/Environments/Aethernia/VisibleFix26";
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean stopped main");
 if(GameObject.Find("V26 | Mill approach")!=null)return "Approach already authored";
 var soil=AssetDatabase.LoadAssetAtPath<Material>("Assets/23_Production2/Environment/RefinementVillage/Materials/Tierra con limo.mat");if(soil==null||soil.mainTexture==null)throw new Exception("Existing shared textured soil required");
 var root=new GameObject("V26 | Mill approach");var vs=new List<Vector3>();var uv=new List<Vector2>();var ts=new List<int>();
 float Ground(float x,float z){var t=Object.FindObjectsByType<Terrain>().FirstOrDefault(t=>x>=t.transform.position.x&&x<=t.transform.position.x+t.terrainData.size.x&&z>=t.transform.position.z&&z<=t.transform.position.z+t.terrainData.size.z);return t==null?.03f:t.SampleHeight(new Vector3(x,0,z))+t.transform.position.y+.03f;}
 void V(float x,float z){vs.Add(new Vector3(x,Ground(x,z),z));uv.Add(new Vector2(x/3,z/3));}
 V(14,-20.6f);for(int i=0;i<=32;i++){var a=i*Mathf.PI*2/32;var wobble=1+Mathf.Sin(i*1.7f)*.07f;V(14+Mathf.Cos(a)*2.6f*wobble,-20.6f+Mathf.Sin(a)*2.15f*wobble);if(i<32){ts.Add(0);ts.Add(i+2);ts.Add(i+1);}}
 var centers=new[]{new Vector2(14,-21.5f),new Vector2(12,-22.6f),new Vector2(9.5f,-23.2f),new Vector2(6,-22.4f)};int start=vs.Count;
 for(int i=0;i<centers.Length;i++){var d=(centers[Math.Min(i+1,centers.Length-1)]-centers[Math.Max(0,i-1)]).normalized;var side=new Vector2(-d.y,d.x)*.72f;V(centers[i].x+side.x,centers[i].y+side.y);V(centers[i].x-side.x,centers[i].y-side.y);if(i>0){int n=start+i*2;ts.AddRange(new[]{n-2,n-1,n,n,n-1,n+1});}}
 var mesh=new Mesh{name="Organic mill approach, meter UV"};mesh.SetVertices(vs);mesh.SetUVs(0,uv);mesh.SetTriangles(ts,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
 // Correct any path-strip face orientation, keeping the surface single sided.
 var triangles=mesh.triangles;for(int i=0;i<triangles.Length;i+=3)if(Vector3.Cross(vs[triangles[i+1]]-vs[triangles[i]],vs[triangles[i+2]]-vs[triangles[i]]).y<0){var t=triangles[i+1];triangles[i+1]=triangles[i+2];triangles[i+2]=t;}mesh.triangles=triangles;mesh.RecalculateNormals();
 AssetDatabase.CreateAsset(mesh,Dir+"/Meshes/MillApproach.asset");root.AddComponent<MeshFilter>().sharedMesh=mesh;root.AddComponent<MeshRenderer>().sharedMaterial=soil;
 PrefabUtility.SaveAsPrefabAssetAndConnect(root,Dir+"/Prefabs/MillApproach.prefab",InteractionMode.AutomatedAction);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 return "Organic mill apron/path, shared textured soil, terrain sampled, no new colliders or navigation changes";
 }
}