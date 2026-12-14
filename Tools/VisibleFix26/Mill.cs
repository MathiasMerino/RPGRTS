using System;using System.IO;using System.Linq;using System.Reflection;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.AI;using Unity.AI.Navigation;using Aethernia;using Object=UnityEngine.Object;
public static class V26Mill{
 const string Dir="Assets/Art/Environments/Aethernia/VisibleFix26";
 static object builder;static Type type;
 static void Call(string method,params object[] args)=>type.GetMethod(method).Invoke(builder,args);
 static void Beam(Material m,Vector3 a,Vector3 b,float w,float d)=>Call("Beam",m,a,b,w,d);
 static void Block(Material m,Vector3 c,Vector3 s,float bevel=.03f)=>Call("Block",m,c,s,bevel,Quaternion.identity);
 static void Face(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 d)=>Call("Face",m,a,b,c,(Vector3?)d);
 static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var i=p.LastIndexOf('/');Folder(p.Substring(0,i));AssetDatabase.CreateFolder(p.Substring(0,i),p.Substring(i+1));}
 public static object Run(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(Application.isPlaying||scene.path!=Chapter01Flow.ScenePath||scene.isDirty)throw new Exception("Clean stopped main");
 if(File.Exists("Logs/VisibleFix26/mill-fixed.json"))return "Already authored";
 Folder(Dir+"/Meshes");Folder(Dir+"/Prefabs");Folder(Dir+"/Navigation");
 type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Aethernia.Editor.Environment.FrontierArtMesh")).First(t=>t!=null);builder=Activator.CreateInstance(type,true);
 var library="Assets/23_Production2/Environment/WorldRebuild/Materials/";
 var stone=AssetDatabase.LoadAssetAtPath<Material>(library+"Weathered Paving.mat");var wood=AssetDatabase.LoadAssetAtPath<Material>(library+"Cured Oak.mat");
 var cloth=AssetDatabase.FindAssets("t:Material",new[]{"Assets/06_Environment"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.ToLower().Contains("canvas")||p.ToLower().Contains("linen")||p.ToLower().Contains("lona")).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault()??wood;
 var root=new GameObject("V26 | Windmill of the frontier");root.transform.position=new Vector3(19,0,-16.5f);
 // Tapered masonry with measured lintels, timber braces, roof courses and four lattice sails.
 for(int row=0;row<9;row++)for(int i=0;i<24;i++){
 float y0=row*.5f,y1=y0+.5f,r0=Mathf.Lerp(1.7f,1.28f,y0/4.5f),r1=Mathf.Lerp(1.7f,1.28f,y1/4.5f);
 float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
 Face(stone,new Vector3(Mathf.Cos(a)*r0,y0,Mathf.Sin(a)*r0),new Vector3(Mathf.Cos(a)*r1,y1,Mathf.Sin(a)*r1),new Vector3(Mathf.Cos(b)*r1,y1,Mathf.Sin(b)*r1),new Vector3(Mathf.Cos(b)*r0,y0,Mathf.Sin(b)*r0));
 }
 for(int i=0;i<12;i++){
 float a=i*Mathf.PI/6,b=(i+1)*Mathf.PI/6;
 Beam(wood,new Vector3(Mathf.Cos(a)*1.34f,3.9f,Mathf.Sin(a)*1.34f),new Vector3(Mathf.Cos(b)*1.34f,3.9f,Mathf.Sin(b)*1.34f),.11f,.13f);
 for(int row=0;row<5;row++){
 float y=4.5f+row*.28f;float ra=1.6f*(1-row/5f),rb=1.6f*(1-(row+1)/5f);var p0=new Vector3(Mathf.Cos(a)*ra,y,Mathf.Sin(a)*ra);var p1=new Vector3(Mathf.Cos(b)*ra,y,Mathf.Sin(b)*ra);
 Face(wood,p0,p1,new Vector3(Mathf.Cos(b)*rb,y+.28f,Mathf.Sin(b)*rb),new Vector3(Mathf.Cos(a)*rb,y+.28f,Mathf.Sin(a)*rb));
 }
 }
 Block(wood,new Vector3(0,1,-1.63f),new Vector3(1.05f,2,.13f));
 Beam(wood,new Vector3(-.67f,.1f,-1.68f),new Vector3(-.67f,2.2f,-1.68f),.16f,.19f);
 Beam(wood,new Vector3(.67f,.1f,-1.68f),new Vector3(.67f,2.2f,-1.68f),.16f,.19f);
 Beam(stone,new Vector3(-.8f,2.2f,-1.62f),new Vector3(.8f,2.2f,-1.62f),.23f,.24f);
 for(int i=0;i<5;i++)Block(stone,new Vector3(0,.08f+i*.09f,-2.18f+i*.17f),new Vector3(1.5f,.16f,.42f),.04f);
 var hub=new Vector3(0,4.1f,-1.75f);Beam(wood,hub,hub+Vector3.back*.65f,.25f,.25f);
 for(int blade=0;blade<4;blade++){
 var rot=Quaternion.Euler(0,0,blade*90+34);Vector3 P(float x,float y)=>hub+Vector3.back*.48f+rot*new Vector3(x,y,0);
 Beam(wood,P(0,.22f),P(0,3.1f),.115f,.10f);Beam(wood,P(.72f,.9f),P(.72f,3.1f),.075f,.08f);
 for(int n=0;n<7;n++)Beam(wood,P(-.08f,.9f+n*.34f),P(.78f,.9f+n*.34f),.055f,.055f);
 Face(cloth,P(.06f,.98f),P(.06f,2.95f),P(.65f,2.95f),P(.65f,.98f));
 Face(cloth,P(.65f,.98f),P(.65f,2.95f),P(.06f,2.95f),P(.06f,.98f));
 }
 Call("Save",root.transform,"Measured masonry, cedar roof and lattice sails",Dir+"/Meshes/FrontierMill.asset",true);
 var collider=root.AddComponent<CapsuleCollider>();collider.center=Vector3.up*2.2f;collider.height=4.4f;collider.radius=1.72f;
 var modifier=root.AddComponent<NavMeshModifier>();modifier.overrideArea=true;modifier.area=1;
 var old=GameObject.Find("Rueda y canal del molino");if(old!=null)old.SetActive(false);
 var point=Object.FindObjectsByType<InteractionPoint>().Single(p=>p.FactId==Chapter01Log.Mill);point.transform.position=new Vector3(19,.02f,-19.05f);
 PrefabUtility.SaveAsPrefabAssetAndConnect(root,Dir+"/Prefabs/FrontierWindmill.prefab",InteractionMode.AutomatedAction);
 var surface=Object.FindObjectsByType<NavMeshSurface>().Single(s=>s.name=="Baked Navigation");
 // Build creates private data; existing references/assets are preserved.
 surface.BuildNavMesh();AssetDatabase.CreateAsset(surface.navMeshData,Dir+"/Navigation/VillageFixed.asset");surface.RemoveData();surface.AddData();
 if(NavMesh.SamplePosition(root.transform.position,out _,.3f,NavMesh.AllAreas))throw new Exception("Mill footprint remains walkable");
 if(!NavMesh.SamplePosition(point.transform.position,out var hit,.5f,NavMesh.AllAreas))throw new Exception("Mill interaction unreachable");point.transform.position=hit.position;
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 var data=new{heightMeters=7.2f,towerDiameter=3.4f,door="1.05 x 2m",oldVisualPreserved=old!=null&&!old.activeSelf,point=point.transform.position.ToString(),prefab=Dir+"/Prefabs/FrontierWindmill.prefab"};
 File.WriteAllText("Logs/VisibleFix26/mill-fixed.json",Newtonsoft.Json.JsonConvert.SerializeObject(data));return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}