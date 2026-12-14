using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Aethernia;
public static class A21FinalState{
 public static object Run(){
 if(Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong project");
 if(Application.isPlaying)throw new Exception("Stop owned QA first");
 var scene=SceneManager.GetActiveScene();
 if(scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Main must remain open and clean");
 var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
 var missing=all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
 if(missing>0)throw new Exception("Missing scripts "+missing);
 var encounter=UnityEngine.Object.FindAnyObjectByType<TurnEncounter>();var visual=new SerializedObject(encounter).FindProperty("enemyVisualPrefab").objectReferenceValue;
 var data=new{scene=scene.path,dirty=scene.isDirty,playing=Application.isPlaying,compiling=EditorApplication.isCompiling,compilationFailed=EditorUtility.scriptCompilationFailed,missingScripts=missing,enemy=AssetDatabase.GetAssetPath(visual),sector=GameObject.Find("Aethernia21 | residential courts")!=null};
 File.WriteAllText("Logs/Aethernia21/final-state.json",Newtonsoft.Json.JsonConvert.SerializeObject(data));
 return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}