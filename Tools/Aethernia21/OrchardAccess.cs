using System;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;using UnityEditor;using Object=UnityEngine.Object;
public static class A21OrchardAccess{
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Edit required");
 var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Environments/Aethernia/Aethernia21/Meshes/Orchard footpath.asset");
 if(mesh.name=="Orchard door path")return "Access already refined";
 if(!NavMesh.SamplePosition(new Vector3(22,0,24.2f),out var start,.6f,NavMesh.AllAreas)||!NavMesh.SamplePosition(new Vector3(18.5f,0,10),out var end,.6f,NavMesh.AllAreas))throw new Exception("Door or street inaccessible");
 var path=new NavMeshPath();if(!NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)throw new Exception("No door route");
 var centers=new List<Vector3>();for(int i=1;i<path.corners.Length;i++){
 var a=path.corners[i-1];var b=path.corners[i];int n=Mathf.CeilToInt(Vector3.Distance(a,b)/.7f);
 for(int j=0;j<n;j++)centers.Add(Vector3.Lerp(a,b,(float)j/n));
 }centers.Add(end.position);
 var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();float length=0;
 for(int i=0;i<centers.Count;i++){
 var tangent=centers[Math.Min(i+1,centers.Count-1)]-centers[Math.Max(0,i-1)];tangent.y=0;var side=Vector3.Cross(Vector3.up,tangent.normalized);var c=centers[i];if(i>0)length+=Vector3.Distance(c,centers[i-1]);var width=.78f+Mathf.Sin(i*.7f)*.06f;
 for(int j=0;j<2;j++){var p=c+side*(j==0?-width:width);foreach(var t in Object.FindObjectsByType<Terrain>())if(p.x>=t.transform.position.x&&p.x<=t.transform.position.x+t.terrainData.size.x){p.y=t.SampleHeight(p)+t.transform.position.y+.03f;break;}vertices.Add(p);uv.Add(new Vector2(j*1.6f,length));}
 if(i>0){int n=i*2;triangles.AddRange(new[]{n-2,n,n-1,n-1,n,n+1});}
 }
 mesh.Clear();mesh.name="Orchard door path";mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssets();
 return "Door on rotated house now connects to street around existing obstacles; length "+length.ToString("F1")+"m";
 }
}