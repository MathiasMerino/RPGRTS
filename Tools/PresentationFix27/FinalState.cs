using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;using UnityEditor.Build.Profile;using Aethernia;using Object=UnityEngine.Object;
public static class PF27FinalState{
 public static object Run(){
 if(Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong project");
 var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.isDirty||scene.path!=Chapter01Flow.ScenePath||EditorUtility.scriptCompilationFailed)throw new Exception("Stopped clean compiled main required");
 var missing=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));if(missing>0)throw new Exception("Missing scripts "+missing);
 var c=Object.FindAnyObjectByType<DemoFlow>().Front.Catalog;
 var list=c.RacialVariants.Select(e=>new{race=e.RaceId,cls=e.ClassId,prefab=AssetDatabase.GetAssetPath(e.Prefab),height=e.Prefab.GetComponent<RacialVisualIdentity>().HeightMeters,
 triangles=e.Prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Sum(r=>Enumerable.Range(0,r.sharedMesh.subMeshCount).Sum(i=>(long)r.sharedMesh.GetIndexCount(i)/3)),
 materials=e.Prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Distinct().Select(AssetDatabase.GetAssetPath).ToArray(),
 avatar=e.Prefab.GetComponentInChildren<Animator>(true).avatar.isHuman}).ToArray();
 var paths=BuildProfile.GetAllBuildProfiles().Where(p=>p.name=="Aethernia_Windows_Test_01").SelectMany(p=>p.GetScenesForBuild().Select(x=>x.path)).ToArray();
 if(!paths.Contains(Chapter01Flow.ScenePath)||!paths.Contains(PlayerSettlementTravel.ScenePath))throw new Exception("Build scenes missing");
 var so=new SerializedObject(Object.FindAnyObjectByType<Chapter01Flow>());if(so.FindProperty("wagonApproach").objectReferenceValue==null)throw new Exception("Cargo approach lost");
 var data=new{scene=scene.path,scene.isDirty,playing=Application.isPlaying,compiling=EditorApplication.isCompiling,missingScripts=missing,buildScenes=paths,models=list};
 var json=Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented);File.WriteAllText("Logs/PresentationFix27/final-state.json",json);return json;
 }
}