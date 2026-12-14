using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static class VisualIntegration07Evidence
    {
        public const string Folder="Logs/VisualIntegration07";
        [Serializable]sealed class Usage {public string Stage;public Item[] Items;}
        [Serializable]sealed class Item
        {
            public string Id,Prefab,SourceMesh,Material,OriginalMaterial,Path,TextureSources;public int Instances,InFrustum,ChangedPixels,NoisePixels;
        }
        public static void WriteUsage(DemoFlow flow,string stage)
        {
            Directory.CreateDirectory(Folder);
            var library=flow.GetComponent<VisualWorld06Context>().Library;var rows=new List<Item>();
            var sceneObjects=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t=>t.gameObject.scene.IsValid()).ToArray();
            var planes=GeometryUtility.CalculateFrustumPlanes(Camera.main);
            foreach(var entry in library.Pieces)
            {
                var instances=sceneObjects.Where(t=>t.name==entry.Prefab.name||t.name==entry.Prefab.name+"(Clone)").Where(t=>t.gameObject.activeInHierarchy).ToArray();
                var renderers=instances.SelectMany(t=>t.GetComponentsInChildren<Renderer>()).Where(r=>r.enabled&&!r.forceRenderingOff).ToArray();
                var visible=renderers.Where(r=>GeometryUtility.TestPlanesAABB(planes,r.bounds)).ToArray();
                var item=new Item{Id=entry.Id,Prefab=AssetDatabase.GetAssetPath(entry.Prefab),Instances=instances.Length,InFrustum=visible.Length,
                    Path=instances.Length==0?"":VisualWorld06Inspection.Hierarchy(instances[0]),
                    SourceMesh=string.Join(";",entry.Prefab.GetComponentsInChildren<MeshFilter>(true).Where(m=>m.sharedMesh!=null).Select(m=>AssetDatabase.GetAssetPath(m.sharedMesh)).Distinct()),
                    Material=string.Join(";",renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Select(AssetDatabase.GetAssetPath).Distinct())};
                item.OriginalMaterial=string.Join(";",entry.Prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null)
                    .Select(m=>{var path=AssetDatabase.GetAssetPath(m);var id=System.IO.Path.GetFileNameWithoutExtension(path).Replace("Skin-","");
                        var source=id.Length==32?AssetDatabase.GUIDToAssetPath(id):"";return string.IsNullOrEmpty(source)?path:source;}).Distinct());
                item.TextureSources=string.Join(";",entry.Prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null)
                    .SelectMany(m=>m.GetTexturePropertyNames().Select(n=>m.GetTexture(n))).Where(t=>t!=null).Select(AssetDatabase.GetAssetPath).Distinct());
                if(entry.Id=="tree01"||entry.Id=="tree03"||entry.Id=="bush01")
                {
                    var source="Assets/ThirdParty/VisualWorld06/Nature/NatureStarterKit2/Nature/"+entry.Id+".prefab";
                    item.SourceMesh+=";original-baked-subasset="+source;
                    item.OriginalMaterial=string.Join(";",AssetDatabase.LoadAllAssetsAtPath(source).OfType<Material>().Select(m=>source+":"+m.name));
                }
                if(visible.Length>0)
                {
                    var first=ReadFrame();var control=ReadFrame();item.NoisePixels=Difference(first,control);
                    foreach(var r in renderers)r.enabled=false;
                    try{item.ChangedPixels=Difference(control,ReadFrame());}
                    finally{foreach(var r in renderers)r.enabled=true;}
                }
                rows.Add(item);
            }
            File.WriteAllText(Folder+"/"+stage+"-asset-usage.json",JsonUtility.ToJson(new Usage{Stage=stage,Items=rows.ToArray()},true));
        }
        // Same-frame native camera requests; counts include visible surfaces and their shadows. No FPS claim.
        static Color32[] ReadFrame()
        {
            var camera=Camera.main;var target=RenderTexture.GetTemporary(640,360,24);var previous=camera.targetTexture;
            var pixel=new Texture2D(640,360,TextureFormat.RGB24,false);var active=RenderTexture.active;
            try
            {
                camera.targetTexture=target;
                RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;pixel.ReadPixels(new Rect(0,0,640,360),0,0,false);pixel.Apply(false);return pixel.GetPixels32();
            }
            finally{camera.targetTexture=previous;RenderTexture.active=active;Object.DestroyImmediate(pixel);RenderTexture.ReleaseTemporary(target);}
        }
        static int Difference(Color32[] a,Color32[] b)
        {var count=0;for(var i=0;i<a.Length;i++)if(Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b)>9)count++;return count;}
        public static void Ground(string label)
        {
            var lines=new List<string>();
            foreach(var t in Terrain.activeTerrains)
            {
                lines.Add("TERRAIN|"+VisualWorld06Inspection.Hierarchy(t.transform)+"|"+AssetDatabase.GetAssetPath(t.terrainData)+"|alpha="+t.terrainData.alphamapResolution+"|size="+t.terrainData.size);
                for(var i=0;i<t.terrainData.terrainLayers.Length;i++)
                {var layer=t.terrainData.terrainLayers[i];lines.Add(i+"|"+layer.name+"|"+AssetDatabase.GetAssetPath(layer)+"|"+AssetDatabase.GetAssetPath(layer.diffuseTexture)+"|"+layer.diffuseTexture?.width+"|tile="+layer.tileSize+"|normal="+AssetDatabase.GetAssetPath(layer.normalMapTexture));}
            }
            File.WriteAllLines(Folder+"/"+label+"-ground.txt",lines);
        }
        public static void TreeData()
        {
            var lines=new List<string>();
            foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/ThirdParty/VisualWorld06/Nature"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);var all=AssetDatabase.LoadAllAssetsAtPath(path);
                var data=all.FirstOrDefault(o=>o.GetType().Name=="TreeData");
                lines.Add(path+"|meshes="+string.Join(";",all.OfType<Mesh>().Select(m=>m.name+":"+m.vertexCount+":"+m.subMeshCount+":"+m.bounds)));
                if(data!=null)
                {
                    var it=new SerializedObject(data).GetIterator();var n=0;
                    while(n++<3000&&it.Next(true))
                        if(it.propertyType==SerializedPropertyType.ObjectReference&&(it.objectReferenceValue is Material||it.objectReferenceValue is Mesh))
                            lines.Add(it.propertyPath+"|"+it.objectReferenceValue.name);
                }
                foreach(var m in all.OfType<Material>())
                    lines.Add("MAT|"+m.name+"|"+string.Join(";",m.GetTexturePropertyNames().Where(p=>m.GetTexture(p)!=null).Select(p=>p+":"+AssetDatabase.GetAssetPath(m.GetTexture(p)))));
            }
            File.WriteAllLines(Folder+"/tree-material-data.txt",lines);
        }
    }
}
