using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class TripoIntegration03
    {
        public const string ScenePath = "Assets/01_Scenes/01_GAMEPLAY/Aethernia_Tripo_Integration_03.unity";
        public const string Slot = "tripo-integration-03-v1.json";
        public const string Modules = Folder + "/Modules";
        public const string PilotName = "Tripo 03 · piezas en la villa";
        public const string ExtensionName = "Tripo 03 · reserva oriental";
        private static readonly (int Id, string Name, float Height, TripoFootprint Footprint)[] Pieces = {
            (3, "Capilla de teja", 8.2f, TripoFootprint.Building),
            (6, "Casa de entramado", 4.2f, TripoFootprint.Building),
            (7, "Puente de madera", 2.4f, TripoFootprint.VisualOnly),
            (11, "Roble de copa amplia", 5.2f, TripoFootprint.Trunk),
            (14, "Casa de la ribera", 4.0f, TripoFootprint.Building),
            (15, "Árbol de la ribera", 4.0f, TripoFootprint.Trunk),
            (25, "Pozo techado", 2.6f, TripoFootprint.VisualOnly),
            (33, "Árbol joven", 3.4f, TripoFootprint.Trunk),
            (35, "Valla larga", 1.05f, TripoFootprint.VisualOnly),
            (36, "Árbol bajo", 3.2f, TripoFootprint.Trunk),
            (38, "Arbusto redondeado", .86f, TripoFootprint.VisualOnly),
            (40, "Arbusto extendido", .74f, TripoFootprint.VisualOnly),
            (48, "Roca de camino", .54f, TripoFootprint.VisualOnly),
            (49, "Peldaños de piedra", .65f, TripoFootprint.VisualOnly),
            (52, "Bandera de camino", 2.2f, TripoFootprint.VisualOnly),
            (53, "Valla corta", 1.05f, TripoFootprint.VisualOnly)
        };

        [MenuItem("Tools/Aethernia/Open Tripo Integration 03")]
        private static void OpenIntegration()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Tools/Aethernia/Open Tripo 4K Reference")]
        private static void OpenReference() => AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<GameObject>(FullReference));

        public static void BuildPilot()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("Ya existe la escena Tripo 03.");
            var sources = new[] { VillaTripoAuthor.Main, VillaTripoAuthor.Scene, VillaTripoAuthor.RefinementScene,
                VillaTripoAuthor.Root + "/Refinement02/Terrain Refinement 02.asset",
                VillaTripoAuthor.Root + "/World/Villa Navigation.asset" };
            var checks = sources.Concat(sources.Select(path => path + ".meta")).ToDictionary(path => path, Digest);
            var scene = EditorSceneManager.OpenScene(VillaTripoAuthor.RefinementScene);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            flow.SetLocalSaveFile(Slot);
            EditorUtility.SetDirty(flow);
            var world = GameObject.Find(VillaTripoAuthor.WorldName).transform;
            var terrain = world.GetComponentInChildren<Terrain>();
            var pilot = new GameObject(PilotName);
            pilot.transform.SetParent(world, false);
            var oldReference = world.Find("Referencia Tripo completa · desactivada");
            if (oldReference != null) Object.DestroyImmediate(oldReference.gameObject);
            var layout = new GameObject("Huella de referencia 4K · 60 × 59 m");
            layout.transform.SetParent(world, false);
            layout.transform.localPosition = new Vector3(-8, 0, 0);
            var sourcePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SegmentedReference);
            var segmented = (GameObject)PrefabUtility.InstantiatePrefab(sourcePrefab, scene);
            Dictionary<int, string> modulePaths;
            try { modulePaths = SaveModules(segmented); }
            finally { Object.DestroyImmediate(segmented); }
            ExtendGround(world, terrain);
            Physics.SyncTransforms();
            var existing = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Collider>())
                .Where(c => c.enabled && !c.isTrigger && c is not TerrainCollider && c.bounds.size.y > .28f)
                .Select(c => c.bounds).Where(b => b.size.x < 18f && b.size.z < 18f).ToList();
            var used = new List<string>();
            // Reuse the existing farm lot rather than obstructing a new route.
            var farm = world.Find("Casas Tripo · lotes de muestra/Casa junto a los cultivos");
            foreach (var renderer in farm.GetComponentsInChildren<MeshRenderer>()) renderer.enabled = false;
            var house = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modulePaths[14]), farm);
            var cutaway = farm.GetComponent<RoofCutaway>();
            cutaway.Configure(flow.CameraRig.GetComponent<Camera>(), flow.Director.Hero.transform, house.GetComponentsInChildren<Renderer>());
            used.Add($"{house.name}\t{house.transform.position:F2}\t{Triangles(house.GetComponentInChildren<MeshFilter>().sharedMesh)}");
            Place(33, 24, existing, new Vector2(-21.5f,-11.4f), new(-23.1f,-7.9f), new(-23.8f,-10.5f), new(-12,7.5f), new(-23.5f,5.8f), new(-24,-7.4f), new(-22.4f,8.8f), new(8,-12.8f));
            Place(38, 38, existing, new Vector2(-17.7f,-10.95f), new(-13.3f,-12.5f), new(-18.8f,-6), new(-21.5f,-7.8f), new(-22.5f,-13.3f), new(-13.5f,-14f));
            Place(40, -15, existing, new Vector2(-11.1f,-6.0f), new(-12,-11.75f), new(-12.9f,-7.1f), new(-19.2f,-11.3f));
            Place(48, 42, existing, new Vector2(-10.2f,-5.95f), new(-7.2f,-5.9f), new(-19.2f,-9.3f), new(-21.9f,-11.5f));

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("No se guardó la escena independiente.");
            AssetDatabase.SaveAssets();
            foreach (var source in checks)
                if (Digest(source.Key) != source.Value) throw new InvalidOperationException("Cambió el original " + source.Key);
            File.WriteAllLines(Evidence + "/project-source-hashes.tsv", checks.Select(p => $"{p.Value}\t{p.Key}"));
            File.WriteAllLines(Evidence + "/pilot.tsv", new[] {"Módulo\tPosición\tTriángulos"}.Concat(used));
            Debug.Log($"TRIPO03: {modulePaths.Count} prefabs, {used.Count} módulos en el piloto. Escenas originales y navegación verificadas.");

            void Place(int id, float yaw, List<Bounds> occupied, params Vector2[] candidates)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modulePaths[id]);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, pilot.transform);
                instance.transform.rotation = Quaternion.Euler(0, yaw, 0);
                foreach (var point in candidates)
                {
                    var position = new Vector3(point.x, 0, point.y);
                    position.y = terrain.SampleHeight(position) + terrain.transform.position.y - .026f;
                    instance.transform.position = position;
                    var bounds = BoundsOf(instance);
                    var exclusion = bounds;
                    exclusion.Expand(new Vector3(.48f, 0, .48f));
                    if (occupied.Any(other => exclusion.Intersects(other))) continue;
                    occupied.Add(exclusion);
                    if (instance.TryGetComponent<BoxCollider>(out var box) && box.size.y > 1.7f)
                        instance.AddComponent<RoofCutaway>().Configure(flow.CameraRig.GetComponent<Camera>(),
                            flow.Director.Hero.transform, instance.GetComponentsInChildren<Renderer>());
                    used.Add($"{instance.name}\t{position:F2}\t{Triangles(instance.GetComponentInChildren<MeshFilter>().sharedMesh)}");
                    return;
                }
                Object.DestroyImmediate(instance);
                Debug.LogWarning("TRIPO03: sin parcela despejada para " + prefab.name);
            }
        }

        private static Dictionary<int, string> SaveModules(GameObject source)
        {
            EnvironmentMaterials.Folder(Modules);
            var filters = source.GetComponentsInChildren<MeshFilter>(true).ToDictionary(f => Id(f.name));
            var result = new Dictionary<int, string>();
            var inventory = new List<string> {"ID\tPrefab\tTriángulos\tDimensiones (m)\tColisión"};
            foreach (var piece in Pieces)
            {
                var filter = filters[piece.Id];
                var renderer = filter.GetComponent<MeshRenderer>();
                var bounds = renderer.bounds;
                var ratio = piece.Height / bounds.size.y;
                var label = $"{piece.Id:00} {piece.Name}";
                var node = new GameObject(label);
                try
                {
                    var visual = new GameObject("Malla Tripo");
                    visual.transform.SetParent(node.transform, false);
                    var pivot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    visual.transform.SetLocalPositionAndRotation((filter.transform.position - pivot) * ratio, filter.transform.rotation);
                    visual.transform.localScale = filter.transform.lossyScale * ratio;
                    visual.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                    visual.AddComponent<MeshRenderer>().sharedMaterials = renderer.sharedMaterials;
                    var dimensions = bounds.size * ratio;
                    if (piece.Footprint != TripoFootprint.VisualOnly)
                    {
                        var size = piece.Footprint == TripoFootprint.Building
                            ? new Vector3(dimensions.x * .78f, piece.Height * .73f, dimensions.z * .78f)
                            : new Vector3(.48f, 1.6f, .48f);
                        var box = node.AddComponent<BoxCollider>();
                        box.center = Vector3.up * (size.y * .5f);
                        box.size = size;
                        var obstacle = node.AddComponent<NavMeshObstacle>();
                        obstacle.shape = NavMeshObstacleShape.Box;
                        obstacle.size = size;
                        obstacle.center = box.center;
                        obstacle.carving = true;
                        obstacle.carveOnlyStationary = true;
                    }
                    var path = $"{Modules}/{label}.prefab";
                    if (PrefabUtility.SaveAsPrefabAsset(node, path) == null)
                        throw new InvalidOperationException("No se guardó " + path);
                    result.Add(piece.Id, path);
                    inventory.Add($"{piece.Id}\t{label}\t{Triangles(filter.sharedMesh)}\t{dimensions:F2}\t{piece.Footprint}");
                }
                finally { Object.DestroyImmediate(node); }
            }
            File.WriteAllLines(Evidence + "/modules.tsv", inventory);
            return result;
        }

        private static void ExtendGround(Transform world, Terrain core)
        {
            var original = core.terrainData;
            var data = new TerrainData {
                name = ExtensionName,
                heightmapResolution = original.heightmapResolution,
                alphamapResolution = original.alphamapResolution,
                baseMapResolution = original.baseMapResolution,
                size = original.size,
                terrainLayers = original.terrainLayers
            };
            var hRes = original.heightmapResolution;
            var edgeHeights = original.GetHeights(hRes - 1, 0, 1, hRes);
            var heights = new float[hRes, hRes];
            for (var z = 0; z < hRes; z++)
            for (var x = 0; x < hRes; x++)
            {
                var blend = Mathf.SmoothStep(0, 1, x / (hRes - 1f));
                var hill = .25f + .43f * Mathf.PerlinNoise(x * .037f + 3, z * .039f + 29);
                heights[z, x] = Mathf.Lerp(edgeHeights[z, 0], hill, blend);
            }
            data.SetHeights(0, 0, heights);
            var aRes = original.alphamapResolution;
            var edgePaint = original.GetAlphamaps(aRes - 1, 0, 1, aRes);
            var paint = new float[aRes, aRes, original.alphamapLayers];
            for (var z = 0; z < aRes; z++)
            for (var x = 0; x < aRes; x++)
            {
                var blend = Mathf.SmoothStep(0, 1, x / 140f);
                var moss = .22f * Mathf.PerlinNoise(x * .019f + 26, z * .013f + 7);
                for (var layer = 0; layer < original.alphamapLayers; layer++)
                    paint[z, x, layer] = edgePaint[z, 0, layer] * (1 - blend);
                paint[z, x, 0] += (.76f - moss) * blend;
                paint[z, x, 3] += .24f * blend;
                paint[z, x, 4] += moss * blend;
            }
            data.SetAlphamaps(0, 0, paint);
            var path = Folder + "/Eastern terrain.asset";
            var previous = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (previous == null) AssetDatabase.CreateAsset(data, path);
            else
            {
                // Retain the asset GUID and its embedded alphamaps.
                previous.size = data.size;
                previous.SetHeights(0, 0, heights);
                previous.SetAlphamaps(0, 0, paint);
                EditorUtility.SetDirty(previous);
                Object.DestroyImmediate(data);
                data = previous;
            }
            var extension = world.Find(ExtensionName)?.gameObject;
            if (extension == null)
            {
                extension = Terrain.CreateTerrainGameObject(data);
                extension.name = ExtensionName;
                extension.transform.SetParent(world, false);
            }
            extension.transform.position = core.transform.position + Vector3.right * original.size.x;
            var tile = extension.GetComponent<Terrain>();
            var collider = extension.GetComponent<TerrainCollider>();
            collider.terrainData = tile.terrainData = data;
            collider.enabled = false;
            tile.materialTemplate = core.materialTemplate;
            tile.heightmapPixelError = core.heightmapPixelError;
            tile.basemapDistance = core.basemapDistance;
            core.groupingID = tile.groupingID = 3;
            core.allowAutoConnect = tile.allowAutoConnect = true;
            core.SetNeighbors(null, null, tile, null);
            tile.SetNeighbors(core, null, null, null);
            EditorUtility.SetDirty(core);
            EditorUtility.SetDirty(tile);
            EditorUtility.SetDirty(collider);
        }

        public static void AlignTerrainTiles()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var world = GameObject.Find(VillaTripoAuthor.WorldName).transform;
            var core = world.Find("Terreno y caminos").GetComponentInChildren<Terrain>();
            ExtendGround(world, core);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo alinear el terreno de Tripo 03.");
            AssetDatabase.SaveAssets();
            foreach (var line in File.ReadLines(Evidence + "/project-source-hashes.tsv"))
            {
                var entry = line.Split('\t');
                if (Digest(entry[1]) != entry[0]) throw new InvalidOperationException("Cambió el original " + entry[1]);
            }
        }

        private static string Digest(string path)
        {
            using var stream = File.OpenRead(path);
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
        }
    }
}