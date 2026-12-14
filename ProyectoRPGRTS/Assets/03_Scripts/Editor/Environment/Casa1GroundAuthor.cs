using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace Aethernia.Editor.Environment
{
    internal static class Casa1GroundAuthor
    {
        internal const string Name = "A01 · Jardín y sendero";
        private const string Folder = Casa1Author.Folder + "/Ground";
        private const float Surface = .061f;
        private static readonly Vector2[] Path = { new(0,-2.25f), new(.15f,-2.85f), new(1.10f,-3.16f), new(2.35f,-3.18f), new(3.65f,-3.09f), new(5.8f,-3f) };

        internal static void Place(Transform cottage)
        {
            var root = new GameObject(Name).transform;
            root.SetParent(cottage, false);
            PlaceSoil(root);
            var details = new GameObject("Hierba, cantos y juntas").transform;
            details.SetParent(root, false);
            var meshPath = Folder + "/A01_SteppingStonesAndUndergrowth.asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(meshPath) != null)
                throw new InvalidOperationException("Ya existe la malla del jardín. Recupera el respaldo antes de rehacerla.");
            var mesh = new FrontierArtMesh();
            AddStones(mesh);
            AddPlants(mesh);
            mesh.Save(details, "A01 · Piedra y sotobosque", meshPath);
        }

        private static void PlaceSoil(Transform parent)
        {
            var ground = new GameObject("Tierra y hierba mezcladas").transform;
            ground.SetParent(parent, false);
            var materialPath = Folder + "/A01_Ground.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                var albedo = Map("Ground_Base.png", false);
                var normal = Map("Ground_Normal.png", true);
                material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "A01 · Tierra y hierba" };
                material.SetTexture("_BaseMap", albedo);
                material.SetTexture("_BumpMap", normal);
                material.EnableKeyword("_NORMALMAP");
                material.SetFloat("_Smoothness", .09f);
                material.SetFloat("_AlphaClip", 1);
                material.SetFloat("_Cutoff", .5f);
                material.EnableKeyword("_ALPHATEST_ON");
                material.SetOverrideTag("RenderType", "TransparentCutout");
                material.renderQueue = (int)RenderQueue.AlphaTest;
                AssetDatabase.CreateAsset(material, materialPath);
            }
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(SoilPath);
            if (mesh == null)
            {
                mesh = BuildSoilMesh();
                AssetDatabase.CreateAsset(mesh, SoilPath);
            }
            ground.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = ground.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }

        private const string SoilPath = Folder + "/A01_Soil.asset";

        internal static void RefreshSoilSurface()
        {
            var current = AssetDatabase.LoadAssetAtPath<Mesh>(SoilPath);
            if (current == null) throw new InvalidOperationException("Falta la superficie del jardín A01.");
            var corrected = BuildSoilMesh();
            EditorUtility.CopySerialized(corrected, current);
            UnityEngine.Object.DestroyImmediate(corrected);
            EditorUtility.SetDirty(current);
        }

        private static Mesh BuildSoilMesh()
        {
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            const int divisions = 16;
            for (var row = 0; row <= divisions; row++)
            for (var column = 0; column <= divisions; column++)
            {
                var u = (float)column / divisions;
                var v = (float)row / divisions;
                var x = Mathf.Lerp(-5.4f, 6.6f, u);
                var z = Mathf.Lerp(-5.8f, 5.2f, v);
                var stoneBase = Mathf.Max(Mathf.Abs(x) - 2.45f, Mathf.Abs(z) - 2.55f);
                var edge = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.10f, .45f, stoneBase));
                var y = Mathf.Lerp(.028f, Surface, edge) + .013f * (Mathf.PerlinNoise(x * .51f + 5, z * .47f + 6) - .5f);
                points.Add(new Vector3(x, y, z));
                uv.Add(new Vector2(u, v));
                if (column == divisions || row == divisions) continue;
                var i = row * (divisions + 1) + column;
                var j = i + divisions + 1;
                triangles.AddRange(new[] { i, j, j + 1, i, j + 1, i + 1 });
            }
            var mesh = new Mesh { name = "A01 · Superficie del jardín" };
            mesh.SetVertices(points);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            return mesh;
        }

        private static Texture2D Map(string name, bool normal)
        {
            var path = Folder + "/" + name;
            if (AssetImporter.GetAtPath(path) is not TextureImporter map)
                throw new InvalidOperationException("Falta el mapa local de suelo: " + path);
            map.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            map.sRGBTexture = !normal;
            map.alphaIsTransparency = !normal;
            map.mipMapsPreserveCoverage = !normal;
            map.alphaTestReferenceValue = .5f;
            map.wrapMode = TextureWrapMode.Clamp;
            map.anisoLevel = 4;
            map.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void AddStones(FrontierArtMesh mesh)
        {
            var grey = VillageE07Materials.Load("GreyStone");
            var warm = VillageE07Materials.Load("WarmStone");
            var random = new Random(197);
            for (var i = 0; i < 28; i++)
            {
                var x = .75f + (i / 2) * .34f;
                var z = -3.16f + (i % 2 == 0 ? -.18f : .16f) + Range(random, -.11f, .11f);
                var width = Range(random, .17f, .37f);
                var depth = Range(random, .14f, .31f);
                mesh.Block(i % 3 == 0 ? warm : grey, new Vector3(x, Surface, z),
                    new Vector3(width, Range(random, .041f, .078f), depth), Range(random, .03f, .075f), Quaternion.Euler(0, Range(random, -30, 30), 0));
            }
            for (var i = 0; i < 35; i++)
            {
                var x = Range(random, .5f, 4.9f);
                var z = -3.17f + Range(random, -.72f, .55f);
                var radius = Range(random, .034f, .075f);
                mesh.Block(i % 4 == 0 ? warm : grey, new Vector3(x, Surface, z), new Vector3(radius * 2, .023f, radius * 1.4f), radius * .5f, Quaternion.Euler(0, Range(random, 0, 360), 0));
            }
        }

        private static void AddPlants(FrontierArtMesh mesh)
        {
            var moss = VillageE07Materials.Load("LeafDark");
            var grass = VillageE07Materials.Load("LeafLight");
            var flowers = VillageE07Materials.Load("WarmStone");
            var random = new Random(119);
            for (var group = 0; group < 72; group++)
            {
                var x = Range(random, -4.6f, 4.85f);
                var z = Range(random, -4.65f, 4.15f);
                var point = new Vector2(x, z);
                if (Mathf.Abs(x) < 2.53f && Mathf.Abs(z) < 2.62f || PathDistance(point) < .68f ||
                    new Vector2(x / 5.45f, z / 4.9f).sqrMagnitude > .88f) continue;
                var origin = new Vector3(x, Surface, z);
                var clump = Range(random, .75f, 1.5f);
                var count = random.Next(4, 10);
                for (var j = 0; j < count; j++)
                {
                    var yaw = j * Mathf.PI * 2 / count + Range(random, -.22f, .22f);
                    var direction = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw));
                    var tip = origin + (direction * Range(random, .03f, .19f) + Vector3.up * Range(random, .055f, .20f)) * clump;
                    mesh.Leaf(j % 3 == 0 ? moss : grass, origin + direction * .027f, tip, Range(random, .010f, .028f), .015f);
                }
                if (group % 6 != 0) continue;
                var high = origin + Vector3.up * (.19f * clump);
                mesh.Beam(moss, origin, high, .015f, .015f);
                for (var j = 0; j < 4; j++)
                {
                    var petal = Quaternion.Euler(0, j * 90, 0) * Vector3.forward;
                    mesh.Leaf(flowers, high, high + petal * .055f + Vector3.up * .01f, .021f, .012f);
                }
            }
            foreach (var at in new[] { new Vector3(-2.92f, Surface, -1.25f), new Vector3(2.9f, Surface, 1.85f), new Vector3(-2.95f, Surface, 2.62f) })
                for (var i = 0; i < 11; i++)
                {
                    var yaw = i * 2.39996f;
                    var direction = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw));
                    var tip = at + direction * Range(random, .17f, .45f) + Vector3.up * Range(random, .18f, .45f);
                    mesh.Leaf(i % 3 == 0 ? grass : moss, at + Vector3.up * .025f, tip, .064f, .065f);
                }
        }

        private static float PathDistance(Vector2 point)
        {
            var distance = float.PositiveInfinity;
            for (var i = 1; i < Path.Length; i++)
            {
                var a = Path[i - 1];
                var step = Path[i] - a;
                var progress = Mathf.Clamp01(Vector2.Dot(point - a, step) / step.sqrMagnitude);
                distance = Mathf.Min(distance, Vector2.Distance(point, a + progress * step));
            }
            return distance;
        }

        private static float Range(Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
