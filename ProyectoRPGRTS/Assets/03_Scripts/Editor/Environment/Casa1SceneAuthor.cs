using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class Casa1Author
    {
        public const float FoundationY = .018f;

        public static void Install()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var cottage = GameObject.Find(CottageName);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var box = cottage?.GetComponent<BoxCollider>();
            var obstacle = cottage?.GetComponent<NavMeshObstacle>();
            var cutaway = cottage?.GetComponent<RoofCutaway>();
            if (box == null || obstacle == null || cutaway == null || flow == null || !box.enabled || !obstacle.carving)
                throw new InvalidOperationException("Casa 1: falta la parcela original o su infraestructura de juego.");
            if (cottage.transform.Find(Name) != null || cottage.transform.Find(Casa1GroundAuthor.Name) != null)
                throw new InvalidOperationException("Casa 1: el piloto ya está instalado.");
            var before = CaptureLotPhysics(scene);
            var oldRenderers = cottage.GetComponentsInChildren<Renderer>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) ?? CreatePrefab(box);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, cottage.transform);
            instance.transform.localPosition = new Vector3(0, FoundationY, 0);
            // The reusable prefab has a footprint. This lot already has the same obstacle and collision.
            var instanceBox = instance.GetComponent<BoxCollider>();
            var instanceObstacle = instance.GetComponent<NavMeshObstacle>();
            instanceBox.enabled = false;
            instanceObstacle.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instanceBox);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instanceObstacle);
            foreach (var renderer in oldRenderers)
            {
                renderer.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            var newRenderers = instance.GetComponentsInChildren<MeshRenderer>();
            cutaway.Configure(flow.CameraRig.GetComponent<Camera>(), flow.Director.Hero.transform, newRenderers);
            PrefabUtility.RecordPrefabInstancePropertyModifications(cutaway);
            EditorUtility.SetDirty(cutaway);
            Casa1GroundAuthor.Place(cottage.transform);
            if (before != CaptureLotPhysics(scene) || HasActivePrefabFootprint(instance))
                throw new InvalidOperationException("Casa 1: el piloto cambió colisiones o navegación.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Casa 1: no se guardó la escena.");
            AssetDatabase.SaveAssets();
            Debug.Log($"CASA1 installed at {cottage.transform.position:F3}. Size {newRenderers[0].bounds.size:F3}; existing obstacle and physics unchanged.");
        }

        public static void RefineFoundationContact()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var house = GameObject.Find(CottageName)?.transform.Find(Name);
            if (house == null) throw new InvalidOperationException("Falta la casa instalada en el piloto.");
            var before = CaptureLotPhysics(scene);
            var position = house.localPosition;
            house.localPosition = new Vector3(position.x, FoundationY, position.z);
            PrefabUtility.RecordPrefabInstancePropertyModifications(house);
            Casa1GroundAuthor.RefreshSoilSurface();
            if (before != CaptureLotPhysics(scene) || HasActivePrefabFootprint(house.gameObject))
                throw new InvalidOperationException("La corrección visual cambió colisiones.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se guardó el ajuste de la base.");
            AssetDatabase.SaveAssets();
            Debug.Log("CASA1 foundation contact: stone apron restored; physics unchanged.");
        }

        private static string CaptureLotPhysics(Scene scene) => string.Join("\n", EnvironmentPhysicsSnapshot.Capture(scene)
            .Split('\n').Where(line => !line.Contains("/" + Name + "|")));

        private static bool HasActivePrefabFootprint(GameObject instance) =>
            instance.GetComponentsInChildren<Collider>().Any(collider => collider.enabled) ||
            instance.GetComponentsInChildren<NavMeshObstacle>().Any(obstacle => obstacle.enabled);

        private static GameObject CreatePrefab(BoxCollider footprint)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (model == null || material == null) throw new InvalidOperationException("Casa 1: ejecuta Prepare antes de instalar.");
            var size = new Vector2(footprint.size.x, footprint.size.z);
            var root = TripoEnvironmentPipeline.Build(model, null, material, 4.5f, 180, TripoFootprint.Building, size, Name);
            try
            {
                // The facade is short in the source. Raise it 11% while retaining the measured horizontal footprint.
                var visual = root.transform.GetChild(0);
                const float heightAdjustment = 5f / 4.5f;
                visual.localScale = Vector3.Scale(visual.localScale, new Vector3(1, heightAdjustment, 1));
                visual.localPosition = Vector3.Scale(visual.localPosition, new Vector3(1, heightAdjustment, 1));
                var box = root.GetComponent<BoxCollider>();
                var obstacle = root.GetComponent<NavMeshObstacle>();
                box.size = footprint.size;
                box.center = footprint.center;
                obstacle.size = box.size;
                obstacle.center = box.center;
                foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    renderer.receiveShadows = true;
                }
                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath) ?? throw new InvalidOperationException("Casa 1: no se guardó el prefab.");
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
