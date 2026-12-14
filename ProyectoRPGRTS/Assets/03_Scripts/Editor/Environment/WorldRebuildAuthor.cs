using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.AI;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        public static void Inspect()
        {
            var scene = EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            var rows = new System.Collections.Generic.List<string>();
            foreach (var root in scene.GetRootGameObjects()) Describe(root.transform, 0);
            Directory.CreateDirectory("Logs/WorldRebuild");
            File.WriteAllLines("Logs/WorldRebuild/layout.txt", rows);
            void Describe(Transform t, int level)
            {
                var types = string.Join(",", t.GetComponents<Component>().Where(c => c != null && c is not Transform).Select(c => c.GetType().Name));
                var renderers = t.GetComponentsInChildren<Renderer>(true);
                var physical = t.GetComponentsInChildren<Collider>(true).Count(c => c.enabled && !c.isTrigger);
                var renderer = t.GetComponent<Renderer>(); var b = renderer != null ? renderer.bounds.ToString() : string.Empty;
                rows.Add($"{new string(' ',level*2)}{t.name}|{t.position:F2}|{types}|renders {renderers.Length}; colliders {physical}; bounds {b}");
                if (level >= 2 && !(t.parent.name.Contains("Architecture") || t.parent.name.Contains("Terrain and roads"))) return;
                foreach (Transform child in t) Describe(child, level + 1);
            }
        }
    }
}

