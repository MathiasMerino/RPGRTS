using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static partial class VisualWorld06Author
    {
        public const string Root="Assets/Art/Environments/Aethernia/VisualWorld06";
        public const string Comparison="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Comparison_06.unity";
        private static readonly Dictionary<Material,Material> mats=new();
        private static string V="Assets/ThirdParty/VisualWorld06/Viking/Viking Village/";
        private static string P="Assets/ThirdParty/VisualWorld06/Pagan/Charttyp/Stylized fantasy pagan village/";
        public static void BuildLibrary()
        {
            if(AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset")!=null){Debug.Log("P2_VWE06_LIBRARY_PRESERVED");return;}
            EnvironmentMaterials.Folder(Root+"/Prefabs");EnvironmentMaterials.Folder(Root+"/Materials");
            var pieces=new List<VisualArt06Entry>();
            Add("house-pagan",P+"Prefabs/House_1.prefab");
            Add("house-viking",V+"Prefabs/Buildings/pf_build_small_house_01.prefab");
            Add("hall-viking",V+"Prefabs/Buildings/pf_build_bighouse_02.prefab");
            Add("barrel",V+"Prefabs/Props/pf_barrel_01.prefab");
            Add("bucket",V+"Prefabs/Props/pf_buckets_01.prefab");
            Add("logpile",V+"Prefabs/Props/pf_logpile_01.prefab");
            Add("rock",V+"Prefabs/Props/pf_boulder_01.prefab");
            Add("rock-small",V+"Prefabs/Props/pf_boulder_02_025.prefab");
            Add("pillar",V+"Prefabs/Props/pf_pillar_03.prefab");
            Add("fern",V+"Book of the Dead/Vegetation/Ferns/Fern_var01_Prefab.prefab",.28f);
            Add("bush",V+"Book of the Dead/Vegetation/GreenBush/GreenBush_Var01_Prefab.prefab",.45f);
            Add("meadow",V+"Book of the Dead/Vegetation/MeadowGrass_01/Meadow_Grass_01_Var2_Prefab.prefab",.45f);
            foreach(var pair in new[]{("flower","Flower_1"),("grass","Grass_1"),("sack","Sack_closed_2"),("apples","Chest_plank_apple"),("wheelbarrow","Wheelbarrow"),("fence","Fence_1")})
                Add(pair.Item1,P+"Prefabs/"+pair.Item2+".prefab");
            var library=ScriptableObject.CreateInstance<VisualWorld06Library>();library.Pieces=pieces.ToArray();
            library.Timber=TileMaterial("Timber",V+"Textures/wood_tiled_03_a.tif",V+"Textures/wood_tiled_03_n.tif",.18f);
            var rock=pieces.First(p=>p.Id=="rock").Prefab.GetComponentInChildren<Renderer>().sharedMaterial;
            library.Stone=new Material(rock){name="VWE06 · piedra natural"};library.Stone.SetFloat("_Smoothness",.13f);
            AssetDatabase.CreateAsset(library.Stone,Root+"/Materials/Stone.mat");
            var grassPath=AssetDatabase.FindAssets("ground t:Texture2D",new[]{"Assets/ThirdParty/VisualWorld06/Nature"}).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p=>!p.ToLowerInvariant().Contains("normal"));
            if(grassPath==null)grassPath=AssetDatabase.FindAssets("grass t:Texture2D",new[]{"Assets/Art/Environments/Aethernia/VillaTripo"}).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p=>!p.ToLowerInvariant().Contains("normal"));
            if(grassPath!=null)library.Grass=TileMaterial("Grass",grassPath,null,.08f);
            var existing=AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/Art/Environments/Aethernia/PlayerSettlement01/Frontier terrain.asset");
            if(existing!=null)
            {
                library.SettlementTerrain=Object.Instantiate(existing);library.SettlementTerrain.name="VWE06 · pradera conservada";
                var layers=existing.terrainLayers.Select((l,i)=>{
                    var copy=Object.Instantiate(l);copy.name="VWE06 layer "+i;
                    if(i==0&&library.Grass!=null){copy.diffuseTexture=library.Grass.GetTexture("_BaseMap") as Texture2D;copy.tileSize=new Vector2(5,5);copy.smoothness=.06f;}
                    AssetDatabase.CreateAsset(copy,Root+"/Terrain layer "+i+".terrainlayer");return copy;
                }).ToArray();
                library.SettlementTerrain.terrainLayers=layers;
                AssetDatabase.CreateAsset(library.SettlementTerrain,Root+"/Settlement terrain.asset");
            }
            AssetDatabase.CreateAsset(library,Root+"/Library.asset");AssetDatabase.SaveAssets();
            File.WriteAllLines(VisualWorld06Inspection.Evidence+"/adapted-prefabs.txt",pieces.Select(p=>p.Id+"|"+p.Size+"|"+AssetDatabase.GetAssetPath(p.Prefab)));
            Debug.Log("P2_VWE06_LIBRARY prefabs="+pieces.Count+" shared_materials="+mats.Count);
            void Add(string id,string path,float scale=1)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prefab==null)throw new InvalidOperationException(path);
                var wrapper=new GameObject("VWE06 · "+id);var mesh=Object.Instantiate(prefab,wrapper.transform,false);
                mesh.name=id.StartsWith("house")||id.StartsWith("hall")?"Roof shell · authored model":prefab.name;
                mesh.transform.localScale*=scale;
                foreach(var t in mesh.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                foreach(var script in mesh.GetComponentsInChildren<MonoBehaviour>(true))Object.DestroyImmediate(script);
                foreach(var c in mesh.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);
                foreach(var c in mesh.GetComponentsInChildren<NavMeshObstacle>(true))Object.DestroyImmediate(c);
                foreach(var c in mesh.GetComponentsInChildren<Rigidbody>(true))Object.DestroyImmediate(c);
                foreach(var light in mesh.GetComponentsInChildren<Light>(true))Object.DestroyImmediate(light);
                foreach(var renderer in mesh.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.sharedMaterials=renderer.sharedMaterials.Select(Compatible).ToArray();
                    renderer.shadowCastingMode=ShadowCastingMode.On;
                }
                var b=VisualWorld06Inspection.BoundsOf(wrapper);mesh.transform.localPosition-=new Vector3(b.center.x,b.min.y,b.center.z);
                var saved=PrefabUtility.SaveAsPrefabAsset(wrapper,Root+"/Prefabs/"+id+".prefab");
                pieces.Add(new VisualArt06Entry{Id=id,Prefab=saved,Size=b.size});Object.DestroyImmediate(wrapper);
            }
        }
        private static Material TileMaterial(string id,string color,string normal,float smoothness)
        {
            var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="VWE06 · "+id,enableInstancing=true};
            m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(color));m.SetFloat("_Smoothness",smoothness);m.SetFloat("_Metallic",0);
            var n=normal==null?null:AssetDatabase.LoadAssetAtPath<Texture2D>(normal);
            if(n!=null){m.SetTexture("_BumpMap",n);m.EnableKeyword("_NORMALMAP");}
            AssetDatabase.CreateAsset(m,Root+"/Materials/"+id+".mat");return m;
        }
        private static Material Compatible(Material source)
        {
            if(source==null)return null;if(mats.TryGetValue(source,out var existing))return existing;
            // Native URP/Shader Graph materials retain their maps, masks, detail and workflow.
            var native=source.shader!=null&&(source.shader.name.StartsWith("Universal Render Pipeline/")||source.shader.name.StartsWith("Shader Graphs/"));
            var m=native?new Material(source):new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.name="VWE06 · "+source.name;m.enableInstancing=true;
            if(!native)
            {
                foreach(var property in new[]{"_BaseMap","_BumpMap","_MetallicGlossMap","_SpecGlossMap","_OcclusionMap","_EmissionMap"})
                {
                    var original=property=="_BaseMap"?"_MainTex":property;
                    if(!source.HasProperty(original))continue;
                    m.SetTexture(property,source.GetTexture(original));m.SetTextureScale(property,source.GetTextureScale(original));m.SetTextureOffset(property,source.GetTextureOffset(original));
                }
                if(source.HasProperty("_Color"))m.SetColor("_BaseColor",source.GetColor("_Color"));
                m.SetFloat("_Smoothness",source.HasProperty("_Glossiness")?Mathf.Min(.35f,source.GetFloat("_Glossiness")):.15f);
                m.SetFloat("_Metallic",source.HasProperty("_Metallic")?source.GetFloat("_Metallic"):0);
                if(m.GetTexture("_BumpMap")!=null)m.EnableKeyword("_NORMALMAP");
                if(source.HasProperty("_Mode")&&source.GetFloat("_Mode")>=1)
                {m.SetFloat("_AlphaClip",1);m.SetFloat("_Cutoff",source.HasProperty("_Cutoff")?source.GetFloat("_Cutoff"):.4f);m.EnableKeyword("_ALPHATEST_ON");m.SetFloat("_Cull",0);m.renderQueue=2450;}
            }
            var path=Root+"/Materials/"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+".mat";
            AssetDatabase.CreateAsset(m,path);mats[source]=m;return m;
        }
    }
}
