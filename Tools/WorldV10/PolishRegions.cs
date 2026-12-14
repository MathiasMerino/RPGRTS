using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Aethernia;
public static class PolishV10
{
 static GameObject Prop(string path,Transform parent,Vector3 at,float width,float yaw)
 {
  var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent.gameObject.scene);g.transform.SetParent(parent,false);var rs=g.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);float factor=width/Mathf.Max(.1f,b.size.x);g.transform.localScale*=factor;g.transform.position=at-new Vector3(b.center.x,b.min.y,b.center.z)*factor;g.transform.RotateAround(at,Vector3.up,yaw);foreach(var c in g.GetComponentsInChildren<Collider>())UnityEngine.Object.DestroyImmediate(c);return g;
 }
 public static object Run()
 {
  if(Application.isPlaying)throw new Exception("Edit mode");
  var forest=EditorSceneManager.OpenScene(WorldV10.ScenePath(0),OpenSceneMode.Additive);var region=forest.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<WorldRegionScene>()).Single();var parent=region.Visuals.transform;
  var ribbon=parent.Find("Sendero de tierra");ribbon.position=Vector3.up*.07f;
  if(parent.Find("Linde exterior V10")==null)
  {
   var edge=new GameObject("Linde exterior V10");edge.transform.SetParent(parent,false);edge.transform.position=new Vector3(0,-.025f,65);
   var ground=parent.Find("Suelo continuo").GetComponent<MeshFilter>().sharedMesh;
   var mf=edge.AddComponent<MeshFilter>();mf.sharedMesh=ground;edge.AddComponent<MeshRenderer>().sharedMaterial=parent.Find("Suelo continuo").GetComponent<Renderer>().sharedMaterial;edge.transform.localScale=new Vector3(2.4f,1,2.4f);
   for(int n=0;n<16;n++){float angle=n*Mathf.PI*2/16;var at=new Vector3(Mathf.Cos(angle)*15,0,65+Mathf.Sin(angle)*15);Prop("Assets/Art/Environments/Aethernia/VisualIntegration07/Prefabs/tree03.prefab",parent,at,5.5f,n*73);}
   for(int n=0;n<18;n++)Prop("Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/bush.prefab",parent,new Vector3((n%2==0?-1:1)*(4+n%3),0,54+n*1.3f),1.5f,n*33);
  }
  EditorSceneManager.MarkSceneDirty(forest);EditorSceneManager.SaveScene(forest);EditorSceneManager.CloseScene(forest,true);
  var sanctuary=EditorSceneManager.OpenScene(WorldV10.ScenePath(4),OpenSceneMode.Additive);foreach(var portal in sanctuary.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>()).Where(t=>t.name=="V10_Portal"))
   if(portal.GetComponent<BoxCollider>()==null){var c=portal.gameObject.AddComponent<BoxCollider>();c.center=new Vector3(0,1.8f,0);c.size=new Vector3(2.8f,3.6f,.55f);var o=portal.gameObject.AddComponent<UnityEngine.AI.NavMeshObstacle>();o.shape=UnityEngine.AI.NavMeshObstacleShape.Box;o.center=c.center;o.size=c.size;o.carving=true;}
  EditorSceneManager.MarkSceneDirty(sanctuary);EditorSceneManager.SaveScene(sanctuary);EditorSceneManager.CloseScene(sanctuary,true);
  var main=SceneManager.GetActiveScene();if(main.path!=Chapter01Flow.ScenePath)throw new Exception("MAIN not active");
  if(!main.GetRootGameObjects().Any(g=>g.name=="Destinos del Umbral V10"))
  {
   var root=new GameObject("Destinos del Umbral V10");
   var ids=new[]{"crypt-entry","fort-entry","sanctum-entry"};var titles=new[]{"Cripta del Umbral · capítulo III","Bastión abandonado · capítulo IV","Santuario de la última luz · capítulo V"};
   for(int i=0;i<3;i++){var p=new GameObject(titles[i]);p.transform.SetParent(root.transform);p.transform.position=new Vector3(6+i*1.4f,.4f,-12.5f);var trigger=p.AddComponent<SphereCollider>();trigger.radius=.25f;trigger.isTrigger=true;var point=p.AddComponent<InteractionPoint>();point.Configure("v10:"+ids[i],titles[i]);point.ConfigureContextAction("Viajar");}
   EditorSceneManager.MarkSceneDirty(main);EditorSceneManager.SaveScene(main);
  }
  AssetDatabase.SaveAssets();return new{forest="Visible dirt path, outer ground, sixteen existing canopy trees and eighteen shrubs",sanctuary="Solid sealed portal",main="Three chapter destinations preserving native entrance"};
 }
}