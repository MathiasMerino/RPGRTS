using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    // Local authoring for the supplied skins. Gameplay and existing Warrior assets stay intact.
    public static class TripoClassIntegration
    {
        public const string Monk = "Assets/LocalOnly/Tripo/MonkHuman";
        public const string Mage = "Assets/LocalOnly/Tripo/MageHuman";

        public static string Visual(string root)
            => root + "/" + Path.GetFileName(root) + "_Visual.prefab";

        internal static GameObject Prepare(string root, string visualPath = null)
        {
            var stem = Path.GetFileName(root);
            var source = root + "/" + stem + ".fbx";
            var path = visualPath ?? Visual(root);
            var current = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (current != null) return current;
            var materialPath = root + "/" + stem + "_URP.mat";
            var mask = root + "/Textures/MetallicSmoothness.png";
            TripoWarriorPipeline.ConfigureTexture(root + "/Textures/BaseColor.jpg", true, false, 4096);
            TripoWarriorPipeline.ConfigureTexture(root + "/Textures/Normal.jpg", false, true, 2048);
            TripoWarriorPipeline.BuildMask(root, mask);
            var material = TripoWarriorPipeline.BuildMaterial(root, materialPath, mask);
            var importer = AssetImporter.GetAtPath(source) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("P2_FAIL missing FBX " + source);
            HumanoidImportPipeline.ConfigureFbx(importer);
            importer.bakeAxisConversion = true; importer.importAnimation = false;
            importer.importBlendShapes = false; importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.SaveAndReimport();
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(source);
            var sample = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            float height;
            try { height = HumanoidImportPipeline.MeasureSkinnedBounds(sample).size.y; }
            finally { Object.DestroyImmediate(sample); }
            if (height < .01f) throw new InvalidOperationException("P2_FAIL no measurable skinned geometry " + source);
            importer = (ModelImporter)AssetImporter.GetAtPath(source);
            importer.globalScale *= TripoWarriorPipeline.TargetHeight / height;
            importer.isReadable = false;
            importer.SaveAndReimport();
            fbx = AssetDatabase.LoadAssetAtPath<GameObject>(source);
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(WarriorAnimationAuthor.ProfilePath);
            var prefab = HumanoidImportPipeline.CreateCandidate(fbx, profile, material, path, 180);
            if (!CharacterVisualContract.CanUse(prefab, true, out var reason, true)) throw new InvalidOperationException("P2_FAIL " + stem + ": " + reason);
            Debug.Log("P2_TRIPO prepared " + stem + " source height " + height.ToString("F3") + " m");
            return prefab;
        }

        public static void PrepareAndPreview()
        {
            AssetDatabase.Refresh();
            var monk = Prepare(Monk); var mage = Prepare(Mage);
            AssetDatabase.SaveAssets();
            using var studio = new P2Studio();
            var images = new List<Texture2D>();
            foreach (var yaw in new[] { 18f, 140f })
                foreach (var prefab in new[] { AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath), monk, mage })
                {
                    var body = Object.Instantiate(prefab);
                    try
                    {
                        var animator = body.GetComponentInChildren<Animator>(true);
                        animator.enabled = true; animator.Rebind(); animator.Update(.35f);
                        foreach (var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen = true;
                        images.Add(studio.Shot(new Vector3(0, .92f, 0), yaw, 9, 4.8f, 512, 640));
                    }
                    finally { Object.DestroyImmediate(body); }
                }
            P2Studio.SaveSheet("P2_Tripo_ThreeClasses", images, 3);
        }

        public static void Activate()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(Production2Builder.CatalogPath);
            var prefabs = new[] { AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath),
                AssetDatabase.LoadAssetAtPath<GameObject>(Visual(Monk)), AssetDatabase.LoadAssetAtPath<GameObject>(Visual(Mage)) };
            var entries = new[] { catalog.FindEntry("warrior"), catalog.FindEntry("monk"), catalog.FindEntry("mage") };
            for (var i = 0; i < entries.Length; i++)
                if (entries[i] == null || !CharacterVisualContract.CanUse(prefabs[i], true, out _, true))
                    throw new InvalidOperationException("P2_FAIL incomplete class visuals; catalog unchanged");
            Undo.RecordObject(catalog, "Activate three approved local Tripo visuals");
            for (var i = 0; i < entries.Length; i++)
            {
                entries[i].ReplacementPrefab = prefabs[i]; entries[i].UseReplacement = true;
                entries[i].ReplacementRequiresAnimation = true; entries[i].IsProvisional = false;
                entries[i].ReferenceHeightMeters = TripoWarriorPipeline.TargetHeight;
            }
            EditorUtility.SetDirty(catalog); AssetDatabase.SaveAssets();
            Debug.Log("P2_TRIPO activated warrior, monk, mage; fallback references preserved");
        }
    }
}
