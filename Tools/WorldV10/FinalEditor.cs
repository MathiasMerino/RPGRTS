using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEditor.Build.Profile;using Aethernia;
public static class V10FinalEditor
{
 public static object Run()
 {
  if(Application.isPlaying||EditorApplication.isCompiling)throw new Exception("Editor not idle");
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.isDirty)throw new Exception("Unsaved changes");
  if(scene.path!=Chapter01Flow.ScenePath)scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
  var main=AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);Selection.activeObject=main;EditorGUIUtility.PingObject(main);
  var world=UnityEngine.Object.FindAnyObjectByType<WorldV10>();if(world==null||world.ForestNavigation==null)throw new Exception("Early forest navigation missing");
  var result=new{scene=scene.path,dirty=scene.isDirty,play=Application.isPlaying,unity=Application.unityVersion,labels=AssetDatabase.GetLabels(main),earlyNavigation=AssetDatabase.GetAssetPath(world.ForestNavigation),scenes=BuildProfile.GetActiveBuildProfile().GetScenesForBuild().Select(s=>s.path).ToArray()};
  File.WriteAllText("Logs/WorldV10/editor-final.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
 }
}