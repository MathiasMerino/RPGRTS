using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Aethernia.Hd2d.Editor
{
    public static partial class PreviewAuthor
    {
        public const string Root = "Assets/_AETHERNIA_HD2D_PREVIEW";
        public const string ScenePath = Root + "/Aethernia_HD2D_Preview_01.unity";
        const string Art = Root + "/Art/";
        const string Cottage = "Assets/02_Prefabs/Environment/VillageE07/Architecture/StoneCottage_45x45m.prefab";
        const string Facade = "Assets/06_Environment/ArtEnv01/Prefabs/StoneCottage_45x45m_Fachada.prefab";
        const string Ref = "Assets/06_Environment/ArtEnv01/Prefabs/StoneCottage_45x45m_Tejas.prefab";
        const string Oak = "Assets/Art/Environments/Aethernia/VillaTripo/World/Roble de ribera.prefab";
        const string Fonts = "Assets/24_Typography/SDF/Aethernia ";
        static readonly Color Ink = Color32From(20, 19, 16), Gold = Color32From(218, 176, 108), Parchment = Color32From(238, 225, 196);
        static Color32 Color32From(byte r, byte g, byte b) => new(r, g, b, 255);

        [MenuItem("Tools/Aethernia/Open HD-2D Preview 01")]
        public static void Open()
        {
            if (!Application.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            if (System.IO.File.Exists(ScenePath)) throw new InvalidOperationException("Preview already authored.");
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art.TrimEnd('/') }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer) throw new InvalidOperationException(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 27;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(.5f, 3f/54);
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.59f,.63f,.68f);
            RenderSettings.ambientEquatorColor = new Color(.37f,.39f,.30f);
            RenderSettings.ambientGroundColor = new Color(.29f,.23f,.18f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.38f,.39f,.28f);
            RenderSettings.fogStartDistance = 18;
            RenderSettings.fogEndDistance = 31;
            var sun = new GameObject("Sol de la tarde").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(43,-53,0);
            sun.color = new Color(1,.80f,.56f);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .75f;
            RenderSettings.sun = sun;

            var world = new GameObject("Claro medieval · 15 × 15 m").transform;
            Dress(world);
            PlaceCottage(world);
            var oakA = Prefab(Oak, world, new Vector3(-5.8f,0,-2.15f), .68f, 61);
            Prefab(Oak, world, new Vector3(4.8f,0,5.65f), .73f, -25);
            Prefab(Oak, world, new Vector3(-7.7f,-.1f,6.4f), .88f, 180);
            Prefab(Oak, world, new Vector3(7.9f,-.05f,2.7f), .81f, 105);
            foreach (var tree in new[]{oakA})
            {
                var trunk = tree.AddComponent<CapsuleCollider>();
                trunk.center = Vector3.up;
                trunk.radius = .42f;
                trunk.height = 2;
            }

            var camera = new GameObject("Cámara ortográfica").AddComponent<Camera>();
            camera.gameObject.tag = "MainCamera";
            camera.transform.rotation = Quaternion.Euler(38,-36,0);
            camera.transform.position = new Vector3(-.65f,.6f,.85f) - camera.transform.forward * 16.5f;
            camera.orthographic = true;
            camera.orthographicSize = 5.8f;
            camera.farClipPlane = 42;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color32From(56,59,43);
            camera.allowMSAA = false;
            camera.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.None;

            var player = new GameObject("Guerrero · sprite original");
            player.transform.position = new Vector3(.55f, .025f, -2.35f);
            var hero = player.AddComponent<CharacterController>();
            hero.center = Vector3.up * .85f;
            hero.height = 1.7f;
            hero.radius = .25f;
            hero.stepOffset = .18f;
            hero.minMoveDistance = 0;
            var local = new GameObject("Guardabosques · sprite original");
            local.transform.position = new Vector3(1.55f, .017f, .90f);
            var localBody = local.AddComponent<CapsuleCollider>();
            localBody.center = Vector3.up*.8f;
            localBody.height = 1.6f;
            localBody.radius = .25f;
            var material = NewMaterial("Pixel cutout", "Aethernia/HD2D/Pixel Cutout");
            var shadow = NewMaterial("Contact shadow", "Aethernia/HD2D/Contact Shadow");
            var controller = player.AddComponent<PreviewController>();
            controller.View = camera;
            controller.Hero = hero;
            controller.Local = local.transform;
            controller.Front = Frames("Warrior_Front", 5);
            controller.Back = Frames("Warrior_Back", 5);
            controller.Villager = Frames("Ranger", 2);
            controller.HeroArt = SpriteActor(player.transform, camera, material, shadow, controller.Front[0]);
            controller.LocalArt = SpriteActor(local.transform, camera, material, shadow, controller.Villager[0]);
            CreateHud(controller);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Preview scene could not be saved.");
            AssetDatabase.SaveAssets();
            Debug.Log("P2_HD2D_SCENE " + ScenePath);
        }

        static void PlaceCottage(Transform world)
        {
            var house = Prefab(Cottage, world, new Vector3(-3.0f,0,3.25f), 1, -10);
            house.name = "Casa de piedra y tejas";
            // The original E07 shell, door and windows remain. Tile and trim sit on the roof anchor they were authored for.
            var pitch = house.transform.Find("Contextual cutaway/Pitched roof");
            if (pitch == null) throw new InvalidOperationException("Roof anchor absent.");
            Prefab(Ref, pitch, Vector3.zero, 1, 0);
            Prefab(Facade, pitch, Vector3.zero, 1, 0);
        }

        public static void Refine()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var old = GameObject.Find("Casa de piedra y tejas · ArtEnv01");
            if (old == null) throw new InvalidOperationException("Preview already refined or original placeholder absent.");
            PlaceCottage(old.transform.parent);
            UnityEngine.Object.DestroyImmediate(old);
            var c = UnityEngine.Object.FindAnyObjectByType<PreviewController>();
            c.View.transform.rotation = Quaternion.Euler(38,-36,0);
            c.View.transform.position = new Vector3(-.65f,.6f,.85f)-c.View.transform.forward*16.5f;
            c.HeroArt.transform.rotation = c.LocalArt.transform.rotation = c.View.transform.rotation;
            foreach (var text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
                if(text.text.Contains("Estudio HD")) text.text = "El claro del roble  /  Estudio HD-2D";
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Preview refinement was not saved.");
            Debug.Log("P2_HD2D_COTTAGE complete original prefab and original roof modules.");
        }

        static T Get<T>(string path) where T : UnityEngine.Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new InvalidOperationException("Missing asset: " + path);
        }
        static GameObject Prefab(string path, Transform parent, Vector3 where, float scale, float yaw)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Get<GameObject>(path), parent);
            go.transform.SetLocalPositionAndRotation(where, Quaternion.Euler(0,yaw,0));
            go.transform.localScale = Vector3.one * scale;
            return go;
        }
        static Material NewMaterial(string name, string shader)
        {
            var found = Shader.Find(shader) ?? throw new InvalidOperationException("Missing shader: " + shader);
            var mat = new Material(found) { name = name };
            AssetDatabase.CreateAsset(mat, Art + name + ".mat");
            return mat;
        }
        static Sprite[] Frames(string stem, int count)
        {
            var frames = new Sprite[count];
            for (var i=0;i<count;i++) frames[i] = Get<Sprite>(Art + stem + "_" + i + ".png");
            return frames;
        }
        static SpriteRenderer SpriteActor(Transform parent, Camera camera, Material ink, Material shadow, Sprite first)
        {
            var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
            blob.name = "Sombra de contacto";
            UnityEngine.Object.DestroyImmediate(blob.GetComponent<Collider>());
            blob.transform.SetParent(parent,false);
            blob.transform.SetLocalPositionAndRotation(Vector3.up*.004f,Quaternion.Euler(90,0,0));
            blob.transform.localScale = new Vector3(1.05f,.70f,1);
            var mesh = blob.GetComponent<MeshRenderer>();
            mesh.sharedMaterial = shadow;
            mesh.shadowCastingMode = ShadowCastingMode.Off;
            var art = new GameObject("Arte 2D").AddComponent<SpriteRenderer>();
            art.transform.SetParent(parent,false);
            art.transform.rotation = camera.transform.rotation;
            art.sharedMaterial = ink;
            art.sprite = first;
            art.shadowCastingMode = ShadowCastingMode.Off;
            return art;
        }

        static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 offset, Vector2 size)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = pivot;
            r.anchoredPosition = offset;
            r.sizeDelta = size;
            return r;
        }
        static RectTransform Card(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 offset, Vector2 size)
        {
            var frame = Rect(parent,name,anchor,pivot,offset,size);
            frame.gameObject.AddComponent<Image>().color = new Color(Gold.r*.67f,Gold.g*.67f,Gold.b*.67f,.95f);
            var inner = Rect(frame,"Interior",new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,size-Vector2.one*4);
            inner.gameObject.AddComponent<Image>().color = new Color(Ink.r,Ink.g,Ink.b,.94f);
            return inner;
        }
        static TMP_Text Label(Transform parent, string content, float y, float w, int size, bool title, Color color)
        {
            var r = Rect(parent, title ? "Título" : "Texto", new(0,1), new(0,1), new(17,-y), new(w,36));
            var label = r.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = Get<TMP_FontAsset>(Fonts + (title ? "Title" : "Body") + " SDF.asset");
            label.fontSize = size;
            label.color = color;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            label.text = content;
            return label;
        }
        static void CreateHud(PreviewController c)
        {
            var canvas = new GameObject("HUD de la prueba").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = c.View;
            canvas.planeDistance = 1;
            var scale = canvas.gameObject.AddComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1600,900);
            scale.matchWidthOrHeight = .45f;
            var header = Card(canvas.transform,"Identidad",new(0,1),new(0,1),new(26,-23),new(386,77));
            Label(header,"CRÓNICAS DE AETHERNIA",9,350,21,true,Gold);
            Label(header,"El claro del roble  /  Estudio HD-2D",41,350,19,false,Parchment);
            var info = Card(canvas.transform,"Controles",new(0,0),new(0,0),new(26,22),new(550,48));
            c.Prompt = Label(info,"WASD  Moverse    ·    E  Hablar cerca de la guardabosques",8,520,20,false,Parchment);
            var talk = Card(canvas.transform,"Diálogo",new(.5f,0),new(.5f,0),new(0,89),new(710,151));
            Label(talk,"IRIANA  /  GUARDABOSQUES",13,670,22,true,Gold);
            Label(talk,"Si sigues el empedrado, llegarás al refugio antes de que oscurezca.",55,670,22,false,Parchment);
            Label(talk,"ESC  Cerrar",105,670,19,false,Gold);
            c.Dialogue = talk.parent.gameObject;
            c.Dialogue.SetActive(false);
        }
    }
}
