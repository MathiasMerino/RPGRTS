using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class VillaTripoAuthor
    {
        public const string Root = "Assets/Art/Environments/Aethernia/VillaTripo";
        public const string Fbx = Root + "/Source/villa_escena.fbx";
        public const string Main = "Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity";
        public const string Scene = "Assets/01_Scenes/01_GAMEPLAY/Aethernia_World_Test_01.unity";
        private const string Evidence = "Logs/VillaTripo";

        public static void Inspect()
        {
            var importer = AssetImporter.GetAtPath(Fbx) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("Villa: falta el FBX importado.");
            importer.importAnimation = importer.importCameras = importer.importLights = importer.addCollider = false;
            importer.isReadable = false;
            importer.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);
            var instance = Object.Instantiate(model);
            try
            {
                var rows = new List<string>();
                long vertices = 0, triangles = 0;
                var meshCount = 0;
                var slots = 0;
                var bounds = new Bounds();
                foreach (var filter in instance.GetComponentsInChildren<MeshFilter>())
                {
                    var mesh = filter.sharedMesh;
                    var count = Enumerable.Range(0, mesh.subMeshCount).Sum(i => (long)mesh.GetIndexCount(i) / 3);
                    var renderer = filter.GetComponent<MeshRenderer>();
                    if (meshCount++ == 0) bounds = renderer.bounds; else bounds.Encapsulate(renderer.bounds);
                    vertices += mesh.vertexCount;
                    triangles += count;
                    slots += mesh.subMeshCount;
                    var names = string.Join(";", renderer.sharedMaterials.Select(m => m == null ? "null" : m.name));
                    rows.Add($"{filter.name}\t{mesh.name}\t{mesh.vertexCount}\t{count}\t{renderer.bounds.center:F5}\t{renderer.bounds.size:F5}\t{names}\tUV={mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)} N={mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Normal)}");
                }
                var summary = $"VILLA_IMPORT: meshes={meshCount} slots={slots} vertices={vertices} triangles={triangles} bounds={bounds} scale={importer.globalScale} fileScale={importer.fileScale} rootRotation={instance.transform.rotation.eulerAngles:F3}";
                Directory.CreateDirectory(Evidence);
                File.WriteAllLines(Evidence + "/import.tsv", new[] { summary }.Concat(rows));
                Debug.Log(summary);
            }
            finally { Object.DestroyImmediate(instance); }
        }
    }
}
