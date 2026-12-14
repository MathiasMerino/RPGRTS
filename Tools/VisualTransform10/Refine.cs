using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Unity.AI.Navigation;
using Object=UnityEngine.Object;
public static class VisualTransform10Refine
{
    const string Root="Assets/Art/Environments/Aethernia/PictorialSlice10";
    const string ScenePath="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity";
    static IEnumerable<T> InScene<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true));
    static void Check(bool b,string reason){if(!b)throw new InvalidOperationException(reason);}
    static float Ground(Terrain t,float x,float z)=>t.SampleHeight(new Vector3(x,0,z))+t.transform.position.y;
    static bool Inside(Vector3 p)=>p.x>=-30&&p.x<=-2&&p.z>=-19&&p.z<=9;
    static void Folder(string path){if(!AssetDatabase.IsValidFolder(path))AssetDatabase.CreateFolder(Root,Path.GetFileName(path));}
    public static object Apply()
    {
        Check(!Application.isPlaying,"Exit owned Play session first");Check(SceneManager.GetActiveScene().path==ScenePath,"Wrong scene");
        Check(!File.Exists(Root+"/refinement-complete.txt"),"Refinement already saved; do not repeat");
        var sector=InScene<Transform>().First(t=>t.name.StartsWith("VT10 |")).gameObject;
        var terrain=InScene<Terrain>().First(t=>AssetDatabase.GetAssetPath(t.terrainData).StartsWith(Root+"/Terrain/"));
        Folder(Root+"/Meshes");
        // Measured +440 Editor draw calls in R1: combine repeating crop geometry by shared material.
        var cropImporter=(ModelImporter)AssetImporter.GetAtPath(Root+"/Models/LeafCrop_45cm.obj");cropImporter.isReadable=true;cropImporter.SaveAndReimport();
        var cropRoots=sector.GetComponentsInChildren<Transform>().Where(t=>t.name=="LeafCrop_45cm").ToArray();
        var filters=cropRoots.SelectMany(t=>t.GetComponentsInChildren<MeshFilter>()).ToArray();
        var groups=new Dictionary<Material,List<CombineInstance>>();
        foreach(var filter in filters)
        {
            var renderer=filter.GetComponent<MeshRenderer>();
            for(int sub=0;sub<filter.sharedMesh.subMeshCount;sub++)
            {
                var mat=renderer.sharedMaterials[sub];
                if(!groups.ContainsKey(mat))groups[mat]=new List<CombineInstance>();
                groups[mat].Add(new CombineInstance{mesh=filter.sharedMesh,subMeshIndex=sub,transform=sector.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix});
            }
        }
        Check(groups.Count>0,"Crop source meshes absent");
        var combined=new List<CombineInstance>();var mats=new List<Material>();
        foreach(var group in groups)
        {
            var part=new Mesh{indexFormat=IndexFormat.UInt32};part.CombineMeshes(group.Value.ToArray(),true,true);
            combined.Add(new CombineInstance{mesh=part,transform=Matrix4x4.identity});mats.Add(group.Key);
        }
        var mesh=new Mesh{name="VT10 crop plots, two shared materials",indexFormat=IndexFormat.UInt32};
        mesh.CombineMeshes(combined.ToArray(),false,false);mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,Root+"/Meshes/CropsCombined.asset");
        foreach(var c in combined)Object.DestroyImmediate(c.mesh);
        var patch=new GameObject("Cultivos 3D | combined measured repetition");patch.transform.SetParent(sector.transform,false);
        patch.AddComponent<MeshFilter>().sharedMesh=mesh;patch.AddComponent<MeshRenderer>().sharedMaterials=mats.ToArray();
        foreach(var crop in cropRoots)crop.gameObject.SetActive(false);
        // Preserve the old objects in this copy, with originals untouched. Clear roof/plot occlusion.
        var muted=new HashSet<GameObject>();
        foreach(var r in InScene<Renderer>().Where(r=>r.gameObject.activeInHierarchy).ToArray())
        {
            var root=PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject);if(root==null)continue;
            var name=root.name.ToLowerInvariant();
            if(Inside(root.transform.position)&&(name.Contains("tree01")||name.Contains("tree03")||name.Contains("broadleaf")||name.Contains("slender")))
                muted.Add(root);
        }
        foreach(var go in muted)go.SetActive(false);
        var oak=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Aethernia/VillaTripo/World/Roble de ribera.prefab");
        Check(oak!=null,"Original volumetric oak not found");
        var plan=new[]{(-29f,-15f,5.5f),(-29f,-10f,6.2f),(-29.5f,-4f,5.7f),(-29.5f,2f,5.5f),(-28f,8f,6.8f),
            (-24f,8.5f,5.4f),(-20f,8.8f,6.5f),(-6f,-18f,5.4f),(-3f,-14f,5.8f),(-3f,-4f,6.4f)};
        var leafCache=new Dictionary<Material,Material>();
        int number=0;
        foreach(var p in plan)
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(oak);go.name="VT10 roble "+number++;go.transform.SetParent(sector.transform,false);
            go.transform.position=new Vector3(p.Item1,Ground(terrain,p.Item1,p.Item2),p.Item2);go.transform.rotation=Quaternion.Euler(0,number*47,0);
            var renderers=go.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            go.transform.localScale*=p.Item3/Mathf.Max(.01f,bounds.size.y);
            bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            go.transform.position+=Vector3.up*(Ground(terrain,p.Item1,p.Item2)-bounds.min.y);
            foreach(var r in renderers)
            {
                r.sharedMaterials=r.sharedMaterials.Select(m=>{
                    if(!leafCache.TryGetValue(m,out var copy))
                    {
                        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m,out string guid,out long id);
                        copy=new Material(m){name="VT10 native oak "+m.name,enableInstancing=true};
                        if(copy.HasProperty("_BaseColor"))copy.SetColor("_BaseColor",r.name.Contains("Copa")?new Color(.91f,1,.80f):Color.white);
                        AssetDatabase.CreateAsset(copy,Root+"/Materials/Oak_"+guid+"_"+id+".mat");leafCache[m]=copy;
                    }return copy;
                }).ToArray();
            }
            // Physical trunk only, without leaf collision or expensive tree MeshColliders.
            var trunk=go.AddComponent<CapsuleCollider>();trunk.radius=.26f/go.transform.lossyScale.x;
            trunk.height=2.6f/go.transform.lossyScale.y;trunk.center=Vector3.up*(1.3f/go.transform.lossyScale.y);
        }
        var secondary=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Aethernia/VisualIntegration07/Prefabs/tree03.prefab");
        foreach(var p in new[]{new Vector2(-5,8),new Vector2(-29,9)})
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(secondary);go.name="VT10 secondary native species";go.transform.SetParent(sector.transform,false);go.transform.position=new Vector3(p.x,Ground(terrain,p.x,p.y),p.y);
            var rr=go.GetComponentsInChildren<Renderer>();var b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);go.transform.localScale*=5.8f/b.size.y;
            b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);go.transform.position+=Vector3.up*(Ground(terrain,p.x,p.y)-b.min.y);
        }
        var stone=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/stone.mat");
        var texture=AssetDatabase.FindAssets("Stone_Albedo t:Texture2D",new[]{"Assets/06_Environment"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Texture2D>).FirstOrDefault();
        stone.SetColor("_BaseColor",new Color(.48f,.46f,.38f));if(texture!=null)stone.SetTexture("_BaseMap",texture);EditorUtility.SetDirty(stone);
        var water=new Mesh{name="VT10 shallow drainage ribbon"};var vertices=new List<Vector3>();var triangles=new List<int>();var uv=new List<Vector2>();
        for(int i=0;i<=20;i++)
        {
            float x=-28.4f+i*7.1f/20;
            float width=Mathf.Max(.02f,.39f*Mathf.Sin(Mathf.PI*i/20));
            // Original low land along the ditch is approximately at zero; sample beside it.
            float baseY=Ground(terrain,x,-10.3f)-.23f;
            vertices.Add(new Vector3(x,baseY,-9-width));vertices.Add(new Vector3(x,baseY,-9+width));
            uv.Add(new Vector2(i*.35f,0));uv.Add(new Vector2(i*.35f,1));
            if(i<20){int a=i*2;triangles.AddRange(new[]{a,a+1,a+2,a+1,a+3,a+2});}
        }
        water.SetVertices(vertices);water.SetTriangles(triangles,0);water.SetUVs(0,uv);water.RecalculateNormals();water.RecalculateBounds();
        AssetDatabase.CreateAsset(water,Root+"/Meshes/DrainageWater.asset");
        var stream=new GameObject("Canal de drenaje | shallow water, bridge kept");stream.transform.SetParent(sector.transform,false);
        stream.AddComponent<MeshFilter>().sharedMesh=water;stream.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/water.mat");
        int nav=0;
        foreach(var surface in InScene<NavMeshSurface>().Where(s=>s.enabled&&s.gameObject.activeInHierarchy))
        {surface.BuildNavMesh();if(surface.navMeshData!=null)AssetDatabase.CreateAsset(surface.navMeshData,Root+"/Navigation/Refined"+nav+++".asset");}
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        File.WriteAllText(Root+"/refinement-complete.txt","Scoped refinement saved. Do not rerun authoring. Native originals retained; crop geometry combined after measured draw-call increase.");
        AssetDatabase.Refresh();
        return new{cropObjectsCombined=cropRoots.Length,cropMaterialGroups=groups.Count,volumetricOaks=number,oldTreesMutedOnlyInCopy=muted.Count,navigationSurfaces=nav,sourceAssetsChanged=false};
    }
}
