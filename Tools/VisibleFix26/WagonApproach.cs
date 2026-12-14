using System;using System.Linq;using UnityEngine;using UnityEngine.AI;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class V26WagonApproach{
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath)throw new Exception("Stopped clean main required");
 var point=Object.FindObjectsByType<InteractionPoint>().Single(x=>x.FactId==Chapter01Log.Wagon);var cart=point.transform.Find("Carreta de Elia");
 
 var marker=cart.Find("Cargo approach")?.gameObject ?? new GameObject("Cargo approach");marker.transform.SetParent(cart,false);marker.transform.localPosition=new Vector3(-1.75f,0,-.4f);
 if(!NavMesh.SamplePosition(marker.transform.position,out var hit,.4f,NavMesh.AllAreas))throw new Exception("Side inaccessible");
 marker.transform.position=hit.position;
 var so=new SerializedObject(Object.FindAnyObjectByType<Chapter01Flow>());so.FindProperty("wagonApproach").objectReferenceValue=marker.transform;so.ApplyModifiedPropertiesWithoutUndo();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 return "Chapter I wagon marker uses accessible cargo side "+hit.position+"; trigger, cart and original mission logic retained";
 }
}