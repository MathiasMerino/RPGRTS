using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3ElfVariants{
const string Root="Assets/LocalOnly/Tripo/RacialV3/ElfClasses";
static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path));}
static void SaveMesh(Mesh mesh,string path){var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old==null)AssetDatabase.CreateAsset(mesh,path);else{old.Clear();old.indexFormat=mesh.indexFormat;old.vertices=mesh.vertices;old.normals=mesh.normals;old.tangents=mesh.tangents;old.uv=mesh.uv;old.uv2=mesh.uv2;old.bindposes=mesh.bindposes;old.boneWeights=mesh.boneWeights;old.subMeshCount=mesh.subMeshCount;for(int sub=0;sub<mesh.subMeshCount;sub++)old.SetTriangles(mesh.GetTriangles(sub),sub);old.RecalculateBounds();old.UploadMeshData(false);EditorUtility.SetDirty(old);Object.DestroyImmediate(mesh);}} public static object Run(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Stopped clean required");
if(!Application.dataPath.Replace('\\','/').StartsWith("C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/"))throw new Exception("Wrong workspace");
Folder(Root);var results=new List<object>();
var elf=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab"));
try{
elf.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);var ed=elf.GetComponent<HumanoidAnimationDriver>();ed.enabled=false;var ea=ed.Rig.Animator;ea.cullingMode=AnimatorCullingMode.AlwaysAnimate;ea.runtimeAnimatorController=ed.Profile.Controller;ea.enabled=true;ea.Rebind();ea.SetFloat("Speed",0);ea.SetInteger("Locomotion",0);ea.Play("Locomotion",0,0);ea.Update(.02f);ea.enabled=false;var en=ea.GetBoneTransform(HumanBodyBones.Neck);var es=elf.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.sharedMesh.vertexCount).First();var baked=new Mesh();es.BakeMesh(baked);var ev=baked.vertices;var eu=baked.uv;var eno=baked.normals;var et=baked.triangles;
var weights=es.sharedMesh.boneWeights; Func<int,float> HeadWeight=i=>new[]{(weights[i].boneIndex0,weights[i].weight0),(weights[i].boneIndex1,weights[i].weight1),(weights[i].boneIndex2,weights[i].weight2),(weights[i].boneIndex3,weights[i].weight3)}.Where(w=>es.bones[w.Item1].name=="Head").Sum(w=>w.Item2);var mask=Newtonsoft.Json.JsonConvert.DeserializeObject<float[][]>(File.ReadAllText("../LocalProduction/RacialV3/head-uv-mask.json"));Func<Vector2,string> Key=uv=>Mathf.RoundToInt(uv.x*100000)+":"+Mathf.RoundToInt(uv.y*100000);var headMask=new HashSet<string>(mask.Select(p=>Key(new Vector2(p[0],p[1]))));Func<Vector2,bool> IsHead=uv=>{int x=Mathf.RoundToInt(uv.x*100000),y=Mathf.RoundToInt(uv.y*100000);for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)if(headMask.Contains((x+dx)+":"+(y+dy)))return true;return false;};var ew=ev.Select(p=>es.transform.TransformPoint(p)).ToArray();float top=ew.Max(p=>p.y);
foreach(var cls in new[]{"mage","monk"}){
string path=Root+"/ELF_"+cls+"_Visual.prefab";
var human=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/"+(cls=="mage"?"MageHuman":"MonkHuman")+"/"+(cls=="mage"?"MageHuman":"MonkHuman")+"_Visual.prefab"));
try{
human.name="ELF_"+cls+"_Visual";human.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);var d=human.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=false;
var skins=human.GetComponentsInChildren<SkinnedMeshRenderer>();var points=skins.SelectMany(s=>s.sharedMesh.vertices.Select(p=>s.transform.TransformPoint(p))).ToArray();float oldHeight=points.Max(p=>p.y)-points.Min(p=>p.y);float factor=1.88f/oldHeight;a.transform.localScale*=factor;
a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.runtimeAnimatorController=d.Profile.Controller;a.enabled=true;a.Rebind();a.SetFloat("Speed",0);a.SetInteger("Locomotion",0);a.Play("Locomotion",0,0);a.Update(.02f);a.enabled=false;var neck=a.GetBoneTransform(HumanBodyBones.Neck);var head=a.GetBoneTransform(HumanBodyBones.Head);float cut=neck.position.y+.012f;
int removed=0;
for(int si=0;si<skins.Length;si++){
var skin=skins[si];var original=skin.sharedMesh;var m=Object.Instantiate(original);m.name="ELF_"+cls+"_body_preserved";var shape=new Mesh();skin.BakeMesh(shape);var verts=shape.vertices;var bw=original.boneWeights;
for(int sub=0;sub<m.subMeshCount;sub++){
var tri=m.GetTriangles(sub);var keep=new List<int>();
for(int i=0;i<tri.Length;i+=3){float y=(skin.transform.TransformPoint(verts[tri[i]]).y+skin.transform.TransformPoint(verts[tri[i+1]]).y+skin.transform.TransformPoint(verts[tri[i+2]]).y)/3;
float hw=0;for(int k=0;k<3;k++){var w=bw[tri[i+k]];foreach(var entry in new[]{(w.boneIndex0,w.weight0),(w.boneIndex1,w.weight1),(w.boneIndex2,w.weight2),(w.boneIndex3,w.weight3)})if(skin.bones[entry.Item1].name.IndexOf("Head",StringComparison.OrdinalIgnoreCase)>=0)hw+=entry.Item2;}if(y>cut&&hw/3>.2f){removed++;continue;}keep.Add(tri[i]);keep.Add(tri[i+1]);keep.Add(tri[i+2]);}
m.SetTriangles(keep,sub);
}
m.RecalculateBounds();SaveMesh(m,Root+"/ELF_"+cls+"_Body"+si+".asset");skin.sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/ELF_"+cls+"_Body"+si+".asset");Object.DestroyImmediate(shape);
}
var nv=new List<Vector3>();var nn=new List<Vector3>();var nu=new List<Vector2>();var nt=new List<int>();var map=new Dictionary<int,int>();
float headScale=(1.88f-neck.position.y)/(top-en.position.y);
for(int i=0;i<et.Length;i+=3){
if(!IsHead(eu[et[i]])||!IsHead(eu[et[i+1]])||!IsHead(eu[et[i+2]]))continue;
for(int j=0;j<3;j++){int source=et[i+j];if(!map.TryGetValue(source,out int dest)){
dest=nv.Count;map[source]=dest;nv.Add(head.InverseTransformPoint(neck.position+(ew[source]-en.position)*headScale));nn.Add(head.InverseTransformDirection(es.transform.TransformDirection(eno[source])).normalized);nu.Add(eu[source]);}nt.Add(dest);}
}
var hm=new Mesh{name="ELF_shared_head_"+cls};hm.SetVertices(nv);hm.SetNormals(nn);hm.SetUVs(0,nu);hm.SetTriangles(nt,0);hm.RecalculateBounds();hm.RecalculateTangents();SaveMesh(hm,Root+"/ELF_"+cls+"_Head.asset");
var hgo=new GameObject("Elf head - existing approved mesh");hgo.transform.SetParent(head,false);hgo.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/ELF_"+cls+"_Head.asset");hgo.AddComponent<MeshRenderer>().sharedMaterial=es.sharedMaterial;
var id=human.GetComponent<RacialVisualIdentity>()??human.AddComponent<RacialVisualIdentity>();id.RaceId="elf";id.ClassId=cls;id.HeightMeters=1.88f;id.DerivedFromExisting=true;id.PreserveNativeScale=true;id.ProvisionalFallback=false;
a.enabled=true;d.enabled=true;var model=human.GetComponent<CharacterVisualModel>();model.ApplyEquipment(new PrototypeState{ClassId=cls,Armour="cloth"});model.SetCombatPresentation(false);
if(!CharacterVisualContract.CanUse(human,true,out string why,true))throw new Exception(why);
PrefabUtility.SaveAsPrefabAsset(human,path);results.Add(new{cls,path,removedHeadTriangles=removed,sharedElfHeadTriangles=nt.Count/3,bodyHeightScale=factor,headScale,neckY=neck.position.y,elfNeckY=en.position.y,usesExistingHumanClassRig=true,creditsSpent=0});
}finally{Object.DestroyImmediate(human);}
}
Object.DestroyImmediate(baked);
}finally{Object.DestroyImmediate(elf);}
AssetDatabase.SaveAssets();File.WriteAllText("../LocalProduction/RacialV3/elf-classes.json",Newtonsoft.Json.JsonConvert.SerializeObject(results,Newtonsoft.Json.Formatting.Indented));return results;
}
}