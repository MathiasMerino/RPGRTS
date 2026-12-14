using System;using System.Linq;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;
public static class V10EarlyNavigation
{
 public static object Run()
 {
  if(Application.isPlaying)throw new Exception("Edit Mode");
  var main=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(main.isDirty)throw new Exception("Unsaved scene");
  if(main.path!=Chapter01Flow.ScenePath)main=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
  var world=UnityEngine.Object.FindAnyObjectByType<WorldV10>();world.ForestNavigation=AssetDatabase.LoadAssetAtPath<NavMeshData>("Assets/06_Environment/WorldV10/Meshes/BosqueNavMesh.asset");
  if(world.ForestNavigation==null)throw new Exception("Forest navigation missing");EditorUtility.SetDirty(world);EditorSceneManager.MarkSceneDirty(main);EditorSceneManager.SaveScene(main);
  var forest=EditorSceneManager.OpenScene(WorldV10.ScenePath(0),OpenSceneMode.Additive);
  var surface=forest.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<NavMeshSurface>()).Single();surface.enabled=false;EditorUtility.SetDirty(surface);
  EditorSceneManager.MarkSceneDirty(forest);EditorSceneManager.SaveScene(forest);EditorSceneManager.CloseScene(forest,true);
  return new{forestNavOwner="WorldV10.Awake before Continue",duplicateRegistration=false,navMeshPreserved=true};
 }
}