using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Unity.AI.Navigation;using Aethernia;using Object=UnityEngine.Object;
public static class A21World{
 const string Root="Assets/Art/Environments/Aethernia/Aethernia21";
 const string Main="Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity";
 static void Check(bool v,string m){if(!v)throw new Exception(m);}
 static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var i=p.LastIndexOf('/');Folder(p.Substring(0,i));AssetDatabase.CreateFolder(p.Substring(0,i),p.Substring(i+1));}
 static Vector3 Floor(Vector3 p){Check(Physics.Raycast(p+Vector3.up*4,Vector3.down,out var h,8,~0,QueryTriggerInteraction.Ignore),"No physical floor");return h.point;}
 static GameObject Add(string path,Transform parent,Vector3 pos,float yaw=0,float scale=1){
 var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Check(asset!=null,"Missing prefab "+path);var go=(GameObject)PrefabUtility.InstantiatePrefab(asset,parent);go.transform.position=pos;go.transform.rotation=Quaternion.Euler(0,yaw,0);go.transform.localScale*=scale;return go;
 }
 static void Path(Transform parent,Vector3 a,Vector3 b,string name){
 var d=b-a;var side=Vector3.Cross(Vector3.up,d.normalized)*.9f;int segments=Mathf.CeilToInt(d.magnitude);var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
 for(int i=0;i<=segments;i++){
 var p=Vector3.Lerp(a,b,(float)i/segments);foreach(var v in new[]{p-side,p+side}){var f=Floor(v);f.y+=.025f;verts.Add(f);uv.Add(new Vector2(uv.Count%2,(float)i*.7f));}
 if(i==0)continue;int n=i*2;tris.AddRange(new[]{n-2,n,n-1,n-1,n,n+1});
 }
 var mesh=new Mesh{name=name};mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Root+"/Meshes/"+name+".asset");
 var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Aethernia/PictorialSlice10/Materials/soil.mat");
 }
 public static object Run(){
 var scene=SceneManager.GetActiveScene();Check(!Application.isPlaying&&scene.path==Main&&!scene.isDirty,"Main must be clean and stopped");Check(GameObject.Find("Aethernia21 | residential courts")==null,"Already applied: do not repeat");
 Folder(Root+"/Prefabs");Folder(Root+"/Meshes");Folder(Root+"/Navigation");
 var original=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).Where(m=>m!=null&&m.GetType().Namespace=="Aethernia").ToDictionary(m=>m,m=>EditorJsonUtility.ToJson(m));
 var root=new GameObject("Aethernia21 | residential courts");int houses=0;
 foreach(var item in new[]{new Vector3(-8,0,16),new Vector3(22,0,20)}){
 var floor=Floor(item);
 Check(Physics.OverlapBox(floor+Vector3.up*2,new Vector3(3.4f,1.7f,4.05f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore).Length==0,"Occupied planned home");
 var home=Add("Assets/Art/Environments/Aethernia/VisualWorld06/Prefabs/house-pagan.prefab",root.transform,floor,houses==0?0:180,houses==0?1:.97f);home.name=houses++==0?"Cottage | weaver courtyard":"Cottage | orchard courtyard";
 }
 var props=new[]{
 ("Assets/06_Environment/ArtEnv01/Prefabs/Mercado_Toldo_Lona.prefab",new Vector3(-12,0,9),90f),
 ("Assets/06_Environment/ArtEnv01/Prefabs/Mercado_Cajas_Y_Cestos.prefab",new Vector3(-12,0,8.3f),90f),
 ("Assets/02_Prefabs/Environment/Medieval/Props/Barrel_100cm.prefab",new Vector3(-5,0,11.4f),0f),
 ("Assets/02_Prefabs/Environment/Medieval/Props/Crate_80cm.prefab",new Vector3(-5.8f,0,11.5f),8f),
 ("Assets/02_Prefabs/Environment/Medieval/Props/Barrel_100cm.prefab",new Vector3(18.4f,0,16),0f),
 ("Assets/06_Environment/ArtEnv01/Prefabs/Bosque_Borde_Helechos_Y_Carex.prefab",new Vector3(24.4f,0,15),15f)};
 int decorations=0;foreach(var p in props){
 var at=Floor(p.Item2);if(Physics.OverlapBox(at+Vector3.up*.8f,new Vector3(.5f,.65f,.5f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore).Length>0)continue;
 Add(p.Item1,root.transform,at,p.Item3);decorations++;
 }
 Path(root.transform,new Vector3(-8,0,11.8f),new Vector3(-8,0,7.8f),"Weaver footpath");
 Path(root.transform,new Vector3(22,0,15.8f),new Vector3(18.5f,0,10),"Orchard footpath");
 // Original meshes/materials/prefabs are referenced, never overwritten.
 PrefabUtility.SaveAsPrefabAssetAndConnect(root,Root+"/Prefabs/ResidentialCourts.prefab",InteractionMode.AutomatedAction);
 var encounter=Object.FindAnyObjectByType<TurnEncounter>();var so=new SerializedObject(encounter);var skeleton=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/Skeleton_Base/Skeleton_Warrior.prefab");
 Check(skeleton!=null&&CharacterVisualContract.CanUse(skeleton,true,out _),"Existing skeleton must satisfy visual contract");so.FindProperty("enemyVisualPrefab").objectReferenceValue=skeleton;so.ApplyModifiedPropertiesWithoutUndo();
 int variants=0;
 foreach(var p in Object.FindObjectsByType<InteractionPoint>()){
 var model=p.GetComponentsInChildren<CharacterVisualModel>().FirstOrDefault(m=>m.name.Contains("Villager"));if(model==null)continue;
 var view=model.gameObject.AddComponent<VillagerAppearance>();var tint=p.FactId==Chapter01Log.Camp?new Color(.88f,.94f,1):p.FactId==Chapter01Log.Commander?new Color(.90f,.90f,.86f):new Color(1,.97f,.91f);
 view.Configure(tint);variants++;
 }
 Physics.SyncTransforms();
 var surface=Object.FindObjectsByType<NavMeshSurface>().Single(s=>s.name=="Baked Navigation");
 surface.RemoveData();var navCopy=Object.Instantiate(surface.navMeshData);var navSo=new SerializedObject(surface);navSo.FindProperty("m_NavMeshData").objectReferenceValue=navCopy;navSo.ApplyModifiedPropertiesWithoutUndo();
 surface.BuildNavMesh();var final=surface.navMeshData;AssetDatabase.CreateAsset(final,Root+"/Navigation/Village21.asset");surface.RemoveData();surface.AddData();if(navCopy!=final)Object.DestroyImmediate(navCopy);
 Check(!NavMesh.SamplePosition(new Vector3(-8,0,16),out _,.3f,NavMesh.AllAreas),"House footprint excluded from navmesh");
 var allowed=new HashSet<MonoBehaviour>{encounter,surface as MonoBehaviour};int preserved=0;
 foreach(var pair in original){if(allowed.Contains(pair.Key))continue;Check(pair.Value==EditorJsonUtility.ToJson(pair.Key),"Unexpected gameplay modification "+pair.Key.name+" "+pair.Key.GetType());preserved++;}
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);Check(EditorSceneManager.SaveScene(scene),"Save main");
 var report=new{houses,decorations,villagerTints=variants,gameplayComponentsPreserved=preserved,enemyVisual=AssetDatabase.GetAssetPath(skeleton),nav=AssetDatabase.GetAssetPath(final),scene=scene.path};
 File.WriteAllText("Logs/Aethernia21/world-author.json",Newtonsoft.Json.JsonConvert.SerializeObject(report));return Newtonsoft.Json.JsonConvert.SerializeObject(report);
 }
}