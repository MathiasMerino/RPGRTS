using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Aethernia.Editor.Typography
{
    // Font assets SDF estaticos y presets de material reutilizables. No toca escenas, prefabs ni la fuente existente.
    // Cinzel y Source Sans 3: SIL Open Font License 1.1 (licencias junto a los TTF).
    public static class AetherniaTypographyBuilder
    {
        public const string Root = "Assets/24_Typography";
        private const string Existing = "Assets/10_Demo/Fonts/AetherniaBodySDF.asset";
        private const string Liberation = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private static string Charset()
        {
            var text = new System.Text.StringBuilder();
            for (var c = 32; c < 127; c++) text.Append((char)c);
            for (var c = 161; c < 256; c++) text.Append((char)c);
            text.Append("–—‘’“”…•·×€ŒœŠšŽž→←↑↓"); return text.ToString();
        }
        private static TMP_FontAsset Font(string ttf, string name, int sampling, int padding, GlyphRenderMode mode, int width, int height)
        {
            var path = Root + "/SDF/" + name + ".asset"; var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path); if (existing != null) return existing;
            var source = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(Root + "/Fonts/" + ttf);
            var asset = TMP_FontAsset.CreateFontAsset(source, sampling, padding, mode, width, height, AtlasPopulationMode.Dynamic, false);
            asset.name = name; AssetDatabase.CreateAsset(asset, path);
            asset.atlasTexture.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
            asset.material.name = name + " Material"; AssetDatabase.AddObjectToAsset(asset.material, asset);
            var complete = asset.TryAddCharacters(Charset(), out var missing);
            // Estatico: el atlas deja de reescribirse en cada sesion. Lo que falte cae en la fuente anterior.
            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            asset.fallbackFontAssetTable = new List<TMP_FontAsset>();
            foreach (var fallback in new[] { Existing, Liberation }) { var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fallback); if (font != null) asset.fallbackFontAssetTable.Add(font); }
            EditorUtility.SetDirty(asset); EditorUtility.SetDirty(asset.atlasTexture); EditorUtility.SetDirty(asset.material);
            Debug.Log("TYPO_FONT " + name + " glyphs=" + asset.characterTable.Count + " complete=" + complete + " missing='" + missing + "' atlas=" + asset.atlasWidth + "x" + asset.atlasHeight + " ratio=" + (padding / (float)sampling).ToString("F2"));
            return asset;
        }
        private static Material Preset(TMP_FontAsset font, string label, Color face, float dilate, Color outline, float outlineWidth, Color underlay, float underlayY, float softness)
        {
            // Convencion TMP: "<font asset> - <preset>" aparece como preset del mismo font asset.
            var path = Root + "/SDF/" + font.name + " - " + label + ".mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(font.material); AssetDatabase.CreateAsset(material, path); }
            material.SetColor(ShaderUtilities.ID_FaceColor, face); material.SetFloat(ShaderUtilities.ID_FaceDilate, dilate);
            material.SetColor(ShaderUtilities.ID_OutlineColor, outline); material.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
            if (outlineWidth > 0) material.EnableKeyword("OUTLINE_ON"); else material.DisableKeyword("OUTLINE_ON");
            if (underlay.a > 0)
            {
                material.EnableKeyword("UNDERLAY_ON"); material.SetColor(ShaderUtilities.ID_UnderlayColor, underlay);
                material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0); material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, underlayY); material.SetFloat(ShaderUtilities.ID_UnderlayDilate, .1f); material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, softness);
            }
            else material.DisableKeyword("UNDERLAY_ON");
            EditorUtility.SetDirty(material); return material;
        }

        public static void Build()
        {
            AssetDatabase.Refresh(); if (!AssetDatabase.IsValidFolder(Root + "/SDF")) AssetDatabase.CreateFolder(Root, "SDF");
            // Cuerpo con hinting para tamanos de 13 a 18 px; titulos sin hinting para conservar el dibujo de las capitales.
            var body = Font("SourceSans3-Regular.ttf", "Aethernia Body SDF", 72, 8, GlyphRenderMode.SDFAA_HINTED, 2048, 1024);
            var strong = Font("SourceSans3-Semibold.ttf", "Aethernia Body Strong SDF", 72, 8, GlyphRenderMode.SDFAA_HINTED, 2048, 1024);
            var italic = Font("SourceSans3-It.ttf", "Aethernia Body Italic SDF", 72, 8, GlyphRenderMode.SDFAA_HINTED, 2048, 1024);
            var title = Font("Cinzel-Bold.ttf", "Aethernia Title SDF", 96, 12, GlyphRenderMode.SDFAA, 2048, 2048);
            var heading = Font("Cinzel-Regular.ttf", "Aethernia Heading SDF", 96, 12, GlyphRenderMode.SDFAA, 2048, 2048);
            Color ink = new Color(.93f, .89f, .80f), gold = new Color(.90f, .74f, .38f), dark = new Color(.07f, .05f, .03f, 1), shade = new Color(0, 0, 0, .65f), none = new Color(0, 0, 0, 0);
            Preset(title, "Titulo Oro", gold, .05f, dark, .12f, shade, -.6f, .35f); Preset(heading, "Subtitulo", ink, 0, dark, .08f, shade, -.45f, .3f);
            Preset(body, "Dialogo", ink, 0, dark, 0, none, 0, 0); Preset(body, "HUD", Color.white, .04f, dark, .14f, shade, -.4f, .2f);
            Preset(strong, "Boton", ink, 0, dark, .06f, none, 0, 0); Preset(strong, "Aviso", gold, 0, dark, .1f, shade, -.4f, .25f); Preset(strong, "Dano", Color.white, .06f, dark, .2f, shade, -.5f, .2f);
            AssetDatabase.SaveAssets(); Specimen(new[] { AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Existing), body, strong, italic, heading, title });
        }

        // Hoja de muestra a escala 1:1 (una unidad = un pixel) para juzgar bordes a tamanos reales de la interfaz.
        public static void Specimen(TMP_FontAsset[] fonts)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (var size in new[] { new Vector2Int(1920, 1080), new Vector2Int(1366, 768) })
            {
                var scale = size.y / 720f; var node = new GameObject("Specimen camera"); var camera = node.AddComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = size.y * .5f;
                camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.11f, .09f, .07f); camera.transform.position = new Vector3(size.x * .5f, -size.y * .5f, -10); camera.nearClipPlane = .1f; camera.farClipPlane = 50;
                var created = new List<GameObject> { node }; var y = 14f * scale;
                foreach (var font in fonts)
                {
                    if (font == null) continue;
                    foreach (var points in new[] { 13, 15, 17, 22, 36 })
                    {
                        var text = new GameObject(font.name + points).AddComponent<TextMeshPro>(); created.Add(text.gameObject); var pixels = points * scale;
                        text.font = font; text.fontSize = pixels * 10; text.color = new Color(.93f, .89f, .80f); text.alignment = TextAlignmentOptions.TopLeft; text.textWrappingMode = TextWrappingModes.NoWrap; text.extraPadding = true;
                        text.rectTransform.pivot = new Vector2(0, 1); text.rectTransform.sizeDelta = new Vector2(size.x, pixels * 2); text.transform.position = new Vector3(16 * scale, -y, 0);
                        text.text = points + " · " + font.name.Replace("Aethernia ", "").Replace(" SDF", "") + " · Crónicas de Aethernia — ¿Misión cumplida? ¡Ñandú, pingüino, corazón! 0123456789 PV 18/18";
                        text.ForceMeshUpdate(); y += pixels * 1.42f;
                    }
                    y += 8 * scale;
                }
                var target = RenderTexture.GetTemporary(size.x, size.y, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var before = RenderTexture.active;
                camera.targetTexture = target; camera.Render(); camera.Render(); RenderTexture.active = target;
                var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0); image.Apply();
                var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Builds/Production2/Captures")); Directory.CreateDirectory(folder);
                var file = Path.Combine(folder, "Typography_Specimen_" + size.y + ".png"); File.WriteAllBytes(file, image.EncodeToPNG()); Debug.Log("TYPO_CAPTURE " + file);
                RenderTexture.active = before; camera.targetTexture = null; RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(image); foreach (var item in created) Object.DestroyImmediate(item);
            }
        }
    }
}
