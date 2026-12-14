using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static class Chapter01Author
    {
        private const string Data = "Assets/Art/Environments/Aethernia/Chapter01";
        private const string Evidence = "Logs/Chapter01";
        private static readonly Vector3 Camp = new(9.4f, 0, -9.6f);

        [MenuItem("Tools/Aethernia/Open Chapter I Gameplay")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
        }

        public static void Create()
        {
            if (File.Exists(Chapter01Flow.ScenePath)) throw new InvalidOperationException("Ya existe la escena del capitulo.");
            var originals = new[] { VillaTripoAuthor.Main, VillaTripoAuthor.Scene, VillaTripoAuthor.RefinementScene, TripoIntegration03.ScenePath };
            var hashes = originals.Concat(originals.Select(p => p + ".meta")).ToDictionary(p => p, Hash);
            var scene = EditorSceneManager.OpenScene(TripoIntegration03.ScenePath, OpenSceneMode.Single);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var world = flow.GetComponent<WorldExploration>();
            var quest = Object.FindAnyObjectByType<LostCargoController>();
            var anchors = GameObject.Find(VillaTripoAuthor.WorldName).transform.Find("Anclajes RPG y RTS");
            var merchant = Find(Chapter01Log.Merchant);
            var root = new GameObject("Capítulo I · La frontera olvidada");
            var camp = Point(root.transform, Chapter01Log.Camp, "Tarek · campamento", Camp, "Hablar");
            var commander = Point(root.transform, Chapter01Log.Commander, "Darien · comandante", new Vector3(6.7f, 0, -11.1f), "Hablar");
            var wagon = Point(root.transform, Chapter01Log.Wagon, "Carreta abandonada", quest.Cargo.transform.position, "Examinar");
            quest.Cargo.gameObject.SetActive(false);
            var mill = Point(root.transform, Chapter01Log.Mill, "Molino del paso", new Vector3(20.6f, 0, -13.5f), "Examinar");
            AddVillager(camp, "VillagerMan", 130);
            AddVillager(commander, "VillagerMan", 145);
            EnvironmentMaterials.Folder(Data);
            PlaceMill(root.transform);
            PlaceDefensePost(root.transform, flow.Director.Rts.ArenaOffset + new Vector3(-.5f, 0, 12.8f));

            var rules = Object.Instantiate(flow.Session.Rules);
            var progression = Object.Instantiate(rules.Progression);
            progression.Rewards = progression.Rewards.Concat(Chapter01Log.Missions.Select(m => new ExperienceReward(m.Completion, m.Experience)))
                .Concat(new[] {new ExperienceReward("ch01:wagon-threat:combat", 6), new ExperienceReward("ch01:mill-threat:combat", 8)}).ToArray();
            progression.Classes = progression.Classes.Select(c => new ClassGrowth(c.ClassId, c.Primary, c.Secondary,
                c.HealthPerLevel, c.TechniqueId, c.ClassId == "monk" ? "Palma impactante" : c.TechniqueTitle,
                c.TechniqueDamage, c.TechniqueAccuracy, c.TechniqueRange)).ToArray();
            AssetDatabase.CreateAsset(progression, Data + "/Progression.asset");
            rules.Progression = progression;
            AssetDatabase.CreateAsset(rules, Data + "/Rules.asset");
            flow.Session.Configure(rules);
            ApplyLocalContent(flow, wagon);
            flow.SetLocalSaveFile(Chapter01Flow.Slot);
            var chapter = flow.gameObject.AddComponent<Chapter01Flow>();
            chapter.Configure(flow, world, quest.Npc, merchant, camp, commander, wagon, mill, anchors.Find("Plaza"));
            EditorUtility.SetDirty(flow.Session);
            EditorUtility.SetDirty(flow);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, Chapter01Flow.ScenePath))
                throw new InvalidOperationException("No se guardo el capitulo.");
            AssetDatabase.SaveAssets();
            foreach (var source in hashes)
                if (Hash(source.Key) != source.Value) throw new InvalidOperationException("Cambió el original " + source.Key);
            Directory.CreateDirectory(Evidence);
            File.WriteAllLines(Evidence + "/sources.tsv", hashes.Select(item => $"{item.Value}\t{item.Key}"));
            Debug.Log($"CHAPTER01: plaza={anchors.Find("Plaza").position:F2}, Mara={quest.Npc.transform.position:F2}, Elia={merchant.transform.position:F2}, Tarek={camp.transform.position:F2}, carreta={wagon.transform.position:F2}, molino={mill.transform.position:F2}");
        }

        public static void RefreshStoryProps()
        {
            var scene = EditorSceneManager.OpenScene(Chapter01Flow.ScenePath);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            ApplyLocalContent(flow, Find(Chapter01Log.Wagon));
            foreach (var id in new[] { Chapter01Log.Camp, Chapter01Log.Commander, Chapter01Log.Wagon, Chapter01Log.Mill })
            {
                var point = Find(id);
                foreach (var duplicate in point.GetComponents<InteractionPoint>().Where(item => item != point)) Object.DestroyImmediate(duplicate);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se guardaron los elementos del capitulo.");
            AssetDatabase.SaveAssets();
        }

        private static void ApplyLocalContent(DemoFlow flow, InteractionPoint wagon)
        {
            var path = Data + "/Content.asset";
            var content = AssetDatabase.LoadAssetAtPath<DemoContent>(path);
            if (content == null)
            {
                content = Object.Instantiate(flow.Content);
                content.Intro = new[] {
                    "LA FRONTERA OLVIDADA\n\nLos caminos de la frontera han perdido sus caravanas. Los hogares del cruce afrontan el invierno con las reservas casi vacías.",
                    "UN NUEVO COMIENZO\n\nAcabas de llegar al cruce. Busca a Mara junto al sendero, visita la plaza y pregunta por Tarek en el campamento.",
                    "EL ASENTAMIENTO DEPENDE DEL CAMINO\n\nAyuda a sus habitantes y decide cómo recuperar las provisiones. El Registro conserva tus objetivos y las consecuencias de tus decisiones."
                };
                AssetDatabase.CreateAsset(content, path);
            }
            flow.Content = content;
            EditorUtility.SetDirty(flow);

            if (wagon.transform.Find("Carreta de Elia") != null) return;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/02_Prefabs/Environment/VillageE07/Props/Handcart_240cm.prefab");
            var cart = (GameObject)PrefabUtility.InstantiatePrefab(prefab, wagon.transform);
            cart.name = "Carreta de Elia";
            cart.transform.SetLocalPositionAndRotation(new Vector3(-.25f, -.016f, .48f), Quaternion.Euler(0, 22, 0));
            foreach (var collider in cart.GetComponentsInChildren<Collider>()) collider.enabled = true;
            foreach (var obstacle in cart.GetComponentsInChildren<NavMeshObstacle>()) { obstacle.enabled = true; obstacle.carving = true; }
        }

        private static InteractionPoint Find(string id) =>
            Object.FindObjectsByType<InteractionPoint>(FindObjectsInactive.Include).Single(p => p.FactId == id);

        private static InteractionPoint Point(Transform root, string id, string label, Vector3 position, string action)
        {
            var node = new GameObject(label);
            node.transform.SetParent(root, false);
            if (!NavMesh.SamplePosition(position, out var nav, 2f, NavMesh.AllAreas))
                throw new InvalidOperationException("La interacción queda fuera del NavMesh: " + label);
            node.transform.position = nav.position;
            var point = node.AddComponent<InteractionPoint>();
            node.AddComponent<WorldInteractable>().Action = action;
            point.Configure(id, label);
            var trigger = node.AddComponent<SphereCollider>();
            trigger.center = Vector3.up * .75f; trigger.radius = .6f; trigger.isTrigger = true;
            return point;
        }

        private static void AddVillager(InteractionPoint point, string model, float yaw)
        {
            var path = $"Assets/LocalOnly/Tripo/{model}/{model}_Visual.prefab";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null) throw new InvalidOperationException("Falta el aldeano " + model);
            var actor = (GameObject)PrefabUtility.InstantiatePrefab(asset, point.transform);
            actor.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        }

        private static void PlaceMill(Transform root)
        {
            // The Tripo wheel is separated; the source mill body incorporates a stretch of riverbank.
            // Reuse the farmhouse, without importing or layering that bank over the Unity Terrain.
            var farm = GameObject.Find("Casa junto a los cultivos").transform;
            var mill = new GameObject("Rueda y canal del molino").transform;
            mill.SetParent(root, false);
            mill.position = farm.TransformPoint(new Vector3(-2.25f, 0, .1f));
            mill.rotation = farm.rotation;
            var wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/23_Production2/Environment/WorldRebuild/Materials/Cured Oak.mat");
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/23_Production2/Environment/WorldRebuild/Materials/Weathered Paving.mat");
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(TripoIntegration03.SegmentedReference);
            var source = model.GetComponentsInChildren<MeshFilter>().Single(f => f.name == "tripo_part_29");
            var visual = new GameObject("Aspas Tripo · parte 29");
            visual.transform.SetParent(mill, false);
            var native = source.sharedMesh.bounds;
            var ratio = 2.8f / Mathf.Max(native.size.x, native.size.y, native.size.z);
            visual.transform.localScale = Vector3.one * ratio;
            visual.transform.localPosition = Vector3.up * 2.22f - native.center * ratio;
            visual.AddComponent<MeshFilter>().sharedMesh = source.sharedMesh;
            visual.AddComponent<MeshRenderer>().sharedMaterials = source.GetComponent<MeshRenderer>().sharedMaterials;
            var frame = new FrontierArtMesh();
            frame.Beam(wood, new Vector3(-.24f, 2.22f, 0), new Vector3(.68f, 2.22f, 0), .18f, .18f);
            frame.Block(stone, new Vector3(-.32f, .18f, 0), new Vector3(.62f, .34f, 2.12f), .06f, Quaternion.identity);
            frame.Save(mill, "Canal y eje", Data + "/Mill foundation.asset");
        }

        private static void PlaceDefensePost(Transform root, Vector3 position)
        {
            var mesh = new FrontierArtMesh();
            var library = "Assets/23_Production2/Environment/WorldRebuild/Materials/";
            var stone = AssetDatabase.LoadAssetAtPath<Material>(library + "Weathered Paving.mat");
            var wood = AssetDatabase.LoadAssetAtPath<Material>(library + "Cured Oak.mat");
            var node = new GameObject("Hito de defensa").transform;
            node.SetParent(root, false); node.position = position;
            mesh.Block(stone, Vector3.up * .17f, new Vector3(.65f,.34f,.65f), .07f, Quaternion.identity);
            mesh.Block(wood, Vector3.up * .62f, new Vector3(.18f,1.05f,.16f), .035f, Quaternion.identity);
            mesh.Save(node, "Hito", Data + "/Defense post.asset");
        }

        private static string Hash(string path)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "");
        }
    }
}