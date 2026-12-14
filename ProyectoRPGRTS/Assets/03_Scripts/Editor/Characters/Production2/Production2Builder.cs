using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    // PRODUCTION 2.0: escena candidata apilada sobre CORE-REFINE-01, audio dinamico y catalogo visual propio.
    // CreateScene es autoria unica: no se repite sobre la escena guardada.
    public static class Production2Builder
    {
        public const string Root = "Assets/23_Production2";
        public const string ScenePath = "Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity";
        public const string SourceScene = "Assets/01_Scenes/01_GAMEPLAY/AetherniaCoreRefine01.unity";
        public const string AudioRoot = Root + "/Audio";
        public const string LibraryPath = AudioRoot + "/AudioLibrary.asset";
        public const string MixerPath = AudioRoot + "/AetherniaMixer.mixer";
        public const string CatalogPath = Root + "/Characters/ClassVisualsP2.asset";
        private const string SourceCatalog = "Assets/13_AlphaCandidate/Characters/ClassVisuals.asset";

        // ---------- Audio ----------
        public static void ConfigureAudio()
        {
            AssetDatabase.Refresh();
            foreach (var path in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioRoot }).Select(AssetDatabase.GUIDToAssetPath))
            {
                var importer = (AudioImporter)AssetImporter.GetAtPath(path); var settings = importer.defaultSampleSettings;
                var music = path.Contains("/Music/"); var loop = path.Contains("/Music/Mus_"); var bed = path.Contains("/Ambience/");
                settings.loadType = music || bed ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis; settings.quality = loop ? .6f : .5f;
                if (loop) settings.preloadAudioData = true;
                importer.forceToMono = path.Contains("/Sfx/"); importer.loadInBackground = bed; importer.defaultSampleSettings = settings; importer.SaveAndReimport();
            }
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            if (library == null) { library = ScriptableObject.CreateInstance<AudioLibrary>(); AssetDatabase.CreateAsset(library, LibraryPath); }
            AudioClip Clip(string name) { var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "/" + name + ".ogg"); if (clip == null) throw new InvalidOperationException("P2_FAIL missing audio " + name); return clip; }
            library.MainMenu = Clip("Music/Mus_MainTheme"); library.Exploration = Clip("Music/Mus_Exploration"); library.Village = Clip("Music/Mus_HumanVillage"); library.Dungeon = Clip("Music/Mus_Dungeon");
            library.RpgCombat = Clip("Music/Mus_RpgCombat"); library.RtsCombat = Clip("Music/Mus_RtsWar"); library.Tavern = Clip("Music/Mus_Tavern"); library.Mystery = Clip("Music/Mus_Mystery");
            library.Victory = Clip("Music/Stg_Victory"); library.Defeat = Clip("Music/Stg_Defeat");
            library.AmbienceVillage = Clip("Ambience/Amb_VillageDay"); library.AmbienceForest = Clip("Ambience/Amb_Forest"); library.AmbienceDungeon = Clip("Ambience/Amb_Dungeon"); library.AmbienceFire = Clip("Ambience/Amb_Fire");
            library.Steps = Enumerable.Range(1, 4).Select(i => Clip("Sfx/Sfx_Step" + i)).ToArray();
            library.Door = Clip("Sfx/Sfx_Door"); library.Anvil = Clip("Sfx/Sfx_Anvil"); library.Order = Clip("Sfx/Sfx_Order"); library.Notify = Clip("Sfx/Sfx_Notify"); library.Build = Clip("Sfx/Sfx_Build"); library.UnitMove = Clip("Sfx/Sfx_UnitMove");
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (mixer == null) { try { mixer = CreateMixer(); } catch (Exception e) { var inner = e.InnerException ?? e; Debug.LogWarning("P2_MIXER reflection failed: " + inner.GetType().Name + " " + inner.Message + " @ " + (inner.StackTrace ?? "").Split((char)10)[0].Trim()); } }
            if (mixer != null)
            {
                library.Mixer = mixer;
                AudioMixerGroup Group(string name) => mixer.FindMatchingGroups(name).FirstOrDefault(g => g.name == name);
                library.MusicGroup = Group("Music"); library.AmbienceGroup = Group("Ambience"); library.SfxGroup = Group("SFX"); library.UiGroup = Group("UI");
            }
            EditorUtility.SetDirty(library); AssetDatabase.SaveAssets();
            Debug.Log("P2_AUDIO library ready; mixer=" + (mixer != null) + " groups=" + (mixer == null ? "none" : string.Join(",", mixer.FindMatchingGroups("").Select(g => g.name))));
        }
        // Unity no expone una API publica para crear mezcladores; se usa el controlador interno del Editor y, si cambia, el sistema sigue funcionando sin grupos.
        private static AudioMixer CreateMixer()
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.Audio.AudioMixerController")).First(t => t != null);
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            var controller = type.GetMethod("CreateMixerControllerAtPath", all).Invoke(null, new object[] { MixerPath });
            var master = type.GetProperty("masterGroup", all).GetValue(controller);
            var create = type.GetMethod("CreateNewGroup", all); var attach = type.GetMethod("AddChildToParent", all);
            foreach (var name in new[] { "Music", "Ambience", "SFX", "UI" })
            {
                var group = create.Invoke(controller, new object[] { name, false }); attach.Invoke(controller, new[] { group, master });

            }
            EditorUtility.SetDirty((Object)controller); AssetDatabase.SaveAssets(); AssetDatabase.ImportAsset(MixerPath);
            return AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        }

        // ---------- Catalogo ----------
        // Copia del catalogo vigente; solo cambia el reemplazo del guerrero. Sin el modelo privado, la cadena existente cae al Humanoid E08.
        public static CharacterVisualCatalog EnsureCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(CatalogPath);
            if (catalog == null) { if (!AssetDatabase.CopyAsset(SourceCatalog, CatalogPath)) throw new InvalidOperationException("P2_FAIL catalog copy"); catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(CatalogPath); }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath);
            if (prefab != null)
            {
                var entry = catalog.FindEntry("warrior"); entry.ReplacementPrefab = prefab; entry.UseReplacement = true; entry.ReplacementRequiresAnimation = true; entry.ReferenceHeightMeters = TripoWarriorPipeline.TargetHeight;
                EditorUtility.SetDirty(catalog); AssetDatabase.SaveAssets();
            }
            Debug.Log("P2_CATALOG warrior=" + (catalog.Find("warrior") == null ? "none" : AssetDatabase.GetAssetPath(catalog.Find("warrior"))));
            return catalog;
        }

        // ---------- Escena ----------
        public static void CreateScene()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("P2_FAIL scene already authored; do not regenerate.");
            if (!AssetDatabase.CopyAsset(SourceScene, ScenePath)) throw new InvalidOperationException("P2_FAIL scene copy");
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var catalog = EnsureCatalog(); var previous = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(SourceCatalog); var swapped = 0;
            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (behaviour == null) continue; var serialized = new SerializedObject(behaviour); var property = serialized.GetIterator(); var changed = false;
                while (property.NextVisible(true))
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == previous) { property.objectReferenceValue = catalog; changed = true; swapped++; }
                if (changed) serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            var flow = Object.FindFirstObjectByType<DemoFlow>(FindObjectsInactive.Include);
            if (flow == null) throw new InvalidOperationException("P2_FAIL DemoFlow missing");
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            if (library == null) throw new InvalidOperationException("P2_FAIL run ConfigureAudio first");
            var node = new GameObject("P2 Audio Director"); var director = node.AddComponent<AudioDirector>();
            var hero = flow.Director.Hero.transform.position;
            director.Configure(library, flow, WorldAudioZones(library));
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Debug.Log("P2_SCENE created catalogReferences=" + swapped + " hero=" + hero.ToString("F1"));
            Report();
        }
        private static AudioZone[] WorldAudioZones(AudioLibrary library) => new[]
        {
            new AudioZone { Name = "Ruinas del Umbral", Center = new Vector3(80, 0, 0), Radius = 18, Dungeon = true, Music = library.Dungeon, Ambience = library.AmbienceDungeon },
            new AudioZone { Name = "Aldea humana", Center = new Vector3(-4, 0, 0), Radius = 19, Music = library.Village, Ambience = library.AmbienceVillage }
        };
        // One bounded migration of authored audio data; never rebuilds scene art, navigation or actors.
        public static void CompleteAudioZones()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var directors = Object.FindObjectsByType<AudioDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (directors.Length != 1) throw new InvalidOperationException("P2_FAIL expected one audio director");
            var director = directors[0]; var flow = Object.FindFirstObjectByType<DemoFlow>(FindObjectsInactive.Include);
            if (flow == null || director.Library == null) throw new InvalidOperationException("P2_FAIL missing existing audio references");
            var zones = new SerializedObject(director).FindProperty("zones");
            if (zones.arraySize == 2 && zones.GetArrayElementAtIndex(0).FindPropertyRelative("Dungeon").boolValue)
            { Debug.Log("P2_AUDIO_ZONES already configured; preserved"); return; }
            if (zones.arraySize != 1 || zones.GetArrayElementAtIndex(0).FindPropertyRelative("Name").stringValue != "Aldea humana")
                throw new InvalidOperationException("P2_FAIL custom zones preserved; inspect before migration");
            Undo.RecordObject(director, "Complete Production2 audio regions");
            director.Configure(director.Library, flow, WorldAudioZones(director.Library));
            EditorUtility.SetDirty(director); EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("P2_FAIL audio scene save");
            Debug.Log("P2_AUDIO_ZONES village radius=19m; forest fallback; dungeon radius=18m");
        }
        public static void Report()
        {
            var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
            {
                var renderers = root.GetComponentsInChildren<Renderer>(true); var bounds = new Bounds(root.transform.position, Vector3.zero); foreach (var r in renderers) bounds.Encapsulate(r.bounds);
                Debug.Log("P2_ROOT " + root.name + " children=" + root.transform.childCount + " renderers=" + renderers.Length + " centre=" + bounds.center.ToString("F0") + " size=" + bounds.size.ToString("F0") + (root.activeSelf ? "" : " (inactive)"));
            }
            var camera = Camera.main; if (camera != null) Debug.Log("P2_CAMERA pos=" + camera.transform.position.ToString("F1") + " rot=" + camera.transform.eulerAngles.ToString("F0") + " ortho=" + camera.orthographic + " size=" + camera.orthographicSize + " fov=" + camera.fieldOfView);
            Debug.Log("P2_LIGHTING ambient=" + RenderSettings.ambientMode + " fog=" + RenderSettings.fog + " lights=" + Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length + " volumes=" + Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        }

        public static void DressVillage()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Aethernia.Editor.Environment.Production2VillageArt.Redress(); EditorSceneManager.SaveScene(scene); CaptureVillage("World_P2");
        }
        public static void RefineCampfire()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var village = GameObject.Find(Aethernia.Editor.Environment.Production2VillageArt.RootName);
            var views = village.GetComponentsInChildren<AmbientEmitter>(true).Where(e => e.name.StartsWith("P2_Fogata", StringComparison.Ordinal))
                .Select(e => e.transform.position).ToArray();
            if (village.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>().Any(o => o.enabled && o.name.StartsWith("Fogata", StringComparison.Ordinal)))
                CaptureWorld("P2_Campfire_Before", views);
            if (!Aethernia.Editor.Environment.Production2VillageArt.RefineCampfireClearing()) return;
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("P2_FAIL campfire save");
            CaptureWorld("P2_Campfire_After", views);
        }
        public static void CaptureVillage(string label)
        {
            var flow = Object.FindFirstObjectByType<DemoFlow>(FindObjectsInactive.Include); var hero = flow.Director.Hero.transform.position;
            CaptureWorld(label, hero, hero + new Vector3(14, 0, 0), hero + new Vector3(-14, 0, 6), hero + new Vector3(0, 0, 16));
        }
        public static void Survey()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects().Where(r => r.activeSelf && (r.name.StartsWith("E07") || r.name.StartsWith("UX02") || r.name.StartsWith("CORE") || r.name.StartsWith("E05"))))
                foreach (Transform child in root.transform)
                {
                    var renderers = child.GetComponentsInChildren<Renderer>(false); if (renderers.Length == 0) continue; var b = renderers[0].bounds; foreach (var r in renderers) b.Encapsulate(r.bounds);
                    Debug.Log("P2_SURVEY " + root.name.Substring(0, 4) + " | " + child.name + " | n=" + renderers.Length + " kids=" + child.childCount + " c=" + b.center.ToString("F0") + " s=" + b.size.ToString("F0") + " col=" + child.GetComponentsInChildren<Collider>(false).Length);
                }
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(l => l.type == LightType.Directional))
                Debug.Log("P2_SUN " + light.name + " rot=" + light.transform.eulerAngles.ToString("F0") + " intensity=" + light.intensity + " color=" + light.color + " shadows=" + light.shadows + " strength=" + light.shadowStrength);
            Debug.Log("P2_AMBIENT sky=" + RenderSettings.ambientSkyColor + " equator=" + RenderSettings.ambientEquatorColor + " ground=" + RenderSettings.ambientGroundColor + " fog=" + RenderSettings.fogColor + " mode=" + RenderSettings.fogMode + " start=" + RenderSettings.fogStartDistance + " end=" + RenderSettings.fogEndDistance + " density=" + RenderSettings.fogDensity);
            foreach (var volume in Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Debug.Log("P2_VOLUME " + volume.name + " global=" + volume.isGlobal + " priority=" + volume.priority + " profile=" + (volume.sharedProfile == null ? "null" : AssetDatabase.GetAssetPath(volume.sharedProfile) + " [" + string.Join(",", volume.sharedProfile.components.Select(c => c.GetType().Name + (c.active ? "" : "(off)"))) + "]"));
            var triangulation = UnityEngine.AI.NavMesh.CalculateTriangulation(); var nav = new Bounds(); for (var i = 0; i < triangulation.vertices.Length; i++) { if (i == 0) nav = new Bounds(triangulation.vertices[0], Vector3.zero); else nav.Encapsulate(triangulation.vertices[i]); }
            Debug.Log("P2_NAVMESH vertices=" + triangulation.vertices.Length + " centre=" + nav.center.ToString("F0") + " size=" + nav.size.ToString("F0"));
            Debug.Log("P2_MATERIALS " + string.Join(", ", AssetDatabase.FindAssets("t:Material", new[] { "Assets/06_Environment/Medieval", "Assets/06_Environment/VillageE07", "Assets/06_Environment/CoreVillage" }).Select(g => Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).Distinct()));
        }
        // Captura con la camara de juego (misma rotacion y distancia) centrada en puntos del mundo.
        public static void CaptureWorld(string label, params Vector3[] points)
        {
            var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var camera = Camera.main; if (camera == null) throw new InvalidOperationException("P2_FAIL main camera missing");
            var position = camera.transform.position; var forward = camera.transform.forward; var distance = forward.y < -.01f ? position.y / -forward.y : 30;
            var tiles = new List<Texture2D>();
            { var warm = RenderTexture.GetTemporary(64, 64, 24); var keep = camera.targetTexture; camera.targetTexture = warm; camera.Render(); camera.targetTexture = keep; RenderTexture.ReleaseTemporary(warm); }
            foreach (var point in points)
            {
                camera.transform.position = point - forward * distance;
                var texture = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var before = RenderTexture.active; var target = camera.targetTexture;
                camera.targetTexture = texture; camera.Render(); RenderTexture.active = texture;
                var image = new Texture2D(1280, 720, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply(); tiles.Add(image);
                RenderTexture.active = before; camera.targetTexture = target; RenderTexture.ReleaseTemporary(texture);
            }
            camera.transform.position = position; P2Studio.SaveSheet(label, tiles, Mathf.Min(2, tiles.Count));
        }
        public static void CaptureBaseline()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); var flow = Object.FindFirstObjectByType<DemoFlow>(FindObjectsInactive.Include); var hero = flow.Director.Hero.transform.position;
            CaptureWorld("World_Baseline", hero, hero + new Vector3(14, 0, 0), hero + new Vector3(-14, 0, 6), hero + new Vector3(0, 0, 16));
        }
        public static void Setup() { ConfigureAudio(); CreateScene(); CaptureBaseline(); }
        // Build de revision. El modelo privado del guerrero solo entra si existe en esta maquina.
        public static void Build()
        {
            EnsureCatalog(); Directory.CreateDirectory("Builds/Production2Windows"); Directory.CreateDirectory("Logs/PRODUCTION2");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = "Builds/Production2Windows/Aethernia.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new InvalidOperationException("P2_FAIL build");
            var text = "PASS Unity " + Application.unityVersion + " bytes=" + report.summary.totalSize + " seconds=" + report.summary.totalTime.TotalSeconds + " privateWarrior=" + TripoWarriorPipeline.SourceAvailable;
            File.WriteAllText("Logs/PRODUCTION2/build.txt", text); Debug.Log("P2_BUILD " + text);
        }
    }
}
