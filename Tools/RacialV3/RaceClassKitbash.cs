using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3RaceClasses{
const string Root="Assets/LocalOnly/Tripo/RacialV3/RaceClasses";
static string N(string n)=>n.Replace("_","").Replace(" ","").Replace("Little","Pinky").ToLowerInvariant();
static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var up=Path.GetDirectoryName(p).Replace('\\','/');Folder(up);AssetDatabase.CreateFolder(up,Path.GetFileName(p));}
static void Init(GameObject go,HumanoidAnimationProfile profile){var d=go.GetComponent<HumanoidAnimationDriver>();d.Configure(d.Rig,profile);d.enabled=false;var a=d.Rig.Animator;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.enabled=true;a.Rebind();a.SetFloat("Speed",0);a.SetFloat("GaitRate",1);a.SetInteger("Locomotion",0);a.Play("Locomotion",0,0);a.Update(.02f);}
static IEnumerable<(int i,float w)> Weights(BoneWeight b){if(b.weight0>0)yield return(b.boneIndex0,b.weight0);if(b.weight1>0)yield return(b.boneIndex1,b.weight1);if(b.weight2>0)yield return(b.boneIndex2,b.weight2);if(b.weight3>0)yield return(b.boneIndex3,b.weight3);}
static float Sum(BoneWeight b,Transform[] bones,Func<string,bool> match)=>Weights(b).Where(w=>match(N(bones[w.i].name))).Sum(w=>w.w);
static Mesh Compact(Mesh source,List<int>[] tris,Vector3[] vertices,Vector3[] normals,BoneWeight[] weights,Matrix4x4[] bindposes){
var used=tris.SelectMany(t=>t).Distinct().ToArray();var map=used.Select((old,at)=>(old,at)).ToDictionary(x=>x.old,x=>x.at);var uv=source.uv;var m=new Mesh{name=source.name+"_racial_fitted"};m.vertices=used.Select(i=>vertices[i]).ToArray();if(normals.Length==vertices.Length)m.normals=used.Select(i=>normals[i]).ToArray();m.uv=used.Select(i=>uv[i]).ToArray();m.boneWeights=used.Select(i=>weights[i]).ToArray();m.bindposes=bindposes;m.subMeshCount=tris.Length;
for(int s=0;s<tris.Length;s++)m.SetTriangles(tris[s].Select(i=>map[i]).ToArray(),s);
if(normals.Length!=vertices.Length)m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
}
static Transform Tail(Transform bone,Dictionary<string,Transform> all){
string n=N(bone.name),target=null;
foreach(var pair in new[]{("hips","spine"),("upperchest","neck"),("chest","upperchest"),("spine","chest"),("neck","head"),("head","headend"),("upperarm","lowerarm"),("lowerarm","hand"),("shoulder","upperarm"),("upperleg","lowerleg"),("lowerleg","foot"),("foot","toes"),("toes","toesend")})if(n.EndsWith(pair.Item1)){target=n.Substring(0,n.Length-pair.Item1.Length)+pair.Item2;break;}
if(target!=null&&all.TryGetValue(target,out var b))return b;return bone.Cast<Transform>().FirstOrDefault(t=>all.ContainsKey(N(t.name)));
}
static Quaternion Frame(Transform bone,Dictionary<string,Transform> all,out float length){var tail=Tail(bone,all);Vector3 v=tail!=null?tail.position-bone.position:bone.parent!=null?(bone.position-bone.parent.position)*.4f:Vector3.up*.05f;length=Mathf.Max(.008f,v.magnitude);if(v.sqrMagnitude<.000001f)v=Vector3.up;var up=Mathf.Abs(Vector3.Dot(v.normalized,Vector3.forward))>.9f?Vector3.up:Vector3.forward;return Quaternion.LookRotation(v,up);}
static GameObject CopyEquipment(GameObject source,Transform srcBone,Transform dstBone,Dictionary<string,Transform> srcBones,Dictionary<string,Transform> dstBones,float scale){
var go=Object.Instantiate(source);go.name=source.name+" - reused";var sf=N(srcBone.name).EndsWith("hand")?Palm(srcBone,srcBones):Frame(srcBone,srcBones,out _);var df=N(dstBone.name).EndsWith("hand")?Palm(dstBone,dstBones):Frame(dstBone,dstBones,out _);var rotation=df*Quaternion.Inverse(sf);var worldScale=source.transform.lossyScale*scale;go.transform.SetParent(dstBone,false);go.transform.SetPositionAndRotation(dstBone.position+rotation*(source.transform.position-srcBone.position)*scale,rotation*source.transform.rotation);var ps=dstBone.lossyScale;go.transform.localScale=new Vector3(worldScale.x/ps.x,worldScale.y/ps.y,worldScale.z/ps.z);foreach(var c in go.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);return go;
}
public static object Run(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Stopped clean required");
if(!Application.dataPath.Replace('\\','/').StartsWith("C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/"))throw new Exception("Wrong workspace");
Folder(Root);var report=new List<object>();
foreach(string race in new[]{"dwarf","orc"})foreach(string cls in new[]{"warrior","mage","monk"}){
string folder=Root+"/"+race+"_"+cls;Folder(folder);string prefabPath=folder+"/"+race+"_"+cls+"_Visual.prefab";if(File.Exists(prefabPath)){report.Add(new{race,cls,status="Existing preserved"});continue;}
var target=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/RacialV3/Bases/"+race.ToUpper()+"/"+race+"_Base_Visual.prefab"));
string human=cls=="warrior"?"WarriorHuman":cls=="mage"?"MageHuman":"MonkHuman";var source=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/"+human+"/"+human+"_Visual.prefab"));
try{
target.name=race+"_"+cls+"_Visual";target.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);source.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
var profile=source.GetComponent<HumanoidAnimationDriver>().Profile;Init(source,profile);Init(target,profile);var sa=source.GetComponent<HumanoidVisualRig>().Animator;var da=target.GetComponent<HumanoidVisualRig>().Animator;
var srcAll=sa.GetComponentsInChildren<Transform>(true).GroupBy(t=>N(t.name)).ToDictionary(g=>g.Key,g=>g.First());var dstAll=da.GetComponentsInChildren<Transform>(true).GroupBy(t=>N(t.name)).ToDictionary(g=>g.Key,g=>g.First());
var boneNames=source.GetComponentsInChildren<SkinnedMeshRenderer>().SelectMany(s=>s.bones).Select(t=>N(t.name)).Distinct().Where(n=>dstAll.ContainsKey(n)).ToArray();var bones=boneNames.Select(n=>dstAll[n]).ToArray();var indices=boneNames.Select((n,i)=>(n,i)).ToDictionary(x=>x.n,x=>x.i);
float height=target.GetComponent<RacialVisualIdentity>().HeightMeters;float shoulderRatio=Vector3.Distance(da.GetBoneTransform(HumanBodyBones.LeftUpperArm).position,da.GetBoneTransform(HumanBodyBones.RightUpperArm).position)/Vector3.Distance(sa.GetBoneTransform(HumanBodyBones.LeftUpperArm).position,sa.GetBoneTransform(HumanBodyBones.RightUpperArm).position);float cross=Mathf.Clamp(shoulderRatio,.65f,1.8f);
int baseTriangles=0,clothTriangles=0;
foreach(var skin in target.GetComponentsInChildren<SkinnedMeshRenderer>()){
var mesh=skin.sharedMesh;var weights=mesh.boneWeights;var tris=new List<int>[mesh.subMeshCount];
for(int s=0;s<tris.Length;s++){tris[s]=new List<int>();var all=mesh.GetTriangles(s);for(int i=0;i<all.Length;i+=3){
float head=0,hand=0,arm=0;for(int k=0;k<3;k++){var w=weights[all[i+k]];head+=Sum(w,skin.bones,n=>n=="head"||n=="neck");hand+=Sum(w,skin.bones,n=>n.Contains("hand")||n.Contains("thumb")||n.Contains("index")||n.Contains("middle")||n.Contains("ring")||n.Contains("pinky"));arm+=Sum(w,skin.bones,n=>n.EndsWith("upperarm"));}
if(head/3>.35f||hand/3>.35f||(cls=="monk"&&arm/3>.35f)){tris[s].Add(all[i]);tris[s].Add(all[i+1]);tris[s].Add(all[i+2]);}
}}
var kept=Compact(mesh,tris,mesh.vertices,mesh.normals,weights,mesh.bindposes);baseTriangles+=tris.Sum(t=>t.Count/3);AssetDatabase.CreateAsset(kept,folder+"/NativeHeadHands.asset");skin.sharedMesh=kept;
}
int skinIndex=0;
foreach(var srcSkin in source.GetComponentsInChildren<SkinnedMeshRenderer>()){
var original=srcSkin.sharedMesh;var baked=new Mesh();srcSkin.BakeMesh(baked);var v=baked.vertices;var normal=baked.normals;var weights=original.boneWeights;var tris=new List<int>[original.subMeshCount];
for(int s=0;s<tris.Length;s++){tris[s]=new List<int>();var all=original.GetTriangles(s);for(int i=0;i<all.Length;i+=3){
float head=0,hand=0,arm=0;for(int k=0;k<3;k++){var w=weights[all[i+k]];head+=Sum(w,srcSkin.bones,n=>n=="head");hand+=Sum(w,srcSkin.bones,n=>n.Contains("hand")||n.Contains("thumb")||n.Contains("index")||n.Contains("middle")||n.Contains("ring")||n.Contains("pinky"));arm+=Sum(w,srcSkin.bones,n=>n.EndsWith("upperarm"));}
if(head/3>.2f||hand/3>.15f||(cls=="monk"&&arm/3>.45f))continue;tris[s].Add(all[i]);tris[s].Add(all[i+1]);tris[s].Add(all[i+2]);
}}
var sf=new Quaternion[srcSkin.bones.Length];var df=new Quaternion[sf.Length];var lengths=new float[sf.Length];var dst=new Transform[sf.Length];var mapped=new int[sf.Length];
for(int i=0;i<sf.Length;i++){string key=N(srcSkin.bones[i].name);if(!dstAll.TryGetValue(key,out dst[i]))dst[i]=da.GetBoneTransform(HumanBodyBones.Hips);sf[i]=Frame(srcSkin.bones[i],srcAll,out float sl);df[i]=Frame(dst[i],dstAll,out float dl);lengths[i]=Mathf.Clamp(dl/sl,.25f,2.5f);mapped[i]=indices.TryGetValue(key,out int at)?at:indices[N(da.GetBoneTransform(HumanBodyBones.Hips).name)];}
var nv=new Vector3[v.Length];var nn=new Vector3[v.Length];var nw=new BoneWeight[v.Length];
for(int i=0;i<v.Length;i++){Vector3 point=srcSkin.transform.TransformPoint(v[i]),norm=srcSkin.transform.TransformDirection(normal[i]),p=Vector3.zero,n=Vector3.zero;
foreach(var w in Weights(weights[i])){Vector3 local=Quaternion.Inverse(sf[w.i])*(point-srcSkin.bones[w.i].position);local=new Vector3(local.x*cross,local.y*cross,local.z*lengths[w.i]);p+=(dst[w.i].position+df[w.i]*local)*w.w;n+=(df[w.i]*Quaternion.Inverse(sf[w.i])*norm)*w.w;}
nv[i]=target.transform.InverseTransformPoint(p);nn[i]=target.transform.InverseTransformDirection(n).normalized;var old=weights[i];old.boneIndex0=mapped[old.boneIndex0];old.boneIndex1=mapped[old.boneIndex1];old.boneIndex2=mapped[old.boneIndex2];old.boneIndex3=mapped[old.boneIndex3];nw[i]=old;
}
var bind=bones.Select(b=>b.worldToLocalMatrix*target.transform.localToWorldMatrix).ToArray();var fitted=Compact(original,tris,nv,nn,nw,bind);fitted.name=race+"_"+cls+"_costume";clothTriangles+=tris.Sum(t=>t.Count/3);AssetDatabase.CreateAsset(fitted,folder+"/Costume"+skinIndex+".asset");var node=new GameObject("Fitted existing "+cls+" costume");node.transform.SetParent(target.transform,false);var skin=node.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=fitted;skin.sharedMaterials=srcSkin.sharedMaterials;skin.bones=bones;skin.rootBone=da.GetBoneTransform(HumanBodyBones.Hips);skin.quality=SkinQuality.Bone4;skin.updateWhenOffscreen=false;skinIndex++;Object.DestroyImmediate(baked);
}
var srcModel=source.GetComponent<CharacterVisualModel>();var model=target.GetComponent<CharacterVisualModel>();var bindings=new List<EquipmentVisualBinding>();var so=new SerializedObject(srcModel);var array=so.FindProperty("bindings");float equipScale=Mathf.Clamp(height/1.8f,.72f,1.1f);
for(int i=0;i<array.arraySize;i++){var item=array.GetArrayElementAtIndex(i);var visual=item.FindPropertyRelative("Visual").objectReferenceValue as GameObject;if(visual==null)continue;var sb=visual.transform.parent;while(sb!=null&&!dstAll.ContainsKey(N(sb.name)))sb=sb.parent;if(sb==null)continue;var db=dstAll[N(sb.name)];var clone=CopyEquipment(visual,sb,db,srcAll,dstAll,equipScale);
bindings.Add(new EquipmentVisualBinding{Slot=(VisualEquipmentSlot)item.FindPropertyRelative("Slot").enumValueIndex,Source=(EquipmentStateSource)item.FindPropertyRelative("Source").enumValueIndex,ItemId=item.FindPropertyRelative("ItemId").stringValue,Visual=clone});
}
if(cls=="warrior"){var shield=source.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="RoundShield");if(shield!=null){var copy=CopyEquipment(shield.gameObject,sa.GetBoneTransform(HumanBodyBones.LeftHand),da.GetBoneTransform(HumanBodyBones.LeftHand),srcAll,dstAll,equipScale);bindings.Add(new EquipmentVisualBinding{Slot=VisualEquipmentSlot.Accessory,Source=EquipmentStateSource.Armour,ItemId="cloth",Visual=copy});}}
model.ConfigureBindings(bindings.ToArray());model.ConfigureContextualEquipment(srcModel.ContextualEquipment);var identity=target.GetComponent<RacialVisualIdentity>();identity.ClassId=cls;identity.DerivedFromExisting=true;
var driver=target.GetComponent<HumanoidAnimationDriver>();driver.enabled=true;model.ApplyEquipment(new PrototypeState{ClassId=cls,Weapon=cls=="warrior"?"training-sword":"",Armour="cloth"});model.SetCombatPresentation(false);
if(!CharacterVisualContract.CanUse(target,true,out var why,true))throw new Exception(race+" "+cls+" "+why);PrefabUtility.SaveAsPrefabAsset(target,prefabPath);report.Add(new{race,cls,prefabPath,baseTriangles,clothTriangles,crossSectionFit=cross,height,sourceRig="Native Tripo "+race+" 67 bones, Humanoid",equipmentBindings=bindings.Count});
}finally{Object.DestroyImmediate(target);Object.DestroyImmediate(source);}
}
AssetDatabase.SaveAssets();File.WriteAllText("../LocalProduction/RacialV3/race-class-kitbash.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));return report;
}

static void UpdateMesh(Mesh m,string path){var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);old.Clear();old.indexFormat=m.indexFormat;old.vertices=m.vertices;old.normals=m.normals;old.tangents=m.tangents;old.uv=m.uv;old.bindposes=m.bindposes;old.boneWeights=m.boneWeights;old.subMeshCount=m.subMeshCount;for(int s=0;s<m.subMeshCount;s++)old.SetTriangles(m.GetTriangles(s),s);old.RecalculateBounds();old.UploadMeshData(false);EditorUtility.SetDirty(old);Object.DestroyImmediate(m);}
static Quaternion Palm(Transform hand,Dictionary<string,Transform> all){var a=hand.GetComponentInParent<Animator>();var args=new object[]{a,N(hand.name).StartsWith("right"),null,null,null};typeof(Aethernia.Editor.Characters.TripoWarriorPipeline).GetMethod("HandFrame",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,args);return Quaternion.LookRotation((Vector3)args[4],(Vector3)args[2]);}
public static object Patch(){
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Stopped clean required");var report=new List<object>();
foreach(string race in new[]{"dwarf","orc"})foreach(string cls in new[]{"warrior","mage","monk"}){
string folder=Root+"/"+race+"_"+cls,path=folder+"/"+race+"_"+cls+"_Visual.prefab";var go=PrefabUtility.LoadPrefabContents(path);
try{
var driver=go.GetComponent<HumanoidAnimationDriver>();Init(go,driver.Profile);var a=driver.Rig.Animator;
var native=go.GetComponentsInChildren<SkinnedMeshRenderer>().First(s=>AssetDatabase.GetAssetPath(s.sharedMesh).EndsWith("NativeHeadHands.asset"));
var raw=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/RacialV3/Bases/"+race.ToUpper()+"/"+race+"_Base_Visual.prefab").GetComponentsInChildren<SkinnedMeshRenderer>().First();var m=raw.sharedMesh;var bw=m.boneWeights;var keep=new List<int>[m.subMeshCount];
for(int sub=0;sub<keep.Length;sub++){keep[sub]=new List<int>();var ts=m.GetTriangles(sub);for(int i=0;i<ts.Length;i+=3){float weight=0;for(int k=0;k<3;k++)weight+=Sum(bw[ts[i+k]],raw.bones,n=>n=="head"||n=="neck"||n.Contains("hand")||n.Contains("thumb")||n.Contains("index")||n.Contains("middle")||n.Contains("ring")||n.Contains("pinky")||n.EndsWith("lowerarm")||n.Contains("lowerleg")||n.Contains("foot")||n.Contains("toes")||(cls=="monk"&&n.EndsWith("upperarm")));if(weight/3>.30f){keep[sub].Add(ts[i]);keep[sub].Add(ts[i+1]);keep[sub].Add(ts[i+2]);}}}
var next=Compact(m,keep,m.vertices,m.normals,bw,m.bindposes);UpdateMesh(next,AssetDatabase.GetAssetPath(native.sharedMesh));
int removed=0;
foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s=>s!=native)){
var mesh=skin.sharedMesh;var weights=mesh.boneWeights;var arrays=new List<int>[mesh.subMeshCount];Texture2D sample=null;
if(cls=="monk"){var rt=RenderTexture.GetTemporary(256,256,0);var before=RenderTexture.active;Graphics.Blit(skin.sharedMaterial.GetTexture("_BaseMap"),rt);RenderTexture.active=rt;sample=new Texture2D(256,256,TextureFormat.RGB24,false);sample.ReadPixels(new Rect(0,0,256,256),0,0);sample.Apply();RenderTexture.active=before;RenderTexture.ReleaseTemporary(rt);}
var uv=mesh.uv;
for(int sub=0;sub<arrays.Length;sub++){arrays[sub]=new List<int>();var ts=mesh.GetTriangles(sub);for(int i=0;i<ts.Length;i+=3){float lower=0,arm=0;for(int k=0;k<3;k++){lower+=Sum(weights[ts[i+k]],skin.bones,n=>n.Contains("lowerleg")||n.Contains("foot")||n.Contains("toes"));arm+=Sum(weights[ts[i+k]],skin.bones,n=>n.Contains("arm"));}
bool bare=false;if(sample!=null&&arm/3>.25f){var at=(uv[ts[i]]+uv[ts[i+1]]+uv[ts[i+2]])/3;var color=sample.GetPixelBilinear(at.x,at.y);Color.RGBToHSV(color,out float hue,out float sat,out float value);bare=hue>.02f&&hue<.075f&&sat>.20f&&sat<.60f&&value>.25f&&value<.78f;}
if(lower/3>.45f||bare){removed++;continue;}arrays[sub].Add(ts[i]);arrays[sub].Add(ts[i+1]);arrays[sub].Add(ts[i+2]);}}
var altered=Compact(mesh,arrays,mesh.vertices,mesh.normals,weights,mesh.bindposes);UpdateMesh(altered,AssetDatabase.GetAssetPath(mesh));if(sample!=null)Object.DestroyImmediate(sample);
}
if(cls=="warrior"){
var source=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/WarriorHuman/WarriorHuman_Visual.prefab"));try{
Init(source,source.GetComponent<HumanoidAnimationDriver>().Profile);var sa=source.GetComponent<HumanoidVisualRig>().Animator;var srcAll=sa.GetComponentsInChildren<Transform>(true).GroupBy(t=>N(t.name)).ToDictionary(g=>g.Key,g=>g.First());var dstAll=a.GetComponentsInChildren<Transform>(true).GroupBy(t=>N(t.name)).ToDictionary(g=>g.Key,g=>g.First());
var model=go.GetComponent<CharacterVisualModel>();var so=new SerializedObject(model);var old=so.FindProperty("bindings");for(int i=0;i<old.arraySize;i++){var obj=old.GetArrayElementAtIndex(i).FindPropertyRelative("Visual").objectReferenceValue as GameObject;if(obj!=null)Object.DestroyImmediate(obj);}
var sourceModel=new SerializedObject(source.GetComponent<CharacterVisualModel>());var bs=sourceModel.FindProperty("bindings");GameObject sword=null;
for(int i=0;i<bs.arraySize;i++){var e=bs.GetArrayElementAtIndex(i);if(e.FindPropertyRelative("ItemId").stringValue=="training-sword")sword=e.FindPropertyRelative("Visual").objectReferenceValue as GameObject;}
var bindings=new List<EquipmentVisualBinding>();float scale=Mathf.Clamp(go.GetComponent<RacialVisualIdentity>().HeightMeters/1.8f,.72f,1.1f);
var swordCopy=CopyEquipment(sword,sa.GetBoneTransform(HumanBodyBones.RightHand),a.GetBoneTransform(HumanBodyBones.RightHand),srcAll,dstAll,scale);bindings.Add(new EquipmentVisualBinding{Slot=VisualEquipmentSlot.Weapon,Source=EquipmentStateSource.Weapon,ItemId="training-sword",Visual=swordCopy});
var shield=source.GetComponentsInChildren<Transform>(true).First(t=>t.name=="RoundShield");var shieldCopy=CopyEquipment(shield.gameObject,sa.GetBoneTransform(HumanBodyBones.LeftHand),a.GetBoneTransform(HumanBodyBones.LeftHand),srcAll,dstAll,scale);bindings.Add(new EquipmentVisualBinding{Slot=VisualEquipmentSlot.Accessory,Source=EquipmentStateSource.Armour,ItemId="cloth",Visual=shieldCopy});
model.ConfigureBindings(bindings.ToArray());model.ConfigureAnchor(a.GetBoneTransform(HumanBodyBones.RightHand));model.ConfigureContextualEquipment(true);
}finally{Object.DestroyImmediate(source);}
}
driver.enabled=true;var visual=go.GetComponent<CharacterVisualModel>();visual.ApplyEquipment(new PrototypeState{ClassId=cls,Weapon=cls=="warrior"?"training-sword":"",Armour="cloth"});visual.SetCombatPresentation(false);PrefabUtility.SaveAsPrefabAsset(go,path);report.Add(new{race,cls,nativeFeetAndForearms=true,removedForeignLowerLegAndSkinTriangles=removed});
}finally{PrefabUtility.UnloadPrefabContents(go);}
}
AssetDatabase.SaveAssets();File.WriteAllText("../LocalProduction/RacialV3/race-class-patch.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));return report;
}


public static object Clearance(){
if(Application.isPlaying)throw new Exception("Stopped required");int changed=0;
foreach(string race in new[]{"dwarf","orc"})foreach(string cls in new[]{"warrior","mage","monk"}){
string path=Root+"/"+race+"_"+cls+"/"+race+"_"+cls+"_Visual.prefab";var go=PrefabUtility.LoadPrefabContents(path);
try{
var d=go.GetComponent<HumanoidAnimationDriver>();Init(go,d.Profile);var a=d.Rig.Animator;var native=go.GetComponentsInChildren<SkinnedMeshRenderer>().First(s=>AssetDatabase.GetAssetPath(s.sharedMesh).EndsWith("NativeHeadHands.asset"));var baked=new Mesh();native.BakeMesh(baked);var nverts=baked.vertices;var nweights=native.sharedMesh.boneWeights;
foreach(bool right in new[]{false,true}){
var elbow=a.GetBoneTransform(right?HumanBodyBones.RightLowerArm:HumanBodyBones.LeftLowerArm);var hand=a.GetBoneTransform(right?HumanBodyBones.RightHand:HumanBodyBones.LeftHand);var axis=hand.position-elbow.position;float len=axis.magnitude;axis/=len;var radii=new float[8];
for(int i=0;i<nverts.Length;i++){float weight=Sum(nweights[i],native.bones,n=>n==(right?"rightlowerarm":"leftlowerarm"));if(weight<.3f)continue;var p=native.transform.TransformPoint(nverts[i]);float t=Vector3.Dot(p-elbow.position,axis)/len;if(t<-.1f||t>1.15f)continue;var closest=elbow.position+axis*(t*len);int bin=Mathf.Clamp(Mathf.FloorToInt(t*8),0,7);radii[bin]=Mathf.Max(radii[bin],Vector3.Distance(p,closest));}
for(int i=0;i<8;i++)if(radii[i]<.015f)radii[i]=radii.Max();
foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s=>s!=native)){
var m=skin.sharedMesh;var v=m.vertices;var w=m.boneWeights;bool any=false;
for(int i=0;i<v.Length;i++){float weight=Sum(w[i],skin.bones,n=>n==(right?"rightlowerarm":"leftlowerarm"));if(weight<.35f)continue;var p=skin.transform.TransformPoint(v[i]);float t=Vector3.Dot(p-elbow.position,axis)/len;if(t<-.05f||t>1.05f)continue;var closest=elbow.position+axis*(t*len);var radial=p-closest;float radius=radial.magnitude;int bin=Mathf.Clamp(Mathf.FloorToInt(t*8),0,7);float desired=radii[bin]+.007f;if(radius>.001f&&radius<desired){v[i]=skin.transform.InverseTransformPoint(closest+radial*(desired/radius));changed++;any=true;}}
if(any){m.vertices=v;m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();m.UploadMeshData(false);EditorUtility.SetDirty(m);}
}
}
Object.DestroyImmediate(baked);
}finally{PrefabUtility.UnloadPrefabContents(go);}
}
AssetDatabase.SaveAssets();return new{adjustedCostumeVertices=changed,rule="Native forearm envelopes with 7mm cloth clearance, original weights/UV/PBR retained"};
}


public static object RestoreWraps(){
if(Application.isPlaying)throw new Exception("Stopped required");int restored=0;
foreach(string race in new[]{"dwarf","orc"}){
string folder=Root+"/"+race+"_monk",path=folder+"/"+race+"_monk_Visual.prefab";var go=PrefabUtility.LoadPrefabContents(path);
try{
var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>().First(s=>AssetDatabase.GetAssetPath(s.sharedMesh).EndsWith("Costume0.asset"));
string backup="../LocalBackups/20261127T143232Z-manual-120e9d/ProyectoRPGRTS/"+folder+"/Costume0.asset";var objects=UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget(Path.GetFullPath(backup));var mesh=objects.OfType<Mesh>().FirstOrDefault();if(mesh==null)throw new Exception("Backup mesh missing");
var weights=mesh.boneWeights;var arrays=new List<int>[mesh.subMeshCount];
for(int sub=0;sub<arrays.Length;sub++){arrays[sub]=new List<int>();var ts=mesh.GetTriangles(sub);for(int i=0;i<ts.Length;i+=3){float lower=0;for(int k=0;k<3;k++)lower+=Sum(weights[ts[i+k]],skin.bones,n=>n.Contains("lowerleg")||n.Contains("foot")||n.Contains("toes"));if(lower/3>.45f)continue;arrays[sub].Add(ts[i]);arrays[sub].Add(ts[i+1]);arrays[sub].Add(ts[i+2]);}}
var restoredMesh=Compact(mesh,arrays,mesh.vertices,mesh.normals,weights,mesh.bindposes);UpdateMesh(restoredMesh,AssetDatabase.GetAssetPath(skin.sharedMesh));foreach(var obj in objects)Object.DestroyImmediate(obj);restored++;
}finally{PrefabUtility.UnloadPrefabContents(go);}
}
AssetDatabase.SaveAssets();return new{restoredMonkWrapMeshes=restored,preservedNativeBoots=true,noTextureChanges=true};
}

}