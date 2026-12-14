using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class CollisionSceneFix{
static string P(Transform t){var p=t.name;while(t.parent!=null){t=t.parent;p=t.name+"/"+p;}return p;}
public static object Run(){if(EditorApplication.isPlaying)throw new Exception("Edit mode required");var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Expected clean Main scene");const string newPath="Assets/Art/Environments/Aethernia/VisibleFix26/Navigation/Chapter01CollisionSmooth.asset";if(AssetDatabase.LoadAssetAtPath<NavMeshData>(newPath)!=null)throw new Exception("Already authored; do not repeat");var edits=new List<object>();
foreach(var c in Object.FindObjectsByType<Collider>()){
if(c.gameObject.scene!=scene||!c.enabled||c.isTrigger)continue;
var path=P(c.transform);bool marker=path=="Dungeon Entrance"||path=="Faction A Market"||path=="Faction B Marker"||path=="Interaction Chest";
bool fixture=path=="Navigation Test Geometry/Obstacle 3x2x2m"||path=="Scale References/ReferenceCube_1m/One metre";
bool pier=path.StartsWith("E07 Medieval Village/Village activity and quest dressing/Village entrance/")&&c.name=="Gate pier";
bool tree=path.StartsWith("Villa Tripo")&&path.Contains("/Vegetaci")&&c.name=="Roble de ribera"&&new[]{new Vector2(-20.8f,-12.3f),new Vector2(-19.5f,-8.4f),new Vector2(-8.3f,-15.9f),new Vector2(-19.2f,9),new Vector2(-4.5f,-17.3f)}.Any(p=>Vector2.Distance(p,new Vector2(c.bounds.center.x,c.bounds.center.z))<.05f);
if(!marker&&!fixture&&!pier&&!tree)continue;var rs=c.GetComponentsInChildren<Renderer>(true);if(rs.Length==0||rs.Any(r=>r.enabled))throw new Exception("Refuse visible solid "+path);
edits.Add(new{path,position=c.bounds.center.ToString(),wasEnabled=c.enabled,wasTrigger=c.isTrigger,action=marker?"interaction trigger":"disable obsolete solid"});
if(marker)c.isTrigger=true;else c.enabled=false;
var obstacle=c.GetComponent<NavMeshObstacle>();if(obstacle!=null)obstacle.enabled=false;
PrefabUtility.RecordPrefabInstancePropertyModifications(c);if(obstacle!=null)PrefabUtility.RecordPrefabInstancePropertyModifications(obstacle);
}
if(edits.Count!=13)throw new Exception("Expected13 verified solids; got "+edits.Count);
var surface=GameObject.Find("Baked Navigation").GetComponent<NavMeshSurface>();var oldPath=AssetDatabase.GetAssetPath(surface.navMeshData);surface.RemoveData();surface.navMeshData=null;surface.BuildNavMesh();if(surface.navMeshData==null)throw new Exception("NavMesh bake failed");AssetDatabase.CreateAsset(surface.navMeshData,newPath);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene save failed");AssetDatabase.SaveAssets();var result=new{success=true,scene=scene.path,oldNavMesh=oldPath,newNavMesh=newPath,edits};File.WriteAllText("Logs/CollisionSmooth01/scene-fix.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return new{success=true,edits=edits.Count,newNavMesh=newPath};}}
