using System;using System.IO;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class RV3Review{
 public const string ScenePath="Assets/LocalOnly/Tripo/RacialV3/RacialV3_Review.unity";
 public static object Run(){
 var main=SceneManager.GetActiveScene();if(Application.isPlaying||main.isDirty)throw new Exception("Stopped clean main required");if(File.Exists(ScenePath))throw new Exception("Already authored");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
 try{
 var camera=new GameObject("Review Camera - equal scale");var cam=camera.AddComponent<Camera>();camera.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=3.8f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.15f,.17f,.19f);camera.transform.position=new Vector3(0,2.7f,8);camera.transform.LookAt(new Vector3(0,.9f,0));camera.AddComponent<UniversalAdditionalCameraData>();
 var key=new GameObject("Common neutral key").AddComponent<Light>();key.type=LightType.Directional;key.intensity=1.5f;key.transform.rotation=Quaternion.Euler(40,210,0);key.shadows=LightShadows.Soft;
 var fill=new GameObject("Common neutral fill").AddComponent<Light>();fill.type=LightType.Directional;fill.intensity=.8f;fill.transform.rotation=Quaternion.Euler(20,30,0);
 RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.35f,.35f,.35f);RenderSettings.fog=false;
 var ids=new[]{"WarriorHuman","MageHuman","MonkHuman","ELF_Warrior"};for(int i=0;i<ids.Length;i++){
 var id=ids[i];var path=i==3?"Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab":"Assets/LocalOnly/Tripo/"+id+"/"+id+"_Visual.prefab";
 var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),scene);go.name=(i==3?"PILOT NOT APPROVED - ":"HUMAN REFERENCE - ")+id;go.transform.position=new Vector3((i-1.5f)*1.65f,0,0);
 var model=go.GetComponent<CharacterVisualModel>();model.ConfigureContextualEquipment(true);model.ApplyEquipment(new PrototypeState{Armour="cloth",Weapon="training-sword"});model.SetCombatPresentation(false);
 foreach(var t in go.GetComponentsInChildren<Transform>(true))if(t.name.ToLowerInvariant().Contains("shield"))t.gameObject.SetActive(false);
 PrefabUtility.RecordPrefabInstancePropertyModifications(model);
 }
 EditorSceneManager.SaveScene(scene,ScenePath);
 }finally{SceneManager.SetActiveScene(main);EditorSceneManager.CloseScene(scene,true);}
 return "Created isolated four-model visual review scene; main remains unchanged. Pilot NOT approved/selectable.";
 }
}