using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class TripoIntegration03
    {
        public const string Folder = TripoEnvironmentPipeline.Root + "/Integration03";
        public const string Evidence = "Logs/TripoIntegration03";
        public const string FullReference = Folder + "/Reference4K/Aldea 4K.prefab";
        public const string SegmentedReference = Folder + "/Segmented/Aldea segmentada.prefab";
        private static readonly Regex PartName = new(@"^tripo_part_(\d+)$", RegexOptions.CultureInvariant);

        public static void ImportAndInspect()
        {
            var stage = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!(GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset))
                throw new InvalidOperationException("El proyecto debe renderizar en URP.");
            var full = ImportModel("Reference4K", "Aethernia4k".ToLowerInvariant(), FullReference);
            var segmented = ImportModel("Segmented", "aetherni_tripo_part_", SegmentedReference);
            var fullView = (GameObject)PrefabUtility.InstantiatePrefab(full, stage);
            var segmentedView = (GameObject)PrefabUtility.InstantiatePrefab(segmented, stage);
            fullView.SetActive(false);
            segmentedView.SetActive(false);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.76f, .76f, .76f);
            var sun = new GameObject("Luz de inspección").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.35f;
            sun.transform.rotation = Quaternion.Euler(49, -42, 0);
            var camera = new GameObject("Cámara de inspección").AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.095f, .104f, .102f);

            var wholeBounds = BoundsOf(fullView);
            var parts = segmentedView.GetComponentsInChildren<MeshRenderer>(true).OrderBy(r => Id(r.name)).ToArray();
            var segmentedBounds = BoundsOf(segmentedView);
            var scale = 60f / Mathf.Max(wholeBounds.size.x, wholeBounds.size.z);
            var segmentedScale = 60f / Mathf.Max(segmentedBounds.size.x, segmentedBounds.size.z);
            File.WriteAllLines(Evidence + "/import.tsv", new[] {
                "Versión\tID\tMalla\tTriángulos\tVértices\tDimensiones a escala (m)\tCentro relativo (m)\tAlbedo\tNormal\tMáscara URP\tUV0\tNormales",
                Describe("4K", -1, fullView.GetComponentInChildren<MeshRenderer>(true), wholeBounds.center, scale)
            }.Concat(parts.Select(r => Describe("Partes", Id(r.name), r, segmentedBounds.center, segmentedScale))));
            Debug.Log($"TRIPO03: {parts.Length} partes, escala relativa 4K {scale:F4}, partes {segmentedScale:F4}; ancho/fondo 4K {wholeBounds.size.x * scale:F2}/{wholeBounds.size.z * scale:F2} m.");

            fullView.SetActive(true);
            SaveView(camera, wholeBounds, Quaternion.Euler(48, 37, 0), "Aldea4K-ISO", 1440, 1000);
            SaveView(camera, wholeBounds, Quaternion.Euler(90, 0, 0), "Aldea4K-Planta", 1200, 1000);
            fullView.SetActive(false);
            segmentedView.SetActive(true);
            SaveView(camera, segmentedBounds, Quaternion.Euler(90, 0, 0), "Segmentada-Planta", 1200, 1000);
            foreach (var r in parts) r.enabled = false;
            foreach (var r in parts)
            {
                r.enabled = true;
                SaveView(camera, r.bounds, Quaternion.Euler(34, 37, 0), $"Parte-{Id(r.name):00}", 240, 166);
                r.enabled = false;
            }
        }

        private static GameObject ImportModel(string version, string prefix, string prefab)
        {
            var basePath = Folder + "/" + version;
            var source = basePath + "/Source";
            var modelPath = source + "/" + version + ".fbx";
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importAnimation = importer.importCameras = importer.importLights = importer.addCollider = false;
            importer.isReadable = false;
            importer.SaveAndReimport();
            EnvironmentMaterials.Folder(basePath + "/Materials");
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var path in Directory.EnumerateFiles(source))
                {
                    var file = Path.GetFileNameWithoutExtension(path);
                    if (!(AssetImporter.GetAtPath(path.Replace('\\','/')) is TextureImporter tex)) continue;
                    var normal = file.EndsWith("_normal", StringComparison.Ordinal);
                    var mask = file.EndsWith("_urp", StringComparison.Ordinal);
                    tex.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                    tex.sRGBTexture = !normal && !mask;
                    tex.alphaSource = mask ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
                    tex.alphaIsTransparency = false;
                    tex.mipmapEnabled = true;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.anisoLevel = 4;
                    tex.maxTextureSize = version == "Reference4K" ? 4096 : 2048;
                    tex.textureCompression = TextureImporterCompression.CompressedHQ;
                    tex.SaveAndReimport();
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath));
            var shell = new GameObject(Path.GetFileNameWithoutExtension(prefab));
            instance.transform.SetParent(shell.transform, false);
            try
            {
                foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>())
                {
                    var id = version == "Reference4K" ? -1 : Id(renderer.name);
                    var stem = id == -1 ? prefix : prefix + id;
                    var color = ReadTexture(source, stem + "_basecolor");
                    var normal = ReadTexture(source, stem + "_normal");
                    var mask = ReadTexture(source, stem + "_urp");
                    var matPath = basePath + "/Materials/" + stem + ".mat";
                    var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = stem, enableInstancing = true };
                    material.SetTexture("_BaseMap", color);
                    material.SetTexture("_BumpMap", normal);
                    material.SetTexture("_MetallicGlossMap", mask);
                    material.SetFloat("_Metallic", 1);
                    material.SetFloat("_Smoothness", .82f);
                    material.EnableKeyword("_NORMALMAP");
                    material.EnableKeyword("_METALLICSPECGLOSSMAP");
                    AssetDatabase.CreateAsset(material, matPath);
                    renderer.sharedMaterial = material;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
                return PrefabUtility.SaveAsPrefabAsset(shell, prefab);
            }
            finally
            {
                Object.DestroyImmediate(shell);
                AssetDatabase.SaveAssets();
            }
        }

        private static Texture2D ReadTexture(string folder, string name) =>
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{name}.jpg") ??
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{name}.png") ??
            throw new InvalidOperationException($"Falta el mapa {folder}/{name}.");

        private static int Id(string name)
        {
            var match = PartName.Match(name);
            if (!match.Success) throw new InvalidOperationException("No se pudo identificar " + name);
            return int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static Bounds BoundsOf(GameObject model)
        {
            var renderers = model.GetComponentsInChildren<MeshRenderer>(true);
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        private static long Triangles(Mesh mesh) =>
            Enumerable.Range(0, mesh.subMeshCount).Sum(i => (long)mesh.GetIndexCount(i) / 3);

        private static string Describe(string version, int id, MeshRenderer r, Vector3 origin, float scale)
        {
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            var mat = r.sharedMaterial;
            string Map(string property)
            {
                var tex = mat.GetTexture(property);
                return tex == null ? "-" : $"{tex.width}x{tex.height}";
            }
            return $"{version}\t{id}\t{mesh.name}\t{Triangles(mesh)}\t{mesh.vertexCount}\t{r.bounds.size * scale:F3}\t{(r.bounds.center - origin) * scale:F3}\t{Map("_BaseMap")}\t{Map("_BumpMap")}\t{Map("_MetallicGlossMap")}\t{mesh.HasVertexAttribute(VertexAttribute.TexCoord0)}\t{mesh.HasVertexAttribute(VertexAttribute.Normal)}";
        }

        private static void SaveView(Camera camera, Bounds bounds, Quaternion angle, string file, int width, int height)
        {
            var extent = bounds.extents;
            var right = Quaternion.Inverse(angle) * Vector3.right * extent.x;
            var up = Quaternion.Inverse(angle) * Vector3.up * extent.y;
            var depth = Quaternion.Inverse(angle) * Vector3.forward * extent.z;
            var halfWidth = Mathf.Abs(right.x) + Mathf.Abs(up.x) + Mathf.Abs(depth.x);
            var halfHeight = Mathf.Abs(right.y) + Mathf.Abs(up.y) + Mathf.Abs(depth.y);
            camera.aspect = (float)width / height;
            camera.orthographicSize = Mathf.Max(halfHeight, halfWidth / camera.aspect, .001f) * 1.07f;
            camera.nearClipPlane = .001f;
            camera.farClipPlane = bounds.size.magnitude * 6f + 2;
            camera.transform.SetPositionAndRotation(bounds.center - angle * Vector3.forward * (bounds.size.magnitude * 2f + .1f), angle);
            var rt = RenderTexture.GetTemporary(width, height, 24);
            var previous = RenderTexture.active;
            var png = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = rt;
                camera.Render();
                RenderTexture.active = rt;
                png.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                png.Apply();
                File.WriteAllBytes(Evidence + "/" + file + ".png", png.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(png);
            }
        }
    }
}