using System;
using System.Globalization;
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
    public static partial class VillaTripoAuthor
    {
        public const string Reference = Root + "/villa_escena_URP.prefab";
        internal const float Metres = 65f;
        private static readonly Regex PartPattern = new(@"^tripo_part_(\d+)$", RegexOptions.CultureInvariant);

        internal static int Part(MeshFilter filter)
        {
            var match = PartPattern.Match(filter.sharedMesh.name);
            if (!match.Success) throw new InvalidOperationException("Malla Tripo no identificada: " + filter.sharedMesh.name);
            return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        public static void PrepareReference()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);
            if (model == null || AssetDatabase.LoadAssetAtPath<GameObject>(Reference) != null)
                throw new InvalidOperationException("Se requiere un FBX importado y una ruta de prefab libre.");
            EnvironmentMaterials.Folder(Root + "/Materials");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            var shell = new GameObject("Villa Tripo · referencia completa");
            instance.transform.SetParent(shell.transform, false);
            var filters = instance.GetComponentsInChildren<MeshFilter>();
            if (filters.Select(Part).Distinct().Count() != filters.Length) throw new InvalidOperationException("Las mallas no tienen identificadores únicos.");
            var maps = Root + "/Source/villa_escena.fbm";
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            try
            {
                foreach (var filter in filters)
                {
                    var id = Part(filter);
                    var stem = $"{maps}/villa_escena_tripo_part_{id}";
                    var baseColor = ConfigureTexture(stem + "_basecolor.jpg", false);
                    var normal = ConfigureTexture(stem + "_normal.jpg", true);
                    var path = $"{Root}/Materials/Tripo_{id:000}.mat";
                    var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (material == null)
                    {
                        material = new Material(shader) { name = $"Tripo {id:000}", enableInstancing = true };
                        AssetDatabase.CreateAsset(material, path);
                    }
                    material.SetTexture("_BaseMap", baseColor);
                    material.SetTexture("_BumpMap", normal);
                    material.SetFloat("_Metallic", 0);
                    material.SetFloat("_Smoothness", .21f);
                    material.EnableKeyword("_NORMALMAP");
                    EditorUtility.SetDirty(material);
                    var renderer = filter.GetComponent<MeshRenderer>();
                    if (filter.sharedMesh.subMeshCount != 1 || renderer == null)
                        throw new InvalidOperationException($"Parte {id} no tiene la ranura prevista.");
                    renderer.sharedMaterial = material;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
                PrefabUtility.SaveAsPrefabAsset(shell, Reference);
                AssetDatabase.SaveAssets();
                Debug.Log($"VILLA_MATERIALS: {filters.Length} mallas con color y normal originales.");
            }
            finally { Object.DestroyImmediate(shell); }
        }

        private static Texture2D ConfigureTexture(string path, bool normal)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Mapa ausente: " + path);
            if (importer.sRGBTexture == normal || importer.textureType != (normal ? TextureImporterType.NormalMap : TextureImporterType.Default))
            {
                importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.sRGBTexture = !normal;
                importer.mipmapEnabled = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.anisoLevel = 4;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static void CaptureReference()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Reference);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            model.transform.localScale = Vector3.one * Metres;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.67f, .67f, .67f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.2f; sun.transform.rotation = Quaternion.Euler(49, -35, 0);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 38; camera.farClipPlane = 200;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.055f,.058f,.056f);
            camera.transform.SetPositionAndRotation(new Vector3(0, 90, 0), Quaternion.Euler(90,0,0));
            Draw("Reference-Top");
            var turn = Quaternion.Euler(43, 40, 0);
            camera.transform.SetPositionAndRotation(Vector3.up * 2 - turn * Vector3.forward * 90, turn);
            camera.orthographicSize = 33;
            Draw("Reference-ISO");
            void Draw(string name)
            {
                var rt = RenderTexture.GetTemporary(1500, 1050, 24);
                var previous = RenderTexture.active;
                var output = new Texture2D(1500,1050,TextureFormat.RGB24,false);
                try
                {
                    camera.targetTexture = rt;
                    camera.Render();
                    RenderTexture.active = rt;
                    output.ReadPixels(new Rect(0,0,1500,1050),0,0);
                    output.Apply();
                    Directory.CreateDirectory(Evidence);
                    File.WriteAllBytes(Evidence+"/"+name+".png", output.EncodeToPNG());
                }
                finally { camera.targetTexture = null; RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(output); }
            }
        }
    }
}
