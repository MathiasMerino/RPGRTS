using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3Strain{
public static object Run(){
var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab"));
try{var d=go.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();
var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.sharedMesh.vertexCount).First();var mesh=skin.sharedMesh;var rest=mesh.vertices;var tris=mesh.triangles;var weights=mesh.boneWeights;
var list=new List<object>();
foreach(var state in new[]{"Run","Defeat"}){
a.SetFloat("Speed",state=="Run"?4.6f:0);a.SetInteger("Locomotion",state=="Run"?2:0);a.SetFloat("GaitRate",1);a.Play(state=="Run"?"Locomotion":state,0,.45f);a.Update(.02f);
var baked=new Mesh();skin.BakeMesh(baked);var pose=baked.vertices;
var rows=new List<(float ratio,int i,int j)>();
for(int k=0;k<tris.Length;k+=3)for(int e=0;e<3;e++){int i=tris[k+e],j=tris[k+(e+1)%3];float before=(rest[i]-rest[j]).magnitude;if(before>.001f)rows.Add(((pose[i]-pose[j]).magnitude/before,i,j));}
foreach(var item in rows.OrderByDescending(x=>x.ratio).Take(18)){
Func<int,object> v=i=>new{index=i,uv=mesh.uv[i].ToString("F6"),rest=rest[i].ToString("F4"),bindWorld=go.transform.InverseTransformPoint(skin.transform.TransformPoint(rest[i])).ToString("F4"),posed=pose[i].ToString("F4"),weights=new[]{(weights[i].boneIndex0,weights[i].weight0),(weights[i].boneIndex1,weights[i].weight1),(weights[i].boneIndex2,weights[i].weight2),(weights[i].boneIndex3,weights[i].weight3)}.Where(w=>w.Item2>.001).Select(w=>new{bone=skin.bones[w.Item1].name,weight=w.Item2}).ToArray()};
list.Add(new{state,ratio=item.ratio,a=v(item.i),b=v(item.j)});
}Object.DestroyImmediate(baked);
}
File.WriteAllText("../LocalProduction/RacialV3/strain-audit.json",Newtonsoft.Json.JsonConvert.SerializeObject(list,Newtonsoft.Json.Formatting.Indented));return list.Take(3).ToArray();
}finally{Object.DestroyImmediate(go);}
}
}