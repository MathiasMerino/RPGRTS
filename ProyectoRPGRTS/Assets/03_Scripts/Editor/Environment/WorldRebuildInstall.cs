using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        public const string RootName = "Valle del Umbral · entorno reconstruido";
        private const string Library = "Assets/23_Production2/Environment/WorldRebuild";
        private static System.Random random;
        private static Material soil, stone, grey, lime, moss, oak, bark, leaf, sage, wheat, meadow, gold, flower, cloth, blue, terracotta, slate, plaster, glass, iron;
        private static Camera view;
        private static Transform hero;

        public static void Install()
        {
            var scene = EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            if (GameObject.Find(RootName) != null) throw new InvalidOperationException("El entorno reconstruido ya está instalado.");
            var before = EnvironmentPhysicsSnapshot.Capture(scene);
            random = new System.Random(41187);
            var flow = Object.FindAnyObjectByType<DemoFlow>();
            var village = GameObject.Find("E07 Medieval Village");
            var cottage = GameObject.Find(Casa1Author.CottageName);
            if (flow == null || village == null || cottage == null) throw new InvalidOperationException("Faltan los anclajes de Production 2.0.");
            view = flow.CameraRig.GetComponent<Camera>();
            hero = flow.Director.Hero.transform;
            var house = cottage.transform.Find(Casa1Author.Name);
            if (house == null) throw new InvalidOperationException("Falta Casa 1 en la parcela.");
            Directory.CreateDirectory("Logs/WorldRebuild");
            File.WriteAllText("Logs/WorldRebuild/physics-before.txt", before);
            Materials();
            var root = new GameObject(RootName).transform;
            var oldVillage = GameObject.Find(Production2VillageArt.RootName);
            Hide(GameObject.Find("D01 Medieval Quarter")?.transform);
            Hide(GameObject.Find("ReferenceGround_40m")?.transform);
            Hide(village.transform, house);
            Hide(oldVillage?.transform, keepFireGround: true);
            Hide(GameObject.Find("UX01 Western muster ground")?.transform);
            Hide(GameObject.Find("ART-ENV-01 · frontera")?.transform);
            Hide(GameObject.Find("CORE-REFINE-01 · umbral de la posada")?.transform);
            var frontier = GameObject.Find("UX02 connected frontier world");
            if (frontier != null)
            {
                foreach (var name in new[] { "Forest physical floor", "Forest main road", "Ruins branch", "Woodland edge and landmarks", "Ruins entrance framing" })
                    Hide(frontier.transform.Find(name));
            }
            BuildGround(Group(root, "Terreno, caminos y plaza"));
            BuildDistrict(Group(root, "Barrio, plaza y huertos"), village.transform);
            BuildNature(Group(root, "Bosque, roquedos y sotobosque"), village.transform, frontier?.transform);
            BuildOuter(Group(root, "Campamento, puesto y ruinas"));
            Lighting(root, oldVillage);
            var after = EnvironmentPhysicsSnapshot.Capture(scene);
            File.WriteAllText("Logs/WorldRebuild/physics-after.txt", after);
            if (before != after) throw new InvalidOperationException("La reconstrucción visual cambió los colliders existentes.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se guardó el entorno.");
            AssetDatabase.SaveAssets();
            Debug.Log("WORLD_REBUILD: Production 2.0 saved with rebuilt world and exact original collider snapshot.");
        }

        private static void Hide(Transform area, Transform retain = null, bool keepFireGround = false)
        {
            if (area == null) return;
            foreach (var renderer in area.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!renderer.enabled || retain != null && renderer.transform.IsChildOf(retain) ||
                    keepFireGround && renderer.GetComponentInParent<AmbientEmitter>() != null) continue;
                renderer.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
        }

        private static void Materials()
        {
            EnvironmentMaterials.Folder(Library + "/Meshes");
            EnvironmentMaterials.Folder(Library + "/Materials");
            var earth = Existing("Earth");
            soil = Tone("Valley Soil", earth, new Color(.89f, .88f, .78f));
            soil.SetTexture("_BaseMap", Map("Valley_Base.png", false, false));
            soil.SetTexture("_BumpMap", Map("Valley_Normal.png", true, false));
            soil.EnableKeyword("_NORMALMAP"); soil.SetFloat("_BumpScale", .82f); soil.SetFloat("_Smoothness", .13f);
            EditorUtility.SetDirty(soil);
            stone = Tone("Weathered Paving", Existing("Stone"), new Color(.86f, .78f, .65f));
            grey = Tone("Cliff Stone", Existing("Stone"), new Color(.65f, .62f, .55f));
            lime = Tone("Warm Stone", Existing("Stone"), new Color(1f, .87f, .72f));
            moss = Tone("Lichen", Existing("Ground"), new Color(.66f, .71f, .38f));
            oak = Tone("Cured Oak", Existing("Oak"), new Color(.74f, .58f, .42f));
            bark = Tone("Oak Bark", Existing("Oak"), new Color(.57f, .48f, .34f));
            leaf = Tone("Oak Foliage", Existing("Foliage"), new Color(1, .99f, .85f));
            leaf.SetTexture("_BaseMap", Map("Oak_Leaves.png", false, true));
            leaf.SetTexture("_BumpMap", null); leaf.DisableKeyword("_NORMALMAP");
            leaf.SetFloat("_AlphaClip", 1); leaf.SetFloat("_Cutoff", .37f); leaf.SetFloat("_Cull", 0);
            leaf.EnableKeyword("_ALPHATEST_ON"); leaf.SetOverrideTag("RenderType", "TransparentCutout"); leaf.renderQueue = (int)RenderQueue.AlphaTest;
            leaf.SetFloat("_Smoothness", .14f); EditorUtility.SetDirty(leaf);
            sage = Tone("Fern", Existing("Foliage"), new Color(.53f, .70f, .30f));
            meadow = Tone("Meadow", Existing("Foliage"), new Color(.72f, .82f, .41f));
            wheat = Tone("Dry Grass", Existing("Foliage"), new Color(.91f, .82f, .44f));
            gold = Tone("Ochre Flower", null, new Color(.85f, .56f, .11f));
            flower = Tone("Heather Flower", null, new Color(.62f, .30f, .53f));
            cloth = Tone("Rust Cloth", null, new Color(.36f, .095f, .046f));
            blue = Tone("Natural Linen", null, new Color(.74f, .56f, .30f));
            terracotta = Tone("Fired Clay", Existing("Slate"), new Color(.62f, .30f, .18f));
            slate = Tone("Damp Slate", Existing("Slate"), new Color(.50f, .54f, .53f));
            plaster = Tone("Lime Plaster", Existing("Plaster"), new Color(.80f, .67f, .50f));
            iron = Tone("Forged Iron", Existing("Iron"), new Color(.44f, .42f, .34f));
            glass = Tone("Window Amber", null, new Color(.71f, .32f, .045f));
            glass.EnableKeyword("_EMISSION"); glass.SetColor("_EmissionColor", new Color(1f, .41f, .07f) * 1.35f); EditorUtility.SetDirty(glass);
        }

        private static Material Existing(string name) => AssetDatabase.LoadAssetAtPath<Material>($"Assets/06_Environment/Medieval/Materials/{name}.mat");
        private static Material Tone(string name, Material source, Color color)
        {
            var path = $"{Library}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = source != null ? new Material(source) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.name = name;
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D Map(string name, bool normal, bool alpha)
        {
            var path = $"{Library}/Textures/{name}";
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) throw new InvalidOperationException("Falta " + path);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normal;
            importer.alphaIsTransparency = alpha;
            importer.mipMapsPreserveCoverage = alpha;
            importer.alphaTestReferenceValue = .37f;
            importer.anisoLevel = 4;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Transform Group(Transform parent, string name, Vector3 position = default)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            group.localPosition = position;
            return group;
        }

        private static MeshRenderer Save(Transform parent, string name, FrontierArtMesh art, bool shadows = true, Vector3 position = default)
        {
            var node = Group(parent, name, position);
            art.Save(node, name, AssetDatabase.GenerateUniqueAssetPath($"{Library}/Meshes/{name}.asset"), shadows);
            return node.GetComponent<MeshRenderer>();
        }

        private static void Cut(Transform owner, params Renderer[] renderers)
        {
            var cut = owner.GetComponent<RoofCutaway>();
            if (cut == null) cut = owner.gameObject.AddComponent<RoofCutaway>();
            cut.Configure(view, hero, renderers);
        }

        private static float R(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static void Lighting(Transform root, GameObject previous)
        {
            var oldGrade = previous?.transform.Find("P2 atmosfera de aldea");
            if (oldGrade != null) oldGrade.GetComponent<Volume>().enabled = false;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, AssetDatabase.GenerateUniqueAssetPath(Library + "/Valley grade.asset"));
            var colors = profile.Add<ColorAdjustments>(true);
            colors.postExposure.Override(.20f); colors.contrast.Override(10); colors.saturation.Override(4);
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.12f); bloom.intensity.Override(.24f); bloom.scatter.Override(.58f);
            var balance = profile.Add<WhiteBalance>(true); balance.temperature.Override(5);
            var vignette = profile.Add<Vignette>(true); vignette.intensity.Override(.21f); vignette.smoothness.Override(.42f);
            var tone = profile.Add<Tonemapping>(true); tone.mode.Override(TonemappingMode.ACES);
            foreach (var component in profile.components) AssetDatabase.AddObjectToAsset(component, profile);
            var volume = Group(root, "Luz de tarde · gradación URP").gameObject.AddComponent<Volume>();
            volume.isGlobal = true; volume.priority = 45; volume.sharedProfile = profile;
            EditorUtility.SetDirty(profile);
            var sun = GameObject.Find("Directional Light").GetComponent<Light>();
            sun.transform.rotation = Quaternion.Euler(42, -36, 0);
            sun.color = new Color(1f, .82f, .61f);
            sun.intensity = 1.46f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .85f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.50f, .57f, .64f);
            RenderSettings.ambientEquatorColor = new Color(.39f, .40f, .32f);
            RenderSettings.ambientGroundColor = new Color(.28f, .25f, .20f);
            RenderSettings.fogColor = new Color(.46f, .43f, .34f);
            RenderSettings.fogDensity = .0035f;
        }
    }
}
