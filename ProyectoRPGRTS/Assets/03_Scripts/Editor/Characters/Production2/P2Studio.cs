using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    // Estudio de captura fuera de pantalla para revisar personajes y clips. Solo evidencia local (Builds/ esta fuera de Git).
    public sealed class P2Studio : IDisposable
    {
        public static string CaptureDirectory
        {
            get { var path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Builds/Production2/Captures")); Directory.CreateDirectory(path); return path; }
        }
        private readonly Camera camera; private readonly List<Object> owned = new List<Object>();
        public P2Studio(bool ground = true)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.42f, .43f, .47f);
            var cameraNode = new GameObject("P2StudioCamera"); camera = cameraNode.AddComponent<Camera>(); owned.Add(cameraNode);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.16f, .17f, .2f); camera.fieldOfView = 28; camera.nearClipPlane = .05f; camera.farClipPlane = 80; camera.enabled = false;
            Light("Key", new Vector3(38, -150, 0), new Color(1f, .95f, .86f), 1.35f, true);
            Light("Fill", new Vector3(20, 40, 0), new Color(.7f, .8f, 1f), .55f, false);
            if (!ground) return;
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane); plane.transform.localScale = Vector3.one * 3; owned.Add(plane);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")); material.SetColor("_BaseColor", new Color(.3f, .29f, .27f)); material.SetFloat("_Smoothness", .1f);
            plane.GetComponent<Renderer>().sharedMaterial = material; Object.DestroyImmediate(plane.GetComponent<Collider>());
        }
        private void Light(string name, Vector3 euler, Color color, float intensity, bool shadows)
        {
            var node = new GameObject(name); var light = node.AddComponent<Light>(); light.type = LightType.Directional; light.color = color; light.intensity = intensity;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None; node.transform.eulerAngles = euler; owned.Add(node);
        }
        // yaw 0 mira al sujeto desde +Z (frente de un personaje orientado a +Z).
        public Texture2D Shot(Vector3 target, float yaw, float pitch, float distance, int width, int height)
        {
            var rotation = Quaternion.Euler(pitch, yaw + 180, 0);
            camera.transform.position = target - rotation * Vector3.forward * distance; camera.transform.rotation = rotation;
            var texture = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); texture.antiAliasing = 4;
            var previous = RenderTexture.active;
            try
            {
                camera.targetTexture = texture; camera.aspect = (float)width / height; camera.Render(); RenderTexture.active = texture;
                var image = new Texture2D(width, height, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); return image;
            }
            finally { RenderTexture.active = previous; camera.targetTexture = null; RenderTexture.ReleaseTemporary(texture); }
        }
        public static string SaveSheet(string name, IList<Texture2D> tiles, int columns)
        {
            int w = tiles[0].width, h = tiles[0].height, rows = (tiles.Count + columns - 1) / columns;
            var sheet = new Texture2D(w * columns, h * rows, TextureFormat.RGB24, false);
            var fill = new Color32[sheet.width * sheet.height]; sheet.SetPixels32(fill);
            for (var i = 0; i < tiles.Count; i++) { sheet.SetPixels((i % columns) * w, (rows - 1 - i / columns) * h, w, h, tiles[i].GetPixels()); Object.DestroyImmediate(tiles[i]); }
            sheet.Apply(); var path = Path.Combine(CaptureDirectory, name + ".png"); File.WriteAllBytes(path, sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
            Debug.Log("P2_CAPTURE " + path); return path;
        }
        public void Dispose() { foreach (var item in owned) if (item != null) Object.DestroyImmediate(item); }
    }
}
