using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Aethernia.Editor.Environment
{
    // PRODUCTION 2.0: pase artistico de la aldea humana. Todo es visual: sin colisiones nuevas, sin tocar NavMesh ni interacciones.
    // La utileria grande solo ocupa zonas que el NavMesh ya declara no transitables.
    public static class Production2VillageArt
    {
        public const string Library = "Assets/06_Environment/Production2";
        public const string RootName = "P2 · Aldea humana (visual)";
        private static Random random;
        private static float Next(float min, float max) => min + (float)random.NextDouble() * (max - min);
        // Escalon suave tipo GLSL (Mathf.SmoothStep interpola, no umbraliza).
        private static float Step(float from, float to, float x) { var t = Mathf.Clamp01((x - from) / (to - from)); return t * t * (3 - 2 * t); }

        private static Material Find(string name)
        {
            foreach (var guid in AssetDatabase.FindAssets(name + " t:Material", new[] { "Assets/06_Environment" }))
            { var path = AssetDatabase.GUIDToAssetPath(guid); if (Path.GetFileNameWithoutExtension(path) == name) return AssetDatabase.LoadAssetAtPath<Material>(path); }
            throw new InvalidOperationException("P2_FAIL material " + name);
        }
        private static Material Flat(string name, Color color, float smoothness = .08f, Color? emission = null)
        {
            var path = Library + "/Materials/" + name + ".mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(material, path); }
            material.SetColor("_BaseColor", color); material.SetFloat("_Smoothness", smoothness); material.SetFloat("_Metallic", 0); material.enableInstancing = true;
            if (emission.HasValue) { material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", emission.Value); material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            EditorUtility.SetDirty(material); return material;
        }
        private static Texture2D Texture(string name, int size, Func<float, float, Color> pixel, bool alpha)
        {
            var path = Library + "/Textures/" + name + ".png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false); var colors = new Color[size * size];
                for (var y = 0; y < size; y++) for (var x = 0; x < size; x++) colors[y * size + x] = pixel(x / (float)size, y / (float)size);
                texture.SetPixels(colors); texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); Object.DestroyImmediate(texture); AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.wrapMode = alpha ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; importer.alphaIsTransparency = alpha; importer.anisoLevel = 8; importer.maxTextureSize = size; importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        // Ruido que repite sin costura mezclando cuatro desplazamientos.
        private static float Tile(float u, float v, float frequency, float seed)
        {
            float N(float a, float b) => Mathf.PerlinNoise(seed + a * frequency, seed * 1.7f + b * frequency);
            return N(u, v) * (1 - u) * (1 - v) + N(u - 1, v) * u * (1 - v) + N(u, v - 1) * (1 - u) * v + N(u - 1, v - 1) * u * v;
        }
        private static Material Grass()
        {
            var texture = Texture("P2_Pradera", 1024, (u, v) =>
            {
                var macro = Tile(u, v, 3, 11); var mid = Tile(u, v, 11, 37); var fine = Tile(u, v, 90, 53); var blade = Tile(u, v, 260, 71);
                var color = Color.Lerp(new Color(.20f, .31f, .12f), new Color(.34f, .40f, .16f), Step(.3f, .75f, macro * .6f + mid * .4f));
                color = Color.Lerp(color, new Color(.43f, .40f, .20f), Step(.55f, .8f, mid) * .5f);
                color = Color.Lerp(color, new Color(.14f, .24f, .10f), Step(.55f, .8f, 1 - macro) * .5f);
                color *= .82f + .28f * fine + .14f * (blade - .5f); color.a = 1; return color;
            }, false);
            var material = Flat("P2_Pradera", Color.white, .05f); material.SetTexture("_BaseMap", texture); material.SetTextureScale("_BaseMap", new Vector2(1 / 14f, 1 / 14f)); return material;
        }
        private static Material Patch(string name, Color color)
        {
            var mask = Texture("P2_ManchaSuave", 256, (u, v) =>
            {
                float dx = u - .5f, dy = v - .5f; var angle = Mathf.Atan2(dy, dx); var edge = .34f + .12f * Mathf.PerlinNoise(3 + Mathf.Cos(angle) * 1.6f, 5 + Mathf.Sin(angle) * 1.6f);
                var a = 1 - Step(edge * .3f, edge, Mathf.Sqrt(dx * dx + dy * dy)); a *= .65f + .35f * Mathf.PerlinNoise(u * 9, v * 9); return new Color(1, 1, 1, a);
            }, true);
            var material = Flat(name, color, .03f); material.SetTexture("_BaseMap", mask);
            material.SetFloat("_Surface", 1); material.SetFloat("_Blend", 0); material.SetFloat("_BlendModePreserveSpecular", 0); material.SetOverrideTag("RenderType", "Transparent");
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0); material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); material.DisableKeyword("_ALPHAPREMULTIPLY_ON"); material.renderQueue = (int)RenderQueue.Transparent - 50; material.SetShaderPassEnabled("ShadowCaster", false);
            return material;
        }

        private static GameObject Kit(string name, Action<FrontierArtMesh> build, bool shadows = true)
        {
            var path = Library + "/Prefabs/" + name + ".prefab"; var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (prefab != null) return prefab;
            var root = new GameObject(name); var mesh = new FrontierArtMesh(); build(mesh); mesh.Save(root.transform, name, Library + "/Meshes/" + name + ".asset", shadows);
            prefab = PrefabUtility.SaveAsPrefabAsset(root, path); Object.DestroyImmediate(root); return prefab;
        }
        private static void DoubleFace(FrontierArtMesh mesh, Material material, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { mesh.Face(material, a, b, c, d); mesh.Face(material, d, c, b, a); }

        private static Dictionary<string, GameObject> BuildKit()
        {
            Material oak = Find("Oak"), dark = Find("DarkOak"), aged = Find("AgedOak"), iron = Find("Iron"), grey = Find("GreyStone"), warm = Find("WarmStone"), ember = Find("EmberGlass"), slate = Find("Slate");
            Material carex = Find("Carex oliva"), fern = Find("Helecho verde"), ochre = Find("Brote ocre"), cloth = Find("Lona roja de almagre");
            var straw = Flat("P2_Paja", new Color(.70f, .57f, .26f)); var rope = Flat("P2_Cuerda", new Color(.36f, .27f, .15f));
            var petals = new[] { Flat("P2_FlorAmarilla", new Color(.92f, .76f, .18f)), Flat("P2_FlorBlanca", new Color(.92f, .90f, .82f)), Flat("P2_FlorVioleta", new Color(.52f, .36f, .72f)) };
            var glow = Flat("P2_Brasa", new Color(.9f, .35f, .08f), .2f, new Color(2.6f, .8f, .15f));
            var kit = new Dictionary<string, GameObject>(); var shape = new Random(2027);
            float R(float a, float b) => a + (float)shape.NextDouble() * (b - a);
            void Tuft(FrontierArtMesh mesh, Material material, int blades, float height, float spread)
            {
                for (var i = 0; i < blades; i++)
                {
                    var angle = i * Mathf.PI * 2 / blades + R(-.3f, .3f); var direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)); var a = direction * R(0, .05f);
                    mesh.Leaf(material, a, a + direction * spread * R(.6f, 1.2f) + Vector3.up * height * R(.7f, 1.15f), R(.018f, .032f), height * .25f);
                }
            }
            kit["Tuft0"] = Kit("P2_Mata_Hierba_A", m => Tuft(m, carex, 9, .34f, .22f), false); kit["Tuft1"] = Kit("P2_Mata_Hierba_B", m => Tuft(m, fern, 12, .26f, .28f), false);
            kit["Tuft2"] = Kit("P2_Mata_Hierba_Seca", m => Tuft(m, ochre, 8, .42f, .16f), false);
            for (var f = 0; f < 3; f++)
            {
                var petal = petals[f];
                kit["Flower" + f] = Kit("P2_Flores_" + "ABC"[f], m =>
                {
                    Tuft(m, fern, 7, .18f, .2f);
                    for (var i = 0; i < 6; i++) { var p = new Vector3(R(-.24f, .24f), R(.16f, .3f), R(-.24f, .24f)); m.Beam(fern, new Vector3(p.x * .6f, 0, p.z * .6f), p, .012f, .012f); m.Block(petal, p, new Vector3(.07f, .035f, .07f), .02f, Quaternion.Euler(0, R(0, 90), 0)); }
                }, false);
            }
            kit["Hay"] = Kit("P2_Bala_De_Heno", m =>
            { m.Block(straw, new Vector3(0, .36f, 0), new Vector3(1.15f, .72f, .72f), .12f, Quaternion.identity); foreach (var x in new[] { -.3f, .3f }) m.Block(rope, new Vector3(x, .36f, 0), new Vector3(.035f, .75f, .75f), .12f, Quaternion.identity); });
            kit["Campfire"] = Kit("P2_Fogata_De_Piedra", m =>
            {
                for (var i = 0; i < 10; i++) { var a = i * Mathf.PI * 2 / 10; m.Block(grey, new Vector3(Mathf.Cos(a) * .58f, .09f, Mathf.Sin(a) * .58f), new Vector3(R(.24f, .34f), R(.14f, .22f), R(.2f, .28f)), .07f, Quaternion.Euler(R(-8, 8), -a * Mathf.Rad2Deg, R(-8, 8))); }
                for (var i = 0; i < 5; i++) { var a = i * Mathf.PI * 2 / 5 + .3f; m.Beam(dark, new Vector3(Mathf.Cos(a) * .36f, .06f, Mathf.Sin(a) * .36f), new Vector3(-Mathf.Cos(a) * .06f, .42f, -Mathf.Sin(a) * .06f), .09f, .09f); }
                m.Block(glow, new Vector3(0, .07f, 0), new Vector3(.5f, .09f, .5f), .16f, Quaternion.identity);
                foreach (var side in new[] { -1f, 1f }) m.Beam(aged, new Vector3(-.7f, .17f, side * 1.25f), new Vector3(.7f, .17f, side * 1.25f), .3f, .3f);
            });
            kit["Forge"] = Kit("P2_Fragua_Al_Aire", m =>
            {
                m.Block(warm, new Vector3(0, .42f, 0), new Vector3(1.5f, .84f, 1.05f), .08f, Quaternion.identity); m.Block(glow, new Vector3(0, .86f, 0), new Vector3(.8f, .06f, .55f), .1f, Quaternion.identity);
                m.Block(grey, new Vector3(0, 1.5f, -.36f), new Vector3(1.5f, 1.3f, .3f), .06f, Quaternion.identity); m.Block(grey, new Vector3(0, 2.5f, -.3f), new Vector3(.7f, 1.0f, .5f), .06f, Quaternion.identity);
                foreach (var x in new[] { -.82f, .82f }) m.Beam(dark, new Vector3(x, 0, .62f), new Vector3(x, 2.3f, .62f), .13f, .13f);
                m.Beam(dark, new Vector3(-.95f, 2.3f, .62f), new Vector3(.95f, 2.3f, .62f), .13f, .13f); DoubleFace(m, slate, new Vector3(-1.05f, 2.36f, .85f), new Vector3(-1.05f, 2.75f, -.5f), new Vector3(1.05f, 2.75f, -.5f), new Vector3(1.05f, 2.36f, .85f));
                var anvil = new Vector3(1.55f, 0, .55f); m.Block(dark, anvil + Vector3.up * .26f, new Vector3(.42f, .52f, .42f), .08f, Quaternion.Euler(0, 20, 0));
                m.Block(iron, anvil + Vector3.up * .6f, new Vector3(.22f, .16f, .2f), .04f, Quaternion.Euler(0, 20, 0)); m.Block(iron, anvil + Vector3.up * .74f, new Vector3(.58f, .13f, .2f), .04f, Quaternion.Euler(0, 20, 0));
            });
            kit["Tower"] = Kit("P2_Torre_De_Vigia", m =>
            {
                foreach (var x in new[] { -1f, 1f }) foreach (var z in new[] { -1f, 1f })
                { m.Beam(oak, new Vector3(x * 1.2f, 0, z * 1.2f), new Vector3(x * .95f, 5.9f, z * .95f), .2f, .2f); m.Beam(dark, new Vector3(x * 1.17f, .6f, z * 1.17f), new Vector3(-x * 1.02f * (z > 0 ? 1 : -1) * (x > 0 ? 1 : -1), 3.9f, z * 1.02f), .1f, .1f); }
                m.Block(aged, new Vector3(0, 4.1f, 0), new Vector3(2.5f, .14f, 2.5f), .05f, Quaternion.identity);
                for (var side = 0; side < 4; side++)
                { var q = Quaternion.Euler(0, side * 90, 0); m.Beam(oak, q * new Vector3(-1.2f, 5.0f, 1.2f), q * new Vector3(1.2f, 5.0f, 1.2f), .1f, .1f); m.Beam(oak, q * new Vector3(-1.2f, 4.55f, 1.2f), q * new Vector3(1.2f, 4.55f, 1.2f), .08f, .08f); DoubleFace(m, slate, q * new Vector3(-1.6f, 5.75f, 1.6f), q * new Vector3(0, 7.1f, 0), q * new Vector3(0, 7.1f, 0) + Vector3.up * .001f, q * new Vector3(1.6f, 5.75f, 1.6f)); }
                for (var step = 0; step < 9; step++) m.Beam(dark, new Vector3(-.28f, .45f + step * .43f, 1.36f), new Vector3(.28f, .45f + step * .43f, 1.36f), .05f, .05f);
                foreach (var x in new[] { -.3f, .3f }) m.Beam(oak, new Vector3(x, 0, 1.45f), new Vector3(x, 4.2f, 1.3f), .07f, .07f);
            });
            kit["Wall"] = Kit("P2_Muro_Seco_3m", m =>
            {
                for (var course = 0; course < 3; course++)
                    for (var x = -1.4f + (course % 2) * .2f; x < 1.4f;) { var w = R(.32f, .55f); m.Block(course == 1 ? warm : grey, new Vector3(x + w * .5f, .14f + course * .25f, R(-.04f, .04f)), new Vector3(w - .03f, R(.22f, .27f), R(.36f, .46f)), .06f, Quaternion.Euler(0, R(-5, 5), R(-3, 3))); x += w; }
            });
            kit["Banner"] = Kit("P2_Estandarte_De_Aldea", m =>
            {
                m.Beam(oak, Vector3.zero, new Vector3(0, 3.6f, 0), .1f, .1f); m.Beam(dark, new Vector3(-.05f, 3.3f, 0), new Vector3(.85f, 3.3f, 0), .06f, .06f);
                DoubleFace(m, cloth, new Vector3(.08f, 3.26f, 0), new Vector3(.8f, 3.26f, 0), new Vector3(.8f, 2.0f, .04f), new Vector3(.08f, 1.8f, .04f)); m.Block(grey, new Vector3(0, .12f, 0), new Vector3(.5f, .24f, .5f), .1f, Quaternion.identity);
            });
            AssetDatabase.SaveAssets(); return kit;
        }

        private static GameObject Place(GameObject prefab, Transform parent, Vector3 position, float yaw, float scale = 1, bool shadows = true)
        {
            var node = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent); node.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); node.transform.localScale = Vector3.one * scale;
            foreach (var collider in node.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
            foreach (var obstacle in node.GetComponentsInChildren<NavMeshObstacle>(true)) obstacle.enabled = false;
            foreach (var behaviour in node.GetComponentsInChildren<MonoBehaviour>(true)) if (behaviour != null && !(behaviour is UniversalAdditionalLightData)) behaviour.enabled = false;
            foreach (var light in node.GetComponentsInChildren<Light>(true)) light.enabled = false;
            if (!shadows) foreach (var renderer in node.GetComponentsInChildren<Renderer>(true)) renderer.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(node, StaticEditorFlags.BatchingStatic); return node;
        }
        private static bool Walkable(Vector3 point, float radius) => NavMesh.SamplePosition(point, out _, radius, NavMesh.AllAreas);

        public static void Dress()
        {
            var existing = GameObject.Find(RootName); if (existing != null) throw new InvalidOperationException("P2_FAIL village already dressed; use Redress during authoring only.");
            foreach (var folder in new[] { "/Materials", "/Textures", "/Meshes", "/Prefabs" }) EnvironmentMaterials.Folder(Library + folder);
            random = new Random(2026); var kit = BuildKit();
            Material[] patches = { Patch("P2_Mancha_Hierba_Oscura", new Color(.10f, .19f, .07f, .6f)), Patch("P2_Mancha_Hierba_Seca", new Color(.50f, .47f, .22f, .5f)), Patch("P2_Mancha_Tierra", new Color(.33f, .24f, .15f, .6f)), Patch("P2_Mancha_Hierba_Viva", new Color(.30f, .44f, .14f, .5f)) };

            // Exclusiones: volumenes de objetos y superficies de camino/plaza ya presentes.
            var solids = new List<Bounds>(); var paths = new List<Bounds>(); var buildings = new List<Bounds>(); var grounds = 0; var flat = new Dictionary<string, float>();
            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var b = renderer.bounds; var area = b.size.x * b.size.z;
                if (b.size.y > .6f && area < 900) { b.Expand(new Vector3(.5f, 0, .5f)); solids.Add(b); }
                else if (b.size.y <= .6f && renderer.sharedMaterial != null)
                {
                    var material = renderer.sharedMaterial.name; flat[material] = (flat.TryGetValue(material, out var sum) ? sum : 0) + area;
                    // El cesped existente usa celdas con borde alfa: se conserva y se enriquece con manchas; solo tierra y piedra cuentan como camino.
                    var soil = material.Contains("Grass") || material.Contains("Ground") || material.Contains("Forest") || material.Contains("Leaf") || material.Contains("Helecho") || material.Contains("Carex") || material.Contains("Brote") || material.StartsWith("P2_");
                    if (soil) grounds++; else if (area < 700 && area > .5f) { b.Expand(new Vector3(.3f, 0, .3f)); paths.Add(b); }
                }
            }
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Where(r => r.name.StartsWith("E07")))
                foreach (var architecture in root.GetComponentsInChildren<Transform>().Where(t => t.name == "Architecture"))
                    foreach (Transform building in architecture)
                    {
                        // Preferir el volumen fisico de los muros: los aleros del tejado sobresalen del paso real.
                        var walls = building.GetComponentsInChildren<Collider>().Where(c => c.enabled && !c.isTrigger).ToArray(); var rs = building.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue;
                        var b = walls.Length > 0 ? walls[0].bounds : rs[0].bounds; if (walls.Length > 0) foreach (var w in walls) b.Encapsulate(w.bounds); else { foreach (var r in rs) b.Encapsulate(r.bounds); b.Expand(new Vector3(-1f, 0, -1f)); }
                        buildings.Add(b);
                    }
            bool Inside(List<Bounds> list, Vector3 p) { foreach (var b in list) if (p.x > b.min.x && p.x < b.max.x && p.z > b.min.z && p.z < b.max.z) return true; return false; }

            var rootNode = new GameObject(RootName); Transform Group(string name) { var g = new GameObject(name).transform; g.SetParent(rootNode.transform, false); return g; }
            Transform ground = Group("Suelo y manchas"), cover = Group("Hierba y flores"), props = Group("Utileria junto a muros"), marks = Group("Hitos de aldea");
            var centre = new Vector3(-4, 0, 0); Vector3 Spot(float rx, float rz) => centre + new Vector3(Next(-rx, rx), 0, Next(-rz, rz));

            var patchMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); var counts = new int[6];
            for (var i = 0; i < 900 && counts[0] < 110; i++)
            {
                var p = Spot(38, 34); if (Inside(paths, p) || Inside(buildings, p)) continue;
                var node = new GameObject("Mancha"); node.transform.SetParent(ground, false); node.transform.SetPositionAndRotation(p + Vector3.up * (.02f + counts[0] * .0004f), Quaternion.Euler(90, Next(0, 360), 0));
                node.transform.localScale = new Vector3(Next(4, 10), Next(4, 10), 1); node.AddComponent<MeshFilter>().sharedMesh = patchMesh; var renderer = node.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = patches[counts[0] % 7 == 6 ? 2 : counts[0] % 7 % 3 == 0 ? 0 : counts[0] % 7 % 3 == 1 ? 1 : 3]; renderer.shadowCastingMode = ShadowCastingMode.Off; GameObjectUtility.SetStaticEditorFlags(node, StaticEditorFlags.BatchingStatic); counts[0]++;
            }
            for (var i = 0; i < 6000 && counts[1] < 760; i++)
            {
                var p = Spot(36, 32); if (Inside(paths, p) || Inside(solids, p)) continue;
                // La hierba se agrupa: cada punto valido siembra una pequena colonia.
                var colony = random.Next(1, 4);
                for (var c = 0; c < colony; c++) { var q = p + new Vector3(Next(-.5f, .5f), 0, Next(-.5f, .5f)); if (Inside(paths, q)) continue; Place(kit["Tuft" + random.Next(0, 3)], cover, q, Next(0, 360), Next(1.1f, 1.9f), false); counts[1]++; }
                if (random.NextDouble() < .16) { Place(kit["Flower" + random.Next(0, 3)], cover, p + new Vector3(Next(-.6f, .6f), 0, Next(-.6f, .6f)), Next(0, 360), Next(.9f, 1.4f), false); counts[2]++; }
            }
            GameObject Prefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/02_Prefabs/Environment/" + path + ".prefab") ?? throw new InvalidOperationException("P2_FAIL prefab " + path);
            var boulder = Prefab("VillageE07/Vegetation/Boulder_120cm"); var shrub = Prefab("VillageE07/Vegetation/Shrub_90cm"); var fernPrefab = Prefab("Medieval/Vegetation/GroundFern");
            for (var i = 0; i < 900 && counts[3] < 46; i++) { var p = Spot(36, 32); if (Inside(paths, p) || Inside(solids, p)) continue; Place(boulder, cover, p, Next(0, 360), Next(.12f, .3f)); counts[3]++; }
            for (var i = 0; i < 4000 && counts[4] < 60; i++)
            { var p = Spot(38, 34); if (Inside(paths, p) || Inside(solids, p) || Walkable(p, .45f)) continue; Place(random.NextDouble() < .6 ? shrub : fernPrefab, cover, p, Next(0, 360), Next(.8f, 1.3f)); counts[4]++; }

            // Utileria pegada a fachadas, solo donde el NavMesh no permite caminar.
            var wallProps = new[] { "Medieval/Props/Barrel_100cm", "Medieval/Props/Crate_80cm", "VillageE07/Props/SupplySack_75cm", "VillageE07/Props/WickerBasket_60cm", "VillageE07/Props/Woodpile_2m", "VillageE07/Props/Bench_180cm", "VillageE07/Props/ToolRack_140cm", "Medieval/Props/Barrel_100cm" }.Select(Prefab).ToArray();
            var usedProps = new List<Vector3>();
            foreach (var b in buildings)
                for (var side = 0; side < 4; side++)
                {
                    var along = side < 2 ? b.size.x : b.size.z;
                    for (var d = .9f; d < along - .9f; d += Next(1.3f, 2.4f))
                    {
                        if (random.NextDouble() < .45) continue;
                        var p = side == 0 ? new Vector3(b.min.x + d, 0, b.min.z - .3f) : side == 1 ? new Vector3(b.min.x + d, 0, b.max.z + .3f) : side == 2 ? new Vector3(b.min.x - .3f, 0, b.min.z + d) : new Vector3(b.max.x + .3f, 0, b.min.z + d);
                        if (Walkable(p, .04f)) continue;
                        var crowded = false; foreach (var u in usedProps) if ((u - p).sqrMagnitude < 1.1f) { crowded = true; break; } if (crowded) continue; usedProps.Add(p);
                        Place(wallProps[random.Next(wallProps.Length)], props, p, (side < 2 ? 0 : 90) + Next(-12, 12)); counts[5]++;
                    }
                }

            // Hitos: se buscan claros no transitables cerca de la plaza.
            var sites = new List<Vector3>();
            for (var x = -34f; x <= 30; x += 2) for (var z = -30f; z <= 30; z += 2)
            { var p = new Vector3(x, 0, z); if (Walkable(p, 2.4f) || Inside(paths, p)) continue; var blocked = false; foreach (var s in solids) if (s.SqrDistance(p) < 4f) { blocked = true; break; } if (!blocked) sites.Add(p); }
            sites = sites.OrderBy(s => (s - centre).sqrMagnitude).ToList(); var used = new List<Vector3>();
            Vector3? Take(float spacing) { foreach (var s in sites) { if (used.Any(u => (u - s).sqrMagnitude < spacing * spacing)) continue; used.Add(s); return s; } return null; }
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>("Assets/23_Production2/Audio/AudioLibrary.asset"); var placed = new List<string>();
            void Mark(string name, float spacing, Action<Vector3> build) { var site = Take(spacing); if (site.HasValue) { build(site.Value); placed.Add(name + "@" + site.Value.ToString("F0")); } }
            void Glow(GameObject owner, Vector3 offset, float range)
            {
                var node = new GameObject("Luz calida"); node.transform.SetParent(owner.transform, false); node.transform.localPosition = offset; var light = node.AddComponent<Light>();
                light.type = LightType.Point; light.color = new Color(1f, .62f, .28f); light.intensity = 9; light.range = range; light.shadows = LightShadows.None;
                if (library != null) { var emitter = owner.AddComponent<AmbientEmitter>(); emitter.Clip = library.AmbienceFire; emitter.Volume = .55f; emitter.Range = 13; }
            }
            // Hitos cercanos a la plaza: claros de hierba lejos de caminos y objetos. Un NavMeshObstacle con tallado evita atravesarlos sin rehacer el NavMesh.
            var clearings = new List<Vector3>();
            for (var x = -30f; x <= 24; x += 1.5f) for (var z = -20f; z <= 17; z += 1.5f)
            {
                var p = new Vector3(x, 0, z); var d = (p - centre).magnitude; if (d < 9 || d > 24 || !Walkable(p, .2f)) continue; var near = false;
                foreach (var s in solids) if (s.SqrDistance(p) < 12f) { near = true; break; } if (!near) foreach (var s in paths) if (s.SqrDistance(p) < 16f) { near = true; break; }
                if (!near) clearings.Add(p);
            }
            clearings = clearings.OrderBy(s => (s - centre).sqrMagnitude).ToList();
            void Near(string name, float spacing, Vector3 footprint, Action<Vector3> build)
            {
                foreach (var s in clearings)
                {
                    if (OverlapsConstruction(s, footprint) || used.Any(u => (u - s).sqrMagnitude < spacing * spacing)) continue; used.Add(s); build(s); placed.Add(name + "@" + s.ToString("F0"));
                    var blocker = new GameObject(name + " · paso bloqueado"); blocker.transform.SetParent(marks, false); blocker.transform.position = s + Vector3.up * footprint.y * .5f;
                    var obstacle = blocker.AddComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Box; obstacle.size = footprint; obstacle.carving = true; obstacle.carveOnlyStationary = true; return;
                }
            }
            Near("Fogata", 10, new Vector3(3.2f, 1, 3.4f), s => { var fire = Place(kit["Campfire"], marks, s, Next(0, 360)); Glow(fire, new Vector3(0, .6f, 0), 7); });
            Near("Fragua", 10, new Vector3(3.6f, 2, 2.6f), s => { var forge = Place(kit["Forge"], marks, s, 135); Glow(forge, new Vector3(0, 1.1f, .3f), 6); });
            Near("Heno", 10, new Vector3(4.2f, 1.5f, 2.2f), s => { for (var i = 0; i < 5; i++) Place(kit["Hay"], marks, s + new Vector3((i % 3) * 1.2f - 1.2f, i > 2 ? .72f : 0, i > 2 ? .2f : (i % 2) * .1f), Next(-8, 8)); });
            Near("Torre", 12, new Vector3(3.2f, 4, 3.2f), s => Place(kit["Tower"], marks, s, 45));
            Near("Muro", 9, new Vector3(8.6f, 1, .9f), s => { for (var k = -1; k <= 1; k++) Place(kit["Wall"], marks, s + new Vector3(k * 2.85f, 0, 0), Next(-3, 3)); });
            Mark("Fogata lejana", 9, s => { var fire = Place(kit["Campfire"], marks, s, Next(0, 360)); fire.GetComponents<MonoBehaviour>(); Glow(fire, new Vector3(0, .6f, 0), 7); });
            Mark("Fragua", 9, s => { var forge = Place(kit["Forge"], marks, s, Next(0, 360)); Glow(forge, new Vector3(0, 1.1f, .3f), 6); Place(Prefab("Medieval/Props/Barrel_100cm"), marks, s + new Vector3(1.6f, 0, -.8f), 0); });
            Mark("Torre", 14, s => Place(kit["Tower"], marks, s, 45));
            Mark("Heno", 8, s => { for (var i = 0; i < 5; i++) Place(kit["Hay"], marks, s + new Vector3((i % 3) * 1.2f - 1.2f, i > 2 ? .72f : 0, i > 2 ? .2f : (i % 2) * .1f), Next(-8, 8)); Place(Prefab("VillageE07/Props/Handcart_240cm"), marks, s + new Vector3(2.6f, 0, .8f), Next(20, 60)); });
            for (var i = 0; i < 4; i++) Mark("Estandarte", 11, s => Place(kit["Banner"], marks, s, Next(0, 360)));
            for (var i = 0; i < 5; i++) Mark("Muro", 7, s => { var yaw = Next(0, 180); for (var k = -1; k <= 1; k++) Place(kit["Wall"], marks, s + Quaternion.Euler(0, yaw, 0) * new Vector3(k * 2.85f, 0, 0), yaw + Next(-3, 3)); });
            for (var i = 0; i < 3; i++) Mark("Heno suelto", 7, s => { Place(kit["Hay"], marks, s, Next(0, 180)); Place(kit["Hay"], marks, s + new Vector3(1.3f, 0, .3f), Next(0, 180)); });

            Atmosphere(rootNode.transform);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(rootNode.scene);
            Debug.Log("P2_FLAT " + string.Join(", ", flat.OrderByDescending(f => f.Value).Take(14).Select(f => f.Key + "=" + f.Value.ToString("F0"))) + " clearings=" + clearings.Count);
            Debug.Log("P2_VILLAGE grounds=" + grounds + " patches=" + counts[0] + " tufts=" + counts[1] + " flowers=" + counts[2] + " stones=" + counts[3] + " shrubs=" + counts[4] + " wallProps=" + counts[5] + " buildings=" + buildings.Count + " sites=" + sites.Count + " marks=" + string.Join(" ", placed));
            var triangles = 0L; foreach (var filter in rootNode.GetComponentsInChildren<MeshFilter>()) if (filter.sharedMesh != null) triangles += filter.sharedMesh.triangles.Length / 3;
            Debug.Log("P2_VILLAGE_COST renderers=" + rootNode.GetComponentsInChildren<Renderer>().Length + " triangles=" + triangles + " lights=" + rootNode.GetComponentsInChildren<Light>().Count(l => l.enabled) + " colliders=" + rootNode.GetComponentsInChildren<Collider>().Count(c => c.enabled));
        }

        // Luz de tarde mas legible: exposicion y calidez moderadas, sin bloom agresivo.
        private static void Atmosphere(Transform parent)
        {
            var path = Library + "/P2_Atmosfera.asset"; var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, path);
                var grade = profile.Add<ColorAdjustments>(true); grade.postExposure.Override(.42f); grade.contrast.Override(9); grade.saturation.Override(7); grade.colorFilter.Override(new Color(1f, .975f, .93f));
                var balance = profile.Add<WhiteBalance>(true); balance.temperature.Override(7);
                var bloom = profile.Add<Bloom>(true); bloom.threshold.Override(1.05f); bloom.intensity.Override(.22f); bloom.scatter.Override(.6f);
                var vignette = profile.Add<Vignette>(true); vignette.intensity.Override(.17f); vignette.smoothness.Override(.45f);
                foreach (var component in profile.components) AssetDatabase.AddObjectToAsset(component, profile);
                EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
            }
            var node = new GameObject("P2 atmosfera de aldea"); node.transform.SetParent(parent, false); var volume = node.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 40; volume.sharedProfile = profile;
            RenderSettings.ambientEquatorColor = new Color(.47f, .47f, .44f); RenderSettings.ambientSkyColor = new Color(.52f, .58f, .68f); RenderSettings.fogColor = new Color(.42f, .45f, .42f); RenderSettings.fogDensity = .0028f;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) if (light.type == LightType.Directional) { light.shadowStrength = .8f; light.color = new Color(1f, .91f, .76f); }
        }

        // Construction accepts centres within 16 m with a 1.55 m half footprint.
        private static bool OverlapsConstruction(Vector3 point, Vector3 size)
            => Mathf.Abs(point.x) - size.x * .5f <= 17.55f && Mathf.Abs(point.z) - size.z * .5f <= 17.55f;

        public static bool RefineCampfireClearing()
        {
            var village = GameObject.Find(RootName);
            if (village == null) throw new InvalidOperationException("P2_FAIL missing authored village");
            var blocker = village.GetComponentsInChildren<NavMeshObstacle>(true).Single(o => o.name.StartsWith("Fogata", StringComparison.Ordinal));
            if (!blocker.enabled)
            {
                var remaining = village.GetComponentsInChildren<AmbientEmitter>().Single(e => e.name.StartsWith("P2_Fogata", StringComparison.Ordinal));
                return AlignCampfire(remaining.transform);
            }
            var origin = blocker.transform.position;
            if (!OverlapsConstruction(origin, blocker.size)) throw new InvalidOperationException("P2_FAIL campfire layout changed; preserve authored positions");
            var fires = village.GetComponentsInChildren<AmbientEmitter>().Where(e => e.name.StartsWith("P2_Fogata", StringComparison.Ordinal)).ToArray();
            var conflict = fires.Single(e => Vector2.Distance(new Vector2(e.transform.position.x, e.transform.position.z), new Vector2(origin.x, origin.z)) < .15f);
            var retained = fires.Single(e => e != conflict);
            var soil = AssetDatabase.LoadAssetAtPath<Material>(Library + "/Materials/P2_Mancha_Tierra.mat");
            var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var light = retained.GetComponentInChildren<Light>();
            if (soil == null || quad == null || light == null) throw new InvalidOperationException("P2_FAIL missing existing campfire resources");

            // Keep the conflicting instance recoverable; the existing second fire already occupies a non-walkable site.
            Undo.RecordObjects(new Object[] { conflict.gameObject, blocker, light }, "Refine Production2 campfire");
            conflict.gameObject.SetActive(false);
            blocker.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(conflict.gameObject);
            light.intensity = 5f; light.range = 5.5f;
            var patch = new GameObject("Suelo de la fogata");
            Undo.RegisterCreatedObjectUndo(patch, "Dress Production2 campfire");
            patch.transform.SetParent(retained.transform, true);
            patch.transform.SetPositionAndRotation(retained.transform.position + Vector3.up * .032f, Quaternion.Euler(90, 0, 15));
            patch.transform.localScale = new Vector3(4.8f, 4.5f, 1);
            patch.AddComponent<MeshFilter>().sharedMesh = quad;
            var renderer = patch.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = soil; renderer.shadowCastingMode = ShadowCastingMode.Off;
            Debug.Log("P2_CAMPFIRE cleared construction at " + origin.ToString("F2") +
                "; refined existing fire at " + retained.transform.position.ToString("F2"));
            AlignCampfire(retained.transform);
            return true;
        }

        private static bool AlignCampfire(Transform fire)
        {
            var position = fire.position;
            var ray = new Ray(position + Vector3.up * 20, Vector3.down);
            var height = float.NegativeInfinity;
            var normal = Vector3.up;
            foreach (var filter in Object.FindObjectsByType<MeshFilter>())
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || !renderer.enabled || filter.sharedMesh == null ||
                    renderer.bounds.size.x < 8 || renderer.bounds.size.z < 8) continue;
                var b = renderer.bounds;
                if (position.x < b.min.x || position.x > b.max.x || position.z < b.min.z || position.z > b.max.z) continue;
                if (!renderer.sharedMaterials.Any(m => m != null &&
                    (m.name.Contains("Grass") || m.name.Contains("Ground") || m.name.Contains("Forest") || m.name.Contains("Pradera")))) continue;
                var probe = new GameObject("Temporary terrain surface probe") { hideFlags = HideFlags.HideAndDontSave };
                try
                {
                    probe.transform.SetParent(filter.transform, false);
                    var collider = probe.AddComponent<MeshCollider>(); collider.sharedMesh = filter.sharedMesh;
                    Physics.SyncTransforms();
                    if (collider.Raycast(ray, out var hit, 40) && hit.normal.y > .8f && hit.point.y > height)
                    { height = hit.point.y; normal = hit.normal; }
                }
                finally { Object.DestroyImmediate(probe); }
            }
            if (float.IsNegativeInfinity(height)) throw new InvalidOperationException("P2_FAIL no rendered ground beneath retained fire");
            var ground = new Vector3(position.x, height + .018f, position.z);
            if (Vector3.Distance(ground, position) < .008f && Vector3.Angle(fire.up, normal) < .2f) return false;
            Undo.RecordObject(fire, "Align campfire with rendered terrain");
            fire.SetPositionAndRotation(ground, Quaternion.FromToRotation(fire.up, normal) * fire.rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fire);
            Debug.Log("P2_CAMPFIRE grounded " + position.ToString("F2") + " -> " + ground.ToString("F2") + " slope=" + Vector3.Angle(normal, Vector3.up).ToString("F1"));
            return true;
        }

        public static void Redress() { var existing = GameObject.Find(RootName); if (existing != null) Object.DestroyImmediate(existing); Dress(); }
    }
}
