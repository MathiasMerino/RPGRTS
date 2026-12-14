using System;
using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static class PlayerSettlementAuthor
    {
        private const string Data = "Assets/Art/Environments/Aethernia/PlayerSettlement01";
        private const string VillaData = VillaTripoAuthor.Root + "/Refinement02/Terrain Refinement 02.asset";
        private const string House = "Assets/10_Demo/Prefabs/Buildings/warehouse.prefab";

        public static void Create()
        {
            EnvironmentMaterials.Folder(Data);
            if (!File.Exists(PlayerSettlementTravel.ScenePath)) MakeTerritory();
            var scene = EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            if (flow.TryGetComponent<PlayerSettlementTravel>(out _)) return;
            var title = "Sendero al territorio";
            var requested = new Vector3(13.9f, 0, -5.1f);
            if (!NavMesh.SamplePosition(requested, out var gate, 1.4f, NavMesh.AllAreas))
                throw new InvalidOperationException("No hay un acceso navegable desde la aldea.");
            var portal = Point(title, PlayerSettlementTravel.Gate, gate.position);
            var travel = flow.gameObject.AddComponent<PlayerSettlementTravel>();
            travel.Configure(flow, portal);
            var settlement = Object.Instantiate(flow.Session.Settlement);
            settlement.CenterPopulation = 4;
            settlement.HousingPopulation = 4;
            settlement.Blueprints = settlement.Blueprints.Append(new SettlementBlueprint("house", "Vivienda", 9, 6)).ToArray();
            AssetDatabase.CreateAsset(settlement, Data + "/Settlement rules.asset");
            var serialized = new SerializedObject(flow.Director.Construction);
            var stored = serialized.FindProperty("blueprints");
            var bindings = new BuildingPrefabBinding[stored.arraySize + 1];
            for (var i = 0; i < stored.arraySize; i++)
            {
                var item = stored.GetArrayElementAtIndex(i);
                bindings[i] = new BuildingPrefabBinding {
                    Id = item.FindPropertyRelative("Id").stringValue,
                    CultureId = item.FindPropertyRelative("CultureId").stringValue,
                    Prefab = (GameObject)item.FindPropertyRelative("Prefab").objectReferenceValue
                };
            }
            // Use an existing compact 3 m building as temporary housing.
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(House) ?? bindings.First(b => b.Id == "warehouse").Prefab;
            bindings[bindings.Length - 1] = new BuildingPrefabBinding { Id = "house", Prefab = model };
            flow.Session.ConfigureSettlement(settlement);
            flow.Director.Construction.ConfigureSettlement(settlement, bindings);
            EditorUtility.SetDirty(flow.Session);
            EditorUtility.SetDirty(flow.Director.Construction);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("PLAYER_SETTLEMENT: linked chapter village and frontier territory.");
        }

        private static void MakeTerritory()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.49f,.45f,.39f);
            var origin = PlayerSettlementTravel.Origin;
            var root = new GameObject("Tierras de la frontera");
            root.transform.position = origin;
            var inherited = AssetDatabase.LoadAssetAtPath<TerrainData>(VillaData);
            var data = new TerrainData {
                name = "Territorio de la frontera",
                heightmapResolution = 129,
                alphamapResolution = 256,
                baseMapResolution = 512,
                size = new Vector3(88, 3, 76),
                terrainLayers = inherited.terrainLayers
            };
            var heights = new float[129,129];
            var colors = new float[256,256,data.terrainLayers.Length];
            for (int z = 0; z < 129; z++)
            for (int x = 0; x < 129; x++)
            {
                var px = (x / 128f - .5f) * 88;
                var pz = (z / 128f - .5f) * 76;
                var edge = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(18, 36, Mathf.Max(Mathf.Abs(px), Mathf.Abs(pz))));
                heights[z,x] = (edge * (1.05f + .8f * Mathf.PerlinNoise(px*.08f+30,pz*.08f+40)) + .025f) / 3;
            }
            for (int z = 0; z < 256; z++)
            for (int x = 0; x < 256; x++)
            {
                var px = (x / 255f - .5f) * 88;
                var pz = (z / 255f - .5f) * 76;
                var noise = Mathf.PerlinNoise(px*.13f+33,pz*.15f+44);
                var trail = Mathf.SmoothStep(0,1,1-Mathf.InverseLerp(.7f,2.2f,Mathf.Abs(pz + 8 + Mathf.Sin((px+23)*.21f)*2)))
                    * (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-13,-6,px)));
                colors[z,x,1] = trail*.7f;
                colors[z,x,6] = trail*.3f;
                colors[z,x,3] = (1-trail)*noise*.43f;
                colors[z,x,4] = (1-trail)*Mathf.Max(0,noise-.55f)*.35f;
                colors[z,x,0] = 1-colors[z,x,1]-colors[z,x,6]-colors[z,x,3]-colors[z,x,4];
            }
            data.SetHeights(0,0,heights);
            data.SetAlphamaps(0,0,colors);
            AssetDatabase.CreateAsset(data, Data + "/Frontier terrain.asset");
            var ground = Terrain.CreateTerrainGameObject(data);
            ground.name = "Pradera transitable";
            ground.transform.SetParent(root.transform);
            ground.transform.position = origin + new Vector3(-44,-.025f,-38);
            var terrain = ground.GetComponent<Terrain>();
            terrain.materialTemplate = AssetDatabase.LoadAssetAtPath<Material>(VillaTripoAuthor.Root + "/World/Villa Terrain URP.mat");
            terrain.drawInstanced = true;

            var tree = AssetDatabase.LoadAssetAtPath<GameObject>(VillaTripoAuthor.Root + "/World/Roble de ribera.prefab");
            var path = TripoIntegration03.Modules + "/48 Roca de camino.prefab";
            var rock = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var bush = AssetDatabase.LoadAssetAtPath<GameObject>(TripoIntegration03.Modules + "/38 Arbusto redondeado.prefab");
            var vegetation = new GameObject("Vegetación de los lindes").transform;
            vegetation.SetParent(root.transform, false);
            var random = new System.Random(4841);
            for (var i = 0; i < 37; i++)
            {
                var x = (float)(random.NextDouble()*73 - 36.5);
                var z = (float)(random.NextDouble()*62 - 31);
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < 19 || x < -18 && Mathf.Abs(z+8)<4) continue;
                var source = i % 5 == 0 ? rock : i % 3 == 0 ? bush : tree;
                if (source == null) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(source, vegetation);
                var at = origin + new Vector3(x, 0, z);
                at.y = terrain.SampleHeight(at) + terrain.transform.position.y;
                instance.transform.SetPositionAndRotation(at, Quaternion.Euler(0,random.Next(360),0));
                instance.transform.localScale *= .8f + (float)random.NextDouble()*.35f;
                if (source == tree && !instance.GetComponentInChildren<Collider>())
                {
                    var collider = instance.AddComponent<CapsuleCollider>();
                    collider.center = Vector3.up*.95f; collider.radius = .28f; collider.height = 1.9f;
                }
            }
            var exit = Point("Camino a la aldea", PlayerSettlementTravel.ExitGate, PlayerSettlementTravel.Entry + Vector3.forward * 1.3f);
            exit.transform.SetParent(root.transform, true);
            var nav = root.AddComponent<NavMeshSurface>();
            nav.collectObjects = CollectObjects.Children;
            nav.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            nav.BuildNavMesh();
            if (nav.navMeshData == null) throw new InvalidOperationException("No se pudo hornear la navegación.");
            AssetDatabase.CreateAsset(nav.navMeshData, Data + "/Frontier navigation.asset");
            if (!NavMesh.SamplePosition(PlayerSettlementTravel.Entry, out _, 1.8f, NavMesh.AllAreas))
                throw new InvalidOperationException("La entrada no tiene navegación.");
            Directory.CreateDirectory("Logs/PlayerSettlement01");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, PlayerSettlementTravel.ScenePath))
                throw new InvalidOperationException("No se guardó el territorio.");
            AssetDatabase.SaveAssets();
            var scenes = EditorBuildSettings.scenes;
            if (!scenes.Any(item => item.path == PlayerSettlementTravel.ScenePath))
                EditorBuildSettings.scenes = scenes.Append(new EditorBuildSettingsScene(PlayerSettlementTravel.ScenePath, true)).ToArray();
        }

        private static InteractionPoint Point(string title, string id, Vector3 at)
        {
            var node = new GameObject(title);
            node.transform.position = at;
            var point = node.AddComponent<InteractionPoint>();
            point.Configure(id, title);
            node.AddComponent<WorldInteractable>().Action = "Viajar";
            var sensor = node.AddComponent<SphereCollider>();
            sensor.isTrigger = true; sensor.radius = .65f; sensor.center = Vector3.up*.6f;
            var banner = AssetDatabase.LoadAssetAtPath<GameObject>(TripoIntegration03.Modules + "/52 Bandera de camino.prefab");
            if (banner != null) PrefabUtility.InstantiatePrefab(banner, node.transform);
            return point;
        }
    }
}