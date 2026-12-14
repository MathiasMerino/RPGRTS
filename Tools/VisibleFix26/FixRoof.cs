using System;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;
public static class V26FixRoof{
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Stop");
 var path="Assets/Art/Environments/Aethernia/VisibleFix26/Meshes/FrontierMill.asset";
 int faces=0;
 foreach(var mesh in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>()){
 var vs=mesh.vertices;for(int sub=0;sub<mesh.subMeshCount;sub++){
 var tris=mesh.GetTriangles(sub);for(int i=0;i<tris.Length;i+=3){var a=vs[tris[i]];var b=vs[tris[i+1]];var c=vs[tris[i+2]];
 bool Roof(Vector3 v)=>v.y>=4.49f&&v.y<=5.91f&&new Vector2(v.x,v.z).magnitude<=1.62f;
 var mid=(a+b+c)/3;var outward=new Vector3(mid.x,1,mid.z);
 if(Roof(a)&&Roof(b)&&Roof(c)&&Vector3.Dot(Vector3.Cross(b-a,c-a),outward)<0){int t=tris[i+1];tris[i+1]=tris[i+2];tris[i+2]=t;faces++;}
 }mesh.SetTriangles(tris,sub);}mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
 }AssetDatabase.SaveAssets();return "Corrected roof winding: "+faces+" triangles";
 }
}