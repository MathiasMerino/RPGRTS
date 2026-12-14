using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    // PRODUCTION 2.0. El modelo fuente es privado (Assets/LocalOnly, fuera de Git).
    // Todo el codigo tolera su ausencia: sin FBX no se crea ni se modifica nada.
    public static class TripoWarriorPipeline
    {
        public const string Root = "Assets/LocalOnly/Tripo/WarriorHuman";
        public const string FbxPath = Root + "/WarriorHuman.fbx";
        public const string MaterialPath = Root + "/WarriorHuman_URP.mat";
        public const string MaskPath = Root + "/Textures/MetallicSmoothness.png";
        public const string PrefabPath = Root + "/WarriorHuman_Visual.prefab";
        public const float TargetHeight = 1.80f;
        public static bool SourceAvailable => File.Exists(FbxPath);

        public static void Import()
        {
            AssetDatabase.Refresh();
            if (!SourceAvailable) { Debug.Log("P2_WARRIOR_IMPORT skipped: private source not present."); return; }
            ConfigureTexture(Root + "/Textures/BaseColor.jpg", true, false, 4096);
            ConfigureTexture(Root + "/Textures/Normal.jpg", false, true, 2048);
            BuildMask();
            var material = BuildMaterial();
            var importer = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
            HumanoidImportPipeline.ConfigureFbx(importer);
            importer.bakeAxisConversion = true; importer.importBlendShapes = false; importer.importAnimation = false;
            importer.importNormals = ModelImporterNormals.Import; importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.isReadable = true; importer.globalScale = 1; importer.SaveAndReimport();
            var height = MeasureHeight();
            if (height <= .01f) throw new InvalidOperationException("P2_FAIL height not measurable");
            importer = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
            importer.globalScale = TargetHeight / height; importer.SaveAndReimport();
            Report(material, height);
            importer = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
            importer.isReadable = false; importer.SaveAndReimport();
            AssetDatabase.SaveAssets();
        }

        public static void CaptureBind()
        {
            if (!SourceAvailable) { Debug.Log("P2_CAPTURE skipped: private source not present."); return; }
            using (var studio = new P2Studio())
            {
                var instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath)); instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                var tiles = new System.Collections.Generic.List<Texture2D>(); var centre = new Vector3(0, .92f, 0);
                foreach (var yaw in new[] { 0f, 45f, 90f, 180f }) tiles.Add(studio.Shot(centre, yaw, 8, 4.6f, 512, 768));
                tiles.Add(studio.Shot(new Vector3(0, 1.62f, 0), 15, 4, 1.25f, 512, 768)); tiles.Add(studio.Shot(new Vector3(0, 1.2f, 0), -35, 10, 2.2f, 512, 768));
                P2Studio.SaveSheet("Warrior_Bind", tiles, 6); Object.DestroyImmediate(instance);
            }
        }
        private const string SwordPath = "Assets/02_Prefabs/Characters/Visuals/TrainingSword_96cm.prefab";
        private const string Equipment = WarriorAnimationAuthor.Root + "/Equipment";

        private static Material EquipmentMaterial(string name, Color color, float metallic, float smoothness)
        {
            var path = Equipment + "/" + name + ".mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { WarriorAnimationAuthor.Folder(Equipment); material = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(material, path); }
            material.SetColor("_BaseColor", color); material.SetFloat("_Metallic", metallic); material.SetFloat("_Smoothness", smoothness); material.enableInstancing = true; EditorUtility.SetDirty(material); return material;
        }
        private static void Piece(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            var node = GameObject.CreatePrimitive(type); node.name = name; Object.DestroyImmediate(node.GetComponent<Collider>());
            node.transform.SetParent(parent, false); node.transform.localPosition = position; node.transform.localScale = scale; node.GetComponent<Renderer>().sharedMaterial = material;
        }
        private static Transform Socket(string name, Transform parent, Vector3 position, Quaternion rotation)
        { var socket = new GameObject(name).transform; socket.SetParent(parent, false); socket.SetPositionAndRotation(position, rotation); return socket; }

        internal static Transform HandFrame(Animator animator, bool right, out Vector3 fingers, out Vector3 palm, out Vector3 thumbSide)
        {
            var hand = animator.GetBoneTransform(right ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
            var middle = animator.GetBoneTransform(right ? HumanBodyBones.RightMiddleProximal : HumanBodyBones.LeftMiddleProximal);
            var thumb = animator.GetBoneTransform(right ? HumanBodyBones.RightThumbProximal : HumanBodyBones.LeftThumbProximal);
            fingers = (middle.position - hand.position).normalized;
            var thumbVector = thumb.position - hand.position;
            thumbSide = (thumbVector - fingers * Vector3.Dot(thumbVector, fingers)).normalized;
            palm = Vector3.Cross(fingers, thumbSide) * (right ? 1f : -1f);
            return hand;
        }

        // Prefab visual privado: cuerpo Tripo + sockets + espada del inventario + escudo original. Sin fisicas ni logica de juego.
        public static void BuildPrefab()
        {
            if (!SourceAvailable) { Debug.Log("P2_PREFAB skipped: private source not present."); return; }
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(WarriorAnimationAuthor.ProfilePath);
            if (profile == null) throw new InvalidOperationException("P2_FAIL animation profile missing; run WarriorAnimationAuthor.Author first");
            var root = new GameObject("WarriorHuman_Visual");
            try
            {
                var body = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath), root.transform);
                body.name = "Body"; body.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                foreach (var renderer in body.GetComponentsInChildren<Renderer>(true)) { renderer.sharedMaterial = material; if (renderer is SkinnedMeshRenderer skin) { skin.updateWhenOffscreen = false; skin.quality = SkinQuality.Bone4; } }
                var animator = body.GetComponent<Animator>(); animator.applyRootMotion = false; animator.fireEvents = false; animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms; animator.enabled = false;
                Transform Bone(HumanBodyBones bone) => animator.GetBoneTransform(bone);
                Vector3 forward = root.transform.forward, up = Vector3.up;
                // Mano derecha: empunadura en la palma, hoja hacia el lado del pulgar.
                var rightHand = HandFrame(animator, true, out var rf, out var rp, out var rt);
                var right = Socket("Socket_RightHand", rightHand, rightHand.position + rf * .085f + rp * .03f, Quaternion.LookRotation(rt, rf));
                var leftHand = HandFrame(animator, false, out _, out var lp, out _);
                var forearm = Bone(HumanBodyBones.LeftLowerArm); var along = (leftHand.position - forearm.position).normalized;
                var left = Socket("Socket_LeftHand", forearm, Vector3.Lerp(forearm.position, leftHand.position, .7f) - lp * .075f, Quaternion.LookRotation(along, -lp));
                var chest = Bone(HumanBodyBones.UpperChest) ?? Bone(HumanBodyBones.Chest);
                Socket("Socket_Back", chest, chest.position - forward * .16f + up * .05f, Quaternion.LookRotation(up, -forward));
                var hips = Bone(HumanBodyBones.Hips); Socket("Socket_Hip", hips, hips.position - root.transform.right * .2f, Quaternion.LookRotation(-up - forward * .4f, -root.transform.right));
                var head = Bone(HumanBodyBones.Head); Socket("Socket_Head", head, head.position + up * .12f, Quaternion.LookRotation(forward, up));

                var sword = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SwordPath)); sword.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var parts = sword.GetComponentsInChildren<Renderer>(true); var all = parts[0].bounds; foreach (var part in parts) all.Encapsulate(part.bounds);
                var axis = all.size.x > all.size.y ? (all.size.x > all.size.z ? Vector3.right : Vector3.forward) : (all.size.y > all.size.z ? Vector3.up : Vector3.forward);
                var grip = parts.FirstOrDefault(r => r.name.Contains("Leather")) ?? parts[0]; var gripPoint = grip.bounds.center;
                if (Vector3.Dot(all.center - gripPoint, axis) < 0) axis = -axis;
                sword.transform.SetParent(right, false); sword.transform.localRotation = Quaternion.FromToRotation(axis, Vector3.forward); sword.transform.localPosition = -(sword.transform.localRotation * gripPoint);

                var wood = EquipmentMaterial("ShieldWood", new Color(.33f, .21f, .12f), 0, .25f); var iron = EquipmentMaterial("ShieldIron", new Color(.42f, .43f, .45f), .9f, .55f);
                var paint = EquipmentMaterial("ShieldPaint", new Color(.12f, .16f, .27f), 0, .3f);
                var shield = new GameObject("RoundShield").transform; shield.SetParent(left, false);
                SetShieldFit(shield);
                Piece(shield, PrimitiveType.Cylinder, "Rim", new Vector3(0, .012f, 0), new Vector3(.60f, .014f, .60f), iron);
                Piece(shield, PrimitiveType.Cylinder, "Planks", new Vector3(0, .016f, 0), new Vector3(.56f, .016f, .56f), wood);
                Piece(shield, PrimitiveType.Cylinder, "Field", new Vector3(0, .02f, 0), new Vector3(.44f, .0165f, .44f), paint);
                Piece(shield, PrimitiveType.Sphere, "Boss", new Vector3(0, .036f, 0), new Vector3(.15f, .08f, .15f), iron);

                var rig = root.AddComponent<HumanoidVisualRig>(); rig.Configure(animator);
                root.AddComponent<HumanoidAnimationDriver>().Configure(rig, profile);
                var model = root.AddComponent<CharacterVisualModel>();
                model.ConfigureBindings(new[] { new EquipmentVisualBinding { Slot = VisualEquipmentSlot.Weapon, Source = EquipmentStateSource.Weapon, ItemId = "training-sword", Visual = sword } });
                model.ConfigureAnchor(right);
                foreach (var collider in root.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                var usable = CharacterVisualContract.CanUse(prefab, true, out var reason, true);
                Debug.Log("P2_PREFAB contract=" + usable + " reason=" + reason + " swordAxis=" + axis + " grip=" + gripPoint.ToString("F3") + " audit=" + string.Join("|", HumanoidImportPipeline.Audit(prefab)));
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static void SetShieldFit(Transform shield)
        {
            shield.localPosition = new Vector3(0, .026f, 0);
            shield.localScale = new Vector3(.90f, 1, .90f);
        }

        // Adjust only the existing equipment mount; preserve the source model, GUID and bindings.
        public static void RefineForearmShield()
        {
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                var animator = root.GetComponentInChildren<Animator>(true);
                var forearm = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.LeftLowerArm) : null;
                var shield = forearm != null ? forearm.Find("Socket_LeftHand/RoundShield") : null;
                if (shield == null) throw new InvalidOperationException("P2_FAIL existing forearm shield not found");
                SetShieldFit(shield);
                if (PrefabUtility.SaveAsPrefabAsset(root, PrefabPath) == null)
                    throw new InvalidOperationException("P2_FAIL could not save the forearm shield fit");
                Debug.Log("P2_SHIELD adjusted existing forearm mount (0.54 m)");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        public static void AuthorAll() { WarriorAnimationAuthor.Author(); BuildPrefab(); WarriorAnimationAuthor.CaptureClips(); }
        internal static void ConfigureTexture(string path, bool srgb, bool normal, int size)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("P2_FAIL missing texture " + path);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = srgb; importer.maxTextureSize = size; importer.mipmapEnabled = true;
            importer.anisoLevel = 4; importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        // URP Lit: metal en R, suavidad (1-rugosidad) en A.
        internal static void BuildMask(string root = Root, string maskPath = MaskPath)
        {
            if (File.Exists(maskPath)) return;
            var metal = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            var rough = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            try
            {
                metal.LoadImage(File.ReadAllBytes(root + "/Textures/Metallic.jpg"));
                rough.LoadImage(File.ReadAllBytes(root + "/Textures/Roughness.jpg"));
                if (metal.width != rough.width || metal.height != rough.height) throw new InvalidOperationException("P2_FAIL mask sizes differ");
                var m = metal.GetPixels32(); var r = rough.GetPixels32(); var o = new Color32[m.Length];
                for (var i = 0; i < m.Length; i++) o[i] = new Color32(m[i].r, m[i].r, m[i].r, (byte)(255 - r[i].r));
                var mask = new Texture2D(metal.width, metal.height, TextureFormat.RGBA32, false, true);
                mask.SetPixels32(o); mask.Apply(); File.WriteAllBytes(maskPath, mask.EncodeToPNG()); Object.DestroyImmediate(mask);
            }
            finally { Object.DestroyImmediate(metal); Object.DestroyImmediate(rough); }
            AssetDatabase.ImportAsset(maskPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(maskPath);
            importer.sRGBTexture = false; importer.alphaSource = TextureImporterAlphaSource.FromInput; importer.alphaIsTransparency = false;
            importer.maxTextureSize = 2048; importer.textureCompression = TextureImporterCompression.CompressedHQ; importer.SaveAndReimport();
        }

        internal static Material BuildMaterial(string root = Root, string materialPath = MaterialPath, string maskPath = MaskPath)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null) { material = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(material, materialPath); }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(root + "/Textures/BaseColor.jpg"));
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(root + "/Textures/Normal.jpg"));
            material.SetFloat("_BumpScale", 1f); material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(maskPath));
            material.EnableKeyword("_METALLICSPECGLOSSMAP"); material.SetFloat("_Smoothness", .85f); material.SetFloat("_Metallic", 1f);
            material.enableInstancing = true; EditorUtility.SetDirty(material); return material;
        }

        public static Bounds WorldBounds(GameObject instance) => HumanoidImportPipeline.MeasureSkinnedBounds(instance);

        private static float MeasureHeight()
        {
            var instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath));
            try { return WorldBounds(instance).size.y; }
            finally { Object.DestroyImmediate(instance); }
        }
        private static void Report(Material material, float sourceHeight)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            var animator = model.GetComponent<Animator>(); var avatar = animator == null ? null : animator.avatar;
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>(true); var mesh = skin.sharedMesh;
            var text = new StringBuilder();
            text.Append("P2_WARRIOR_IMPORT avatarValid=").Append(avatar != null && avatar.isValid).Append(" human=").Append(avatar != null && avatar.isHuman);
            text.Append(" sourceHeight=").Append(sourceHeight.ToString("F3")).Append(" verts=").Append(mesh.vertexCount).Append(" tris=").Append(mesh.triangles.Length / 3);
            text.Append(" submeshes=").Append(mesh.subMeshCount).Append(" bones=").Append(skin.bones.Length).Append(" bindposes=").Append(mesh.bindposes.Length);
            text.Append(" uv0=").Append(mesh.uv.Length == mesh.vertexCount).Append(" tangents=").Append(mesh.tangents.Length == mesh.vertexCount);
            Debug.Log(text.ToString());
            var weights = mesh.boneWeights; int unweighted = 0, four = 0; float worst = 0;
            foreach (var w in weights) { var sum = w.weight0 + w.weight1 + w.weight2 + w.weight3; if (sum < .01f) unweighted++; if (w.weight3 > 0) four++; worst = Mathf.Max(worst, Mathf.Abs(1 - sum)); }
            Debug.Log("P2_WARRIOR_SKIN unweighted=" + unweighted + " fourInfluence=" + four + " worstSumError=" + worst.ToString("F4") + " rootBone=" + (skin.rootBone == null ? "null" : skin.rootBone.name));
            var instance = Object.Instantiate(model);
            try
            {
                var a = instance.GetComponent<Animator>();
                var missing = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>().Where(b => b != HumanBodyBones.LastBone && a.GetBoneTransform(b) == null).Select(b => b.ToString()).ToArray();
                Debug.Log("P2_WARRIOR_HUMAN mapped=" + (55 - missing.Length) + "/55 missing=" + string.Join(",", missing));
                var s = instance.GetComponentInChildren<SkinnedMeshRenderer>(true); var b2 = WorldBounds(instance);
                var foot = a.GetBoneTransform(HumanBodyBones.LeftFoot); var toes = a.GetBoneTransform(HumanBodyBones.LeftToes);
                var head = a.GetBoneTransform(HumanBodyBones.Head); var leftHand = a.GetBoneTransform(HumanBodyBones.LeftHand);
                Debug.Log("P2_WARRIOR_POSE bounds=" + b2.size.ToString("F3") + " min=" + b2.min.ToString("F3") + " toeForward=" + (toes == null ? "n/a" : (toes.position - foot.position).ToString("F3")) + " headY=" + head.position.y.ToString("F3") + " leftHand=" + leftHand.position.ToString("F3") + " rootRot=" + instance.transform.eulerAngles.ToString("F1") + " skinRot=" + s.transform.eulerAngles.ToString("F1") + " humanScale=" + a.humanScale.ToString("F3"));
            }
            finally { Object.DestroyImmediate(instance); }
            Debug.Log("P2_WARRIOR_MATERIAL shader=" + material.shader.name + " base=" + (material.GetTexture("_BaseMap") != null) + " normal=" + (material.GetTexture("_BumpMap") != null) + " mask=" + (material.GetTexture("_MetallicGlossMap") != null));
        }
    }
}
