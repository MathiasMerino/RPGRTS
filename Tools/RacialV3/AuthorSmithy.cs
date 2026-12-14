using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Aethernia;using Object=UnityEngine.Object;
public static class RV3Smithy{
const string Root="Assets/Art/Environments/Aethernia/ProductionFastRacialV3";
static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var up=Path.GetDirectoryName(p).Replace('\\','/');Folder(up);AssetDatabase.CreateFolder(up,Path.GetFileName(p));}
static Mesh Anvil(){
var v=new List<Vector3>();var t=new List<int>();float[] y={0,.06f,.25f,.37f,.47f},w={.22f,.18f,.10f,.26f,.26f},d={.16f,.14f,.08f,.14f,.14f};
for(int ring=0;ring<5;ring++){var points=new[]{new Vector2(-w[ring]+.025f,-d[ring]),new Vector2(w[ring]-.025f,-d[ring]),new Vector2(w[ring],-d[ring]+.025f),new Vector2(w[ring],d[ring]-.025f),new Vector2(w[ring]-.025f,d[ring]),new Vector2(-w[ring]+.025f,d[ring]),new Vector2(-w[ring],d[ring]-.025f),new Vector2(-w[ring],-d[ring]+.025f)};foreach(var p in points)v.Add(new Vector3(p.x,y[ring],p.y));}
for(int ring=0;ring<4;ring++)for(int i=0;i<8;i++){int a=ring*8+i,b=ring*8+(i+1)%8,c=b+8,e=a+8;t.AddRange(new[]{a,e,c,a,c,b});}
for(int i=1;i<7;i++){t.AddRange(new[]{0,i,i+1});t.AddRange(new[]{32,33+i,32+i});}
int at=v.Count;v.AddRange(new[]{new Vector3(.26f,.37f,-.09f),new Vector3(.26f,.47f,-.09f),new Vector3(.26f,.47f,.09f),new Vector3(.26f,.37f,.09f),new Vector3(.55f,.42f,0)});for(int i=0;i<4;i++)t.AddRange(new[]{at+i,at+(i+1)%4,at+4});
var mesh=new Mesh{name="Original modular anvil 0.81m"};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
}
static void Stand(Transform root,string name,Vector3 at,Mesh mesh,Material iron,Material wood,float scale=1){
var station=new GameObject(name).transform;station.SetParent(root,false);station.localPosition=at;station.localScale=Vector3.one*scale;
var support=GameObject.CreatePrimitive(PrimitiveType.Cube);support.name="Reused wood material - work stand";support.transform.SetParent(station,false);support.transform.localPosition=new Vector3(0,.30f,0);support.transform.localScale=new Vector3(.55f,.60f,.45f);Object.DestroyImmediate(support.GetComponent<Collider>());support.GetComponent<Renderer>().sharedMaterial=wood;
var anvil=new GameObject("Original anvil");anvil.transform.SetParent(station,false);anvil.transform.localPosition=Vector3.up*.6f;anvil.AddComponent<MeshFilter>().sharedMesh=mesh;anvil.AddComponent<MeshRenderer>().sharedMaterial=iron;
}
public static object Run(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Stopped clean required");
if(!Application.dataPath.Replace('\\','/').StartsWith("C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/"))throw new Exception("Wrong workspace");
if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=Chapter01Flow.ScenePath)EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
var c=Object.FindAnyObjectByType<WorldConstruction>();var rules=c.Settlement;var library=KingdomVisualLibrary.Shared;
if(rules.Find("smithy")!=null||File.Exists(Root+"/Smithy.prefab"))throw new Exception("Already authored; inspect instead");
Folder(Root);var source=c.VisualBindings.First(b=>b.Id=="workshop"&&b.CultureId=="stonehall").Prefab;string prefabPath=Root+"/Smithy.prefab";
if(!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source),prefabPath))throw new Exception("Copy failed");
AssetDatabase.ImportAsset(prefabPath,ImportAssetOptions.ForceSynchronousImport);
var anvilMesh=Anvil();AssetDatabase.CreateAsset(anvilMesh,Root+"/Anvil.asset");
var human=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman_Visual.prefab");var iron=human.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m!=null&&m.name=="ShieldIron");
var go=PrefabUtility.LoadPrefabContents(prefabPath);
try{
go.name="Herrería modular";var materials=go.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();var wood=materials.FirstOrDefault(m=>m.name.IndexOf("wood",StringComparison.OrdinalIgnoreCase)>=0||m.name.IndexOf("timber",StringComparison.OrdinalIgnoreCase)>=0)??materials.First();
Stand(go.transform,"Smithy work station",new Vector3(.65f,0,-.85f),anvilMesh,iron,wood);
var context=Object.FindAnyObjectByType<VisualWorld06Context>();var bucket=context?.Library?.Find("bucket");if(bucket!=null){var quench=Object.Instantiate(bucket,go.transform,false);quench.name="Quench bucket - reused";quench.transform.localPosition=new Vector3(-.75f,0,-.8f);quench.transform.localScale*=.45f;foreach(var collider in quench.GetComponentsInChildren<Collider>())Object.DestroyImmediate(collider);}
PrefabUtility.SaveAsPrefabAsset(go,prefabPath);
}finally{PrefabUtility.UnloadPrefabContents(go);}
string improvedPath=Root+"/Smithy_Improved.prefab";var improved=PrefabUtility.LoadPrefabContents(prefabPath);
try{
var wood=improved.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m!=null&&m!=iron);foreach(var collider in improved.GetComponentsInChildren<Collider>())Object.DestroyImmediate(collider);
var bucket=improved.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Quench bucket - reused");if(bucket!=null)bucket.localPosition=new Vector3(-.8f,0,.8f);
Stand(improved.transform,"Additional upgraded smithy station",new Vector3(-.75f,0,-.85f),anvilMesh,iron,wood,.72f);improved.name="Herrería mejorada visual";PrefabUtility.SaveAsPrefabAsset(improved,improvedPath);
}finally{PrefabUtility.UnloadPrefabContents(improved);}
var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);var workshop=rules.Find("workshop");rules.Blueprints=rules.Blueprints.Concat(new[]{new SettlementBlueprint("smithy","Herrería",workshop.Gold,workshop.Wood){RequiresCenter=true,Upgradeable=true}}).ToArray();workshop.Title="Aserradero · taller";rules.Find("townhall").Title="Ayuntamiento · centro";EditorUtility.SetDirty(rules);
library.Smithy=prefab;library.Improved=library.Improved.Concat(new[]{new BuildingPrefabBinding{Id="smithy",Prefab=AssetDatabase.LoadAssetAtPath<GameObject>(improvedPath)}}).ToArray();EditorUtility.SetDirty(library);AssetDatabase.SaveAssets();
string icons=Root+"/Resources/Aethernia21/BuildingCards";Folder(icons);string iconPath=icons+"/smithy.png";var preview=new PreviewRenderUtility();Bounds bounds;
try{
var instance=Object.Instantiate(prefab);preview.AddSingleGO(instance);instance.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);var renderers=instance.GetComponentsInChildren<Renderer>();bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
var camera=preview.camera;camera.orthographic=true;camera.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.y)*.65f+.15f;camera.nearClipPlane=.1f;camera.farClipPlane=100;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.08f,.07f,.055f);var delta=new Vector3(5,3.4f,6);camera.transform.SetPositionAndRotation(bounds.center+delta,Quaternion.LookRotation(-delta));preview.lights[0].intensity=1.3f;preview.lights[0].transform.rotation=Quaternion.Euler(40,210,0);preview.lights[1].intensity=.7f;preview.lights[1].transform.rotation=Quaternion.Euler(20,30,0);
preview.BeginStaticPreview(new Rect(0,0,256,256));preview.Render(true);var png=preview.EndStaticPreview();File.WriteAllBytes(iconPath,png.EncodeToPNG());Object.DestroyImmediate(png);
}finally{preview.Cleanup();}
AssetDatabase.ImportAsset(iconPath,ImportAssetOptions.ForceSynchronousImport);var ti=(TextureImporter)AssetImporter.GetAtPath(iconPath);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.mipmapEnabled=false;ti.maxTextureSize=256;ti.SaveAndReimport();
var result=new{rules=AssetDatabase.GetAssetPath(rules),prefab=prefabPath,improved=improvedPath,source=AssetDatabase.GetAssetPath(source),icon=iconPath,buildingTypes=new[]{"townhall","barracks","farm","workshop","smithy","warehouse"},smithyGold=workshop.Gold,smithyWood=workshop.Wood,smithyBounds=bounds.size.ToString(),anvilMeters=anvilMesh.bounds.size.ToString(),baseColliders=prefab.GetComponentsInChildren<Collider>().Length,improvedColliders=AssetDatabase.LoadAssetAtPath<GameObject>(improvedPath).GetComponentsInChildren<Collider>().Length,noSceneRewrite=true,creditsUsed=0};
File.WriteAllText("../LocalProduction/RacialV3/buildings-authored.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
}
}