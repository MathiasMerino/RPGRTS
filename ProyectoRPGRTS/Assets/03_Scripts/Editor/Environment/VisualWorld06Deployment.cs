using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static partial class VisualWorld06Author
    {
        public static void PrepareFinalComparison()
        {
            var scene=EditorSceneManager.OpenScene(Comparison);
            var before=EnvironmentPhysicsSnapshot.Capture(scene);
            var library=AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset");
            PrepareBuildingSkins(library);
            var original=AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/Art/Environments/Aethernia/PlayerSettlement01/Frontier terrain.asset");
            library.SettlementTerrain.terrainLayers=original.terrainLayers;
            library.SettlementTerrain.SetAlphamaps(0,0,original.GetAlphamaps(0,0,original.alphamapWidth,original.alphamapHeight));
            EditorUtility.SetDirty(library.SettlementTerrain);
            DressRuins(library);
            if(before!=EnvironmentPhysicsSnapshot.Capture(scene))throw new InvalidOperationException("Decoration changed physics");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("P2_VWE06_FINAL_COMPARISON skins="+library.MaterialSkins.Length+" physics=IDENTICAL");
        }
        public static void DeployAccepted()
        {
            var scene=EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var before=EnvironmentPhysicsSnapshot.Capture(scene);
            if(GameObject.Find("VWE06 · visual world")!=null)throw new InvalidOperationException("Main scene already decorated; do not author twice.");
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            DressVillage(flow,false);
            DressRuins(AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset"));
            var after=EnvironmentPhysicsSnapshot.Capture(scene);
            if(before!=after)throw new InvalidOperationException("Production decoration changed authoritative physics.");
            File.WriteAllText(VisualWorld06Inspection.Evidence+"/production-physics.txt",after);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("P2_VWE06_DEPLOYED scene="+scene.path+" physics=IDENTICAL");
        }
        private static void PrepareBuildingSkins(VisualWorld06Library library)
        {
            var swaps=library.MaterialSkins.ToList();
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            var models=flow.Director.Construction.VisualBindings.Select(b=>b.Prefab)
                .Concat(KingdomVisualLibrary.Shared.Improved.Select(b=>b.Prefab)).Where(p=>p!=null).Distinct();
            foreach(var source in models.SelectMany(p=>p.GetComponentsInChildren<Renderer>(true)).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct())
            {
                var name=source.name.ToLowerInvariant();
                if(!(name.Contains("timber")||name.Contains("lumber")||name.Contains("wood")||name.Contains("madera")||name=="cured oak"))continue;
                if(swaps.Any(s=>s.Source==source))continue;
                if(!source.HasProperty("_BaseMap"))continue;
                var skin=new Material(source);
                skin.SetTexture("_BaseMap",library.Timber.GetTexture("_BaseMap"));
                if(skin.HasProperty("_BumpMap")){skin.SetTexture("_BumpMap",library.Timber.GetTexture("_BumpMap"));skin.EnableKeyword("_NORMALMAP");}
                if(skin.HasProperty("_BumpScale"))skin.SetFloat("_BumpScale",.25f);
                if(skin.HasProperty("_Smoothness"))skin.SetFloat("_Smoothness",.16f);
                var path=Root+"/Materials/Skin-"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+".mat";
                var saved=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(saved==null){AssetDatabase.CreateAsset(skin,path);saved=skin;}else Object.DestroyImmediate(skin);
                swaps.Add(new VisualMaterial06Swap{Source=source,Replacement=saved});
            }
            library.MaterialSkins=swaps.ToArray();EditorUtility.SetDirty(library);
        }
        private static void DressRuins(VisualWorld06Library library)
        {
            var previous=GameObject.Find("VWE06 · sotobosque del Umbral");
            if(previous!=null)Object.DestroyImmediate(previous);
            var root=new GameObject("VWE06 · sotobosque del Umbral");
            // Only low foliage occupies the floor perimeter. Solid rocks remain off the baked walkable area.
            foreach(var at in new[]{new Vector3(70,.09f,-5.5f),new Vector3(69,.09f,6.8f),new Vector3(90,.09f,6.5f),
                new Vector3(90,.09f,-6.5f),new Vector3(76,.09f,6.5f),new Vector3(84,.09f,6.5f)})
            {
                Place(library,"fern",root.transform,at,.65f,at.x*7);
                Place(library,"meadow",root.transform,at+new Vector3(.3f,0,.12f),.65f,at.z*11);
            }
            foreach(var at in new[]{new Vector3(67,0,-7.5f),new Vector3(67,0,7.5f),new Vector3(93,0,-7.5f),new Vector3(93,0,7.5f)})
                if(!NavMesh.SamplePosition(at,out _,.8f,NavMesh.AllAreas))Place(library,"rock-small",root.transform,at,.85f,at.z*10);
        }
    }
}
