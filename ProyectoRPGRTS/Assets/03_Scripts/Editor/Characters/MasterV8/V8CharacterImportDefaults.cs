using System;
using UnityEditor;
namespace Aethernia.Editor.Characters
{
    // Scoped first-import defaults. Original sources stay outside Assets; unrelated assets are untouched.
    public sealed class V8CharacterImportDefaults : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            const string root = "Assets/LocalOnly/Tripo/MasterV8/Characters/";
            if (!assetPath.StartsWith(root, StringComparison.Ordinal) || !assetPath.Contains("/Textures/")) return;
            var file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (file != "BaseColor" && file != "Normal" && file != "MetallicSmoothness" && file != "AO") return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = file == "Normal" ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = file == "BaseColor";
            importer.mipmapEnabled = true;
            importer.isReadable = false;
            importer.maxTextureSize = file == "AO" ? 2048 : 4096;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.crunchedCompression = false;
            var platform = importer.GetPlatformTextureSettings("Standalone");
            platform.name = "Standalone";
            platform.overridden = true;
            platform.maxTextureSize = importer.maxTextureSize;
            platform.format = file == "Normal" ? TextureImporterFormat.BC5 : TextureImporterFormat.BC7;
            platform.compressionQuality = 100;
            importer.SetPlatformTextureSettings(platform);
        }
    }
}