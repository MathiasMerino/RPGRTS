using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;
public static class V10Paving
{
 public static object Run()
 {
  if(Application.isPlaying)throw new Exception("Edit mode");
  const string dir="Assets/06_Environment/WorldV10";var verts=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();var random=new System.Random(319);
  for(int z=0;z<19;z++)for(int x=0;x<29;x++)
  {
   float cx=(x-14)*.8f,cz=(z-9)*.8f,half=.38f+(float)random.NextDouble()*.008f,bevel=.045f,y=.017f+(float)random.NextDouble()*.008f;
   var points=new[]{new Vector2(-half+bevel,-half),new Vector2(half-bevel,-half),new Vector2(half,-half+bevel),new Vector2(half,half-bevel),new Vector2(half-bevel,half),new Vector2(-half+bevel,half),new Vector2(-half,half-bevel),new Vector2(-half,-half+bevel)};
   int start=verts.Count;
   verts.Add(new Vector3(cx,y,cz));uv.Add(new Vector2(cx*.5f,cz*.5f));
   for(int ring=0;ring<2;ring++)foreach(var p in points){float f=ring==0?1:1.04f;verts.Add(new Vector3(cx+p.x*f,ring==0?y:-.009f,cz+p.y*f));uv.Add(new Vector2((cx+p.x*f)*.5f,(cz+p.y*f)*.5f));}
   for(int n=0;n<8;n++){int a=start+1+n,b=start+1+(n+1)%8,c=start+9+n,d=start+9+(n+1)%8;triangles.AddRange(new[]{start,b,a,a,b,c,b,d,c});}
  }
  var mesh=new Mesh{name="Bevelled ancient paving"};mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,dir+"/Meshes/AncientPaving.asset");
  var stone=AssetDatabase.LoadAssetAtPath<Material>("Assets/06_Environment/VillageE07/Materials/Slate.mat");var soil=AssetDatabase.LoadAssetAtPath<Material>("Assets/06_Environment/VillageE07/Materials/Earth.mat");
  for(int i=2;i<5;i++)
  {
   var scene=EditorSceneManager.OpenScene(WorldV10.ScenePath(i),OpenSceneMode.Additive);var r=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WorldRegionScene>()).Single();var parent=r.Visuals.transform;
   var paving=new GameObject("Lajas antiguas biseladas");paving.transform.SetParent(parent,false);paving.transform.position=new Vector3(80,0,0);paving.AddComponent<MeshFilter>().sharedMesh=mesh;paving.AddComponent<MeshRenderer>().sharedMaterial=stone;
   var ground=parent.Find("Suelo continuo").GetComponent<MeshFilter>().sharedMesh;var skirt=new GameObject("Terreno exterior sin colisión");skirt.transform.SetParent(parent,false);skirt.transform.position=new Vector3(80,-.09f,0);skirt.transform.localScale=new Vector3(2.8f,1,2.8f);skirt.AddComponent<MeshFilter>().sharedMesh=ground;skirt.AddComponent<MeshRenderer>().sharedMaterial=soil;
   if(i==4)
   {
    var wall=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"/Prefabs/Wall_4m.prefab");
    void Border(Vector3 at,float yaw){var g=(GameObject)PrefabUtility.InstantiatePrefab(wall,scene);g.transform.SetParent(parent,false);g.transform.position=at;g.transform.rotation=Quaternion.Euler(0,yaw,0);g.transform.localScale=new Vector3(.5f,.35f,.5f);}
    for(int x=69;x<=91;x+=2){Border(new Vector3(x,0,-8),0);Border(new Vector3(x,0,8),0);}
    for(int z=-6;z<=6;z+=2){Border(new Vector3(68,0,z),90);Border(new Vector3(92,0,z),90);}
   }
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);EditorSceneManager.CloseScene(scene,true);
  }
  AssetDatabase.SaveAssets();return new{sharedPavingTriangles=triangles.Count/3,regions=3,outsideGround="Visual terrain behind existing collision boundaries",temple="Low stone enclosure",physics="Native floors/nav/collision retained"};
 }
}