using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class RV3References{
 static float Height(GameObject go,SkinnedMeshRenderer[] skins){var pts=new System.Collections.Generic.List<Vector3>();foreach(var skin in skins){var mesh=new Mesh();skin.BakeMesh(mesh);pts.AddRange(mesh.vertices.Select(v=>go.transform.InverseTransformPoint(skin.transform.TransformPoint(v))));Object.DestroyImmediate(mesh);}return pts.Max(v=>v.y)-pts.Min(v=>v.y);} public static object Run(){
 if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Stopped clean scene required");
 var rows=new System.Collections.Generic.List<object>();
 foreach(var id in new[]{"WarriorHuman","MageHuman","MonkHuman","ELF_Warrior"}){
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(id=="ELF_Warrior"?"Assets/LocalOnly/Tripo/RacialV3/Staging/ELF_Warrior_Repair/ELF_Warrior_Visual.prefab":"Assets/LocalOnly/Tripo/"+id+"/"+id+"_Visual.prefab");if(prefab==null)throw new Exception(id);
 var preview=new PreviewRenderUtility();preview.camera.orthographic=true;preview.camera.orthographicSize=1.12f;preview.camera.nearClipPlane=.1f;preview.camera.farClipPlane=20;preview.camera.clearFlags=CameraClearFlags.SolidColor;preview.camera.backgroundColor=new Color(.15f,.17f,.19f);
 preview.lights[0].intensity=1.5f;preview.lights[0].transform.rotation=Quaternion.Euler(40,210,0);preview.lights[1].intensity=.8f;preview.lights[1].transform.rotation=Quaternion.Euler(20,30,0);preview.ambientColor=new Color(.35f,.35f,.35f);
 try{
 var go=Object.Instantiate(prefab);preview.AddSingleGO(go);go.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);go.transform.localScale=Vector3.one;
 var visual=go.GetComponent<CharacterVisualModel>();visual.ConfigureContextualEquipment(true);visual.SetCombatPresentation(false);visual.ApplyEquipment(new PrototypeState{Weapon="training-sword",Armour="cloth"});
 foreach(var t in go.GetComponentsInChildren<Transform>(true))if(t.name.IndexOf("shield",StringComparison.OrdinalIgnoreCase)>=0)t.gameObject.SetActive(false);
 var driver=go.GetComponent<HumanoidAnimationDriver>();driver.enabled=false;var a=go.GetComponent<HumanoidVisualRig>().Animator;a.enabled=true;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;a.Rebind();a.SetFloat("Speed",0);a.SetInteger("Locomotion",0);a.Play("Locomotion");a.Update(.1f);
 var skins=go.GetComponentsInChildren<SkinnedMeshRenderer>();var materials=go.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
 foreach(var view in new[]{"front","side","iso"}){
 var center=new Vector3(0,.96f,0);var delta=view=="front"?new Vector3(0,.08f,4):view=="side"?new Vector3(4,.08f,0):new Vector3(3,2.5f,4);
 preview.camera.transform.SetPositionAndRotation(center+delta,Quaternion.LookRotation(-delta));preview.BeginStaticPreview(new Rect(0,0,1024,1024));preview.Render(true);var image=preview.EndStaticPreview();File.WriteAllBytes("../LocalProduction/RacialV3/References/"+id+"-"+view+".png",image.EncodeToPNG());Object.DestroyImmediate(image);
 }
 rows.Add(new{id,avatar=a.avatar.isValid&&a.avatar.isHuman,triangles=skins.Sum(r=>Enumerable.Range(0,r.sharedMesh.subMeshCount).Sum(i=>(long)r.sharedMesh.GetIndexCount(i)/3)),height=Height(go,skins),bones=skins.Max(r=>r.bones.Length),materials=materials.Select(m=>new{name=m.name,shader=m.shader.name,textures=m.GetTexturePropertyNames().Where(k=>m.GetTexture(k)!=null).Select(k=>new{property=k,path=AssetDatabase.GetAssetPath(m.GetTexture(k)),m.GetTexture(k).width,m.GetTexture(k).height}).ToArray()}).ToArray()});
 }finally{preview.Cleanup();}
 }
 File.WriteAllText("../LocalProduction/RacialV3/References/humans.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return rows;
 }
}