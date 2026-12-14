using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
public static class R111PreviewStage{
public static object Run(){
if(Application.isPlaying)throw new Exception("Edit Mode required");
const string folder="Assets/08_UI/Refinement111/Resources/AetherniaRefinement111";const string path=folder+"/PreviewStage.prefab";if(File.Exists(path))throw new Exception("Stage already authored; preserve it");
var arch=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/06_Environment/WorldV10/Prefabs/Arch_3m.prefab");if(arch==null)throw new Exception("Existing arch not found");
Directory.CreateDirectory(folder);AssetDatabase.Refresh();var scene=EditorSceneManager.NewPreviewScene();var root=new GameObject("Aethernia medieval portrait stage");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,scene);
try{
var model=(GameObject)PrefabUtility.InstantiatePrefab(arch,scene);model.transform.SetParent(root.transform,false);model.transform.localPosition=new Vector3(0,0,-1.1f);model.transform.localScale=Vector3.one*.82f;
var material=model.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).FirstOrDefault(m=>m!=null);if(material==null)throw new Exception("Stone material missing");
void Box(string name,Vector3 position,Vector3 scale){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,scene);go.transform.SetParent(root.transform,false);go.transform.localPosition=position;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;}
Box("Flagstone dais",new Vector3(0,-.13f,0),new Vector3(5,.24f,4));Box("Dark stone backdrop",new Vector3(0,1.4f,-1.7f),new Vector3(8,4,.15f));
foreach(var collider in root.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(collider);
foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
if(PrefabUtility.SaveAsPrefabAsset(root,path)==null)throw new Exception("Stage save failed");AssetDatabase.SaveAssets();PlayerSettings.bundleVersion="0.4.1";AssetDatabase.SaveAssets();return new{path,source=AssetDatabase.GetAssetPath(arch),version=PlayerSettings.bundleVersion,renderers=root.GetComponentsInChildren<Renderer>().Length,colliders=root.GetComponentsInChildren<Collider>().Length};
}finally{EditorSceneManager.ClosePreviewScene(scene);}
}}
