using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Unity.AI.Navigation;using UnityEngine.AI;using Aethernia;
public static class V10FixModules
{
 public static object Run()
 {
  if(Application.isPlaying)throw new Exception("Edit mode required");
  const string dir="Assets/06_Environment/WorldV10";var fbx=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"/Models/WorldV10_Kit.fbx");
  foreach(Transform t in fbx.transform)
  {
   var root=new GameObject(t.name);var native=UnityEngine.Object.Instantiate(t.gameObject,root.transform,false);native.name="Native FBX mesh";native.transform.localPosition=t.localPosition;native.transform.localRotation=t.localRotation;native.transform.localScale=t.localScale;
   var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/06_Environment/VillageE07/Materials/"+(t.name.StartsWith("Dead")?"DarkOak":"GreyStone")+".mat");
   foreach(var r in native.GetComponentsInChildren<Renderer>())r.sharedMaterials=Enumerable.Repeat(mat,r.sharedMaterials.Length).ToArray();
   PrefabUtility.SaveAsPrefabAsset(root,dir+"/Prefabs/"+t.name+".prefab");UnityEngine.Object.DestroyImmediate(root);
  }
  for(int i=0;i<5;i++)
  {
   var scene=EditorSceneManager.OpenScene(WorldV10.ScenePath(i),OpenSceneMode.Additive);
   foreach(var root in scene.GetRootGameObjects())foreach(var col in root.GetComponentsInChildren<BoxCollider>(true))
   {
    if(col.name=="Sello de cámara lateral"||col.name.StartsWith("Wall"))continue;
    var rs=col.GetComponentsInChildren<Renderer>();if(rs.Length==0)continue;var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
    float s=col.transform.lossyScale.x;col.center=col.transform.InverseTransformPoint(b.center);col.size=new Vector3(Mathf.Min(1.2f,b.size.x/s),b.size.y/s,Mathf.Min(1.6f,b.size.z/s));
    if(col.TryGetComponent<NavMeshObstacle>(out var o)){o.center=col.center;o.size=col.size;}
   }
   if(i==0)
   {
    var surface=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<NavMeshSurface>()).Single();
    var ground=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<MeshFilter>()).First(m=>m.name=="Suelo continuo");var m=ground.sharedMesh;var vs=m.vertices;for(int n=0;n<vs.Length;n++)vs[n].y+=.06f;m.vertices=vs;m.RecalculateBounds();EditorUtility.SetDirty(m);ground.GetComponent<MeshCollider>().sharedMesh=null;ground.GetComponent<MeshCollider>().sharedMesh=m;
    var old=surface.navMeshData;surface.useGeometry=NavMeshCollectGeometry.RenderMeshes;surface.BuildNavMesh();var rebuilt=surface.navMeshData;EditorUtility.CopySerialized(rebuilt,old);surface.navMeshData=old;EditorUtility.SetDirty(old);
   }
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);EditorSceneManager.CloseScene(scene,true);
  }
  AssetDatabase.SaveAssets();return new{fixedModules=7,regions=5,reason="Retain native FBX child basis/scale under a stable prefab root; rebake forest from real geometry."};
 }
}