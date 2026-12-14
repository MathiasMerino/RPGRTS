using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;
public static class V26RoofMaterial{
 const string Dir="Assets/Art/Environments/Aethernia/VisibleFix26";
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Stop first");
 if(AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/Meshes/MillRoof.asset")!=null)return "Roof already extracted";
 var clay=AssetDatabase.LoadAssetAtPath<Material>("Assets/23_Production2/Environment/WorldRebuild/Materials/Fired Clay.mat");if(clay==null||clay.mainTexture==null)throw new Exception("Existing PBR clay missing");
 var vertices=new List<Vector3>();var uvs=new List<Vector2>();var indices=new List<int>();
 foreach(var mesh in AssetDatabase.LoadAllAssetsAtPath(Dir+"/Meshes/FrontierMill.asset").OfType<Mesh>()){
 var vs=mesh.vertices;
 for(int sub=0;sub<mesh.subMeshCount;sub++){
 var tris=mesh.GetTriangles(sub);var keep=new List<int>();
 for(int i=0;i<tris.Length;i+=3){
 bool Roof(Vector3 v)=>v.y>=4.49f&&v.y<=5.91f&&new Vector2(v.x,v.z).magnitude<=1.62f;
 var tri=new[]{vs[tris[i]],vs[tris[i+1]],vs[tris[i+2]]};
 if(!tri.All(Roof)){keep.AddRange(new[]{tris[i],tris[i+1],tris[i+2]});continue;}
 var angles=tri.Select(v=>(Mathf.Atan2(v.z,v.x)+Mathf.PI)/(2*Mathf.PI)).ToArray();
 if(angles.Max()-angles.Min()>.5f)for(int j=0;j<3;j++)if(angles[j]<.5f)angles[j]+=1;
 for(int j=0;j<3;j++){indices.Add(vertices.Count);vertices.Add(tri[j]);uvs.Add(new Vector2(angles[j]*5,(tri[j].y-4.5f)*1.4f));}
 }mesh.SetTriangles(keep,sub);
 }mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
 }
 if(vertices.Count<200)throw new Exception("Roof extraction failed");
 var roof=new Mesh{name="Mill roof, shared clay PBR and cylindrical meter UV"};roof.SetVertices(vertices);roof.SetUVs(0,uvs);roof.SetTriangles(indices,0);roof.RecalculateNormals();roof.RecalculateBounds();AssetDatabase.CreateAsset(roof,Dir+"/Meshes/MillRoof.asset");
 var path=Dir+"/Prefabs/FrontierWindmill.prefab";var root=PrefabUtility.LoadPrefabContents(path);
 try{var child=new GameObject("Textured clay roof");child.transform.SetParent(root.transform,false);child.AddComponent<MeshFilter>().sharedMesh=roof;child.AddComponent<MeshRenderer>().sharedMaterial=clay;PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
 AssetDatabase.SaveAssets();return "Roof "+indices.Count/3+" triangles, existing clay albedo/normal reused, own UV; wood beams and source materials unchanged";
 }
}