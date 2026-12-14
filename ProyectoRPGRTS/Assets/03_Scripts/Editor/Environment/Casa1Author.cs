using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class Casa1Author
    {
        public const string Name = "A01_House_Human_Tripo";
        public const string Folder = TripoEnvironmentPipeline.Root + "/A01";
        public const string SourcePath = Folder + "/Source/Casa1.fbx";
        public const string MaterialPath = Folder + "/A01_URP.mat";
        public const string PrefabPath = Folder + "/" + Name + ".prefab";
        public const string ScenePath = "Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity";
        public const string CottageName = "StoneCottage_45x45m";

        public static void Prepare()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            if (AssetImporter.GetAtPath(SourcePath) is not ModelImporter model)
                throw new InvalidOperationException("Casa 1: falta la copia de trabajo del FBX.");
            model.importAnimation = model.importLights = model.importCameras = model.addCollider = false;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            model.importNormals = ModelImporterNormals.Import;
            model.importTangents = ModelImporterTangents.CalculateMikk;
            model.SaveAndReimport();
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePath);
            var maps = new[] {
                ConfigureMap("BaseColor.jpg", TextureImporterType.Default, true, 4096, false),
                ConfigureMap("Normal.jpg", TextureImporterType.NormalMap, false, 2048, false),
                ConfigureMap("MetallicSmoothness.png", TextureImporterType.Default, false, 2048, true)
            };
            if (AssetDatabase.LoadAssetAtPath<Material>(MaterialPath) == null)
                TripoEnvironmentPipeline.CreateMaterial("A01", maps[0], maps[1], maps[2], 1);
            var meshes = asset.GetComponentsInChildren<MeshFilter>();
            var rendererCount = asset.GetComponentsInChildren<MeshRenderer>().Length;
            foreach (var filter in meshes)
            {
                var mesh = filter.sharedMesh;
                var triangles = Enumerable.Range(0, mesh.subMeshCount).Sum(i => (long)mesh.GetIndexCount(i) / 3);
                Debug.Log($"CASA1 mesh {mesh.name}: vertices={mesh.vertexCount} triangles={triangles} submeshes={mesh.subMeshCount} bounds={mesh.bounds} " +
                    $"uv={mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)} normals={mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Normal)} tangents={mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Tangent)}");
            }
            Debug.Log($"CASA1 prepared {rendererCount} renderer(s); {string.Join(", ", maps.Select(m => $"{m.name} {m.width}x{m.height}"))}");
            AssetDatabase.SaveAssets();
        }

        private static Texture2D ConfigureMap(string file, TextureImporterType type, bool srgb, int size, bool alpha)
        {
            var path = Folder + "/Textures/" + file;
            if (AssetImporter.GetAtPath(path) is not TextureImporter map)
                throw new InvalidOperationException($"Casa 1: falta el mapa {file}.");
            map.textureType = type;
            map.sRGBTexture = srgb;
            map.mipmapEnabled = true;
            map.maxTextureSize = size;
            map.alphaSource = alpha ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            map.wrapMode = TextureWrapMode.Clamp;
            map.anisoLevel = 4;
            map.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
