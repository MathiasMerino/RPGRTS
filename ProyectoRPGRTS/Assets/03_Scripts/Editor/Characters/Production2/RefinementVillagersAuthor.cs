using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    public static class RefinementVillagersAuthor
    {
        public const string Woman="Assets/LocalOnly/Tripo/VillagerWoman";
        public const string Man="Assets/LocalOnly/Tripo/VillagerMan";

        public static void Author()
        {
            var scene=EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            var resident=Object.FindAnyObjectByType<LostCargoController>().Npc;
            var items=flow.GetComponent<WorldExploration>().Interactions;
            var merchant=items.Single(i=>i.GetComponent<InteractionPoint>().FactId==FrontierChapter.Merchant).GetComponent<InteractionPoint>();
            var guard=items.Single(i=>i.GetComponent<InteractionPoint>().FactId=="ux02-guard").GetComponent<InteractionPoint>();
            var woman=TripoClassIntegration.Prepare(Woman);
            var man=TripoClassIntegration.Prepare(Man);
            Bind(resident,woman);
            Bind(merchant,man);
            var marketActivity=merchant.GetComponent<VillageNpcActivity>();
            var guardActivity=guard.GetComponent<VillageNpcActivity>();
            if(marketActivity==null||guardActivity==null)throw new InvalidOperationException("No están los comportamientos de aldea existentes.");
            marketActivity.Route=new[]{merchant.transform.position,new Vector3(1.2f,0,-8.4f)};
            marketActivity.UseVillageSchedule=true;
            guardActivity.UseVillageSchedule=true;
            EditorUtility.SetDirty(marketActivity);EditorUtility.SetDirty(guardActivity);
            PrefabUtility.RecordPrefabInstancePropertyModifications(marketActivity);
            PrefabUtility.RecordPrefabInstancePropertyModifications(guardActivity);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se guardaron los NPC de la escena.");
            AssetDatabase.SaveAssets();
            Debug.Log("REFINEMENT_VILLAGERS: imported two real Humanoid Tripo assets; resident quest and merchant preserved.");
        }

        private static void Bind(InteractionPoint npc,GameObject prefab)
        {
            var existing=npc.GetComponentsInChildren<CharacterVisualModel>(true);
            if(existing.Any(m=>m.name==prefab.name))return;
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,npc.transform);
            foreach(var previous in existing)
            {
                if(previous.transform==npc.transform)
                    throw new InvalidOperationException("La lógica y el visual del NPC no están separados.");
                previous.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(previous.gameObject);
            }
            var model=visual.GetComponent<CharacterVisualModel>();
            model.BindActor(npc.GetComponent<ExplorationUnit>());
        }
    }
}
