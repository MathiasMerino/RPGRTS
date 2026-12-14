using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia.Editor.Environment
{
    public static partial class VisualWorld06Author
    {
        public static void RefineComparison()
        {
            EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var oldTerrains=Terrain.activeTerrains.ToDictionary(t=>VisualWorld06Inspection.Hierarchy(t.transform),t=>t.terrainData);
            var oldRenderers=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)
                .GroupBy(r=>VisualWorld06Inspection.Hierarchy(r.transform)).ToDictionary(g=>g.Key,g=>(g.First().enabled,g.First().sharedMaterials));
            var library=AssetDatabase.LoadAssetAtPath<VisualWorld06Library>(Root+"/Library.asset");
            var scene=EditorSceneManager.OpenScene(Comparison);
            foreach(var t in Terrain.activeTerrains)
                if(oldTerrains.TryGetValue(VisualWorld06Inspection.Hierarchy(t.transform),out var original))t.terrainData=original;
            foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
                if(oldRenderers.TryGetValue(VisualWorld06Inspection.Hierarchy(r.transform),out var original))
                {r.enabled=original.enabled;r.sharedMaterials=original.sharedMaterials;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            var art=GameObject.Find("VWE06 · visual world");
            foreach(Transform child in art.transform)
                if(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(child.gameObject)==Root+"/Prefabs/house-pagan.prefab")child.gameObject.SetActive(false);
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            var house=GameObject.Find("Valle del Umbral · entorno reconstruido")?.transform.Find("Barrio, plaza y huertos/Casa de entramado");
            if(house!=null)house.GetComponent<RoofCutaway>()?.Configure(flow.CameraRig.GetComponent<Camera>(),flow.Director.Hero.transform,house.GetComponentsInChildren<Renderer>(true));
            RestyleVillageTimber(library);
            // The cloned settlement layer keeps all original road weights and elevations.
            var source=AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/Art/Environments/Aethernia/PlayerSettlement01/Frontier terrain.asset");
            library.SettlementTerrain.SetAlphamaps(0,0,source.GetAlphamaps(0,0,source.alphamapWidth,source.alphamapHeight));
            EditorUtility.SetDirty(library.SettlementTerrain);
            EditorUtility.SetDirty(library);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllText(VisualWorld06Inspection.Evidence+"/comparison-decision.txt","R1/R2 rejected visually. R3 retains original architecture, terrain, paths, leaves and roof. Wood textures restricted to architecture, with original base colors retained.");
            Debug.Log("P2_VWE06_REFINED_R4 original_materials_restored wood_skins="+library.MaterialSkins.Length);
        }
        private static void RestyleVillageTimber(VisualWorld06Library library)
        {
            var district=GameObject.Find("Valle del Umbral · entorno reconstruido")?.transform.Find("Barrio, plaza y huertos");
            if(district==null)return;
            var swaps=library.MaterialSkins.Where(s=>s.Source!=null&&!s.Source.name.ToLowerInvariant().Contains("bark")&&!s.Source.name.ToLowerInvariant().Contains("foliage")).ToList();
            foreach(var r in district.GetComponentsInChildren<Renderer>(true))
            {
                if(!r.enabled)continue;
                var changed=false;
                var materials=r.sharedMaterials.Select(m=>{
                    var n=m==null?"":m.name.ToLowerInvariant();
                    // Leaf, bark, roof, soil and entire world roots are deliberately excluded.
                    if(!n.Contains("bark")&&!n.Contains("foliage")&&(n.Contains("oak")||n.Contains("timber")||n.Contains("lumber")))
                    {
                        if(!swaps.Any(s=>s.Source==m))
                        {
                            var skin=new Material(m){name="VWE06 · "+m.name};
                            if(skin.HasProperty("_BaseMap"))skin.SetTexture("_BaseMap",library.Timber.GetTexture("_BaseMap"));
                            if(skin.HasProperty("_BumpMap")){skin.SetTexture("_BumpMap",library.Timber.GetTexture("_BumpMap"));skin.EnableKeyword("_NORMALMAP");}
                            if(skin.HasProperty("_Smoothness"))skin.SetFloat("_Smoothness",.18f);
                            var guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(m));
                            var path=Root+"/Materials/Skin-"+guid+".mat";
                            var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
                            if(existing==null){AssetDatabase.CreateAsset(skin,path);existing=skin;}else Object.DestroyImmediate(skin);
                            swaps.Add(new VisualMaterial06Swap{Source=m,Replacement=existing});
                        }
                        changed=true;return swaps.First(s=>s.Source==m).Replacement;
                    }
                    return m;
                }).ToArray();
                if(changed){r.sharedMaterials=materials;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
            }
            library.MaterialSkins=swaps.ToArray();EditorUtility.SetDirty(library);
        }
    }
}
