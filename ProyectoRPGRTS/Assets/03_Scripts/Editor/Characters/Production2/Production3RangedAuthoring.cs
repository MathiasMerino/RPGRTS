using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Pose = Aethernia.Editor.Characters.AuthorPose;

namespace Aethernia.Editor.Characters
{
    public static class Production3RangedAuthoring
    {
        private const string Root = Production3Authoring.Root;
        public const string ArcherPath = Root + "/Skeleton_Archer.prefab";
        public const string MagePath = Root + "/Skeleton_Mage.prefab";

        public static void Integrate()
        {
            RefreshVestment();
            var archer = Prepare(ArcherPath, GuardianStyle.Archer);
            var mage = Prepare(MagePath, GuardianStyle.Arcane);
            LiftVestmentSigil();
            Production3Authoring.CapturePoses(archer, "P3_Skeleton_Archer_Poses");
            Production3Authoring.CapturePoses(mage, "P3_Skeleton_Mage_Poses");

            var scene = EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            var dungeon = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<DungeonExpedition>(true)).Single();
            using var entry = new SerializedObject(dungeon);
            Assign(entry.FindProperty("firstRangedGuardian"), archer, "Arquero óseo", GuardianStyle.Archer);
            Assign(entry.FindProperty("secondRangedGuardian"), mage, "Mago óseo", GuardianStyle.Arcane);
            if (entry.ApplyModifiedPropertiesWithoutUndo() && !EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("P3_FAIL ranged scene save");
            Debug.Log("P3_RANGED " + scene.path);
        }

        private static void Assign(SerializedProperty property, GameObject visual, string title, GuardianStyle style)
        {
            property.FindPropertyRelative(nameof(RangedGuardian.Visual)).objectReferenceValue = visual;
            property.FindPropertyRelative(nameof(RangedGuardian.Title)).stringValue = title;
            property.FindPropertyRelative(nameof(RangedGuardian.Style)).enumValueIndex = (int)style;
        }

        private static GameObject Prepare(string path, GuardianStyle style)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                var basis = AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.BasePath);
                var root = (GameObject)PrefabUtility.InstantiatePrefab(basis);
                try
                {
                    root.name = System.IO.Path.GetFileNameWithoutExtension(path);
                    var rig = root.GetComponent<HumanoidVisualRig>();
                    var archer = style == GuardianStyle.Archer;
                    var socket = Grip(rig.Animator, !archer);
                    if (archer) BuildArchery(root.transform, rig.Animator, socket);
                    else BuildArcane(root.transform, rig.Animator, socket);
                    var driver = root.GetComponent<HumanoidAnimationDriver>();
                    driver.Configure(rig, AttackProfile(root.name, driver.Profile, archer));
                    root.GetComponent<CharacterVisualModel>().ConfigureAnchor(socket);
                    prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { Object.DestroyImmediate(root); }
            }
            if (!CharacterVisualContract.CanUse(prefab, true, out var reason, true)
                || PrefabUtility.GetPrefabAssetType(prefab) != PrefabAssetType.Variant)
                throw new InvalidOperationException("P3_FAIL ranged variant " + style + " " + reason);
            return prefab;
        }

        private static Transform Grip(Animator animator, bool right)
        {
            var hand = TripoWarriorPipeline.HandFrame(animator, right, out var fingers, out var palm, out var thumb);
            return Socket(right ? "Staff_RightHandSocket" : "Bow_LeftHandSocket", hand,
                hand.position + fingers * .07f + palm * .025f, Quaternion.LookRotation(palm, thumb));
        }

        private static Transform Socket(string name, Transform bone, Vector3 point, Quaternion rotation)
        {
            var node = new GameObject(name).transform;
            node.SetParent(bone, false);
            node.SetPositionAndRotation(point, rotation);
            node.localScale = Vector3.one / bone.lossyScale.x;
            return node;
        }

        private static Material Shared(string name)
            => AssetDatabase.LoadAssetAtPath<Material>("Assets/07_Characters/Provisional/Materials/" + name + ".mat");

        private static void BuildArchery(Transform root, Animator animator, Transform hand)
        {
            var wood = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Skeleton_TarnishedIron.mat");
            var leather = Shared("Leather");
            var bow = new GameObject("RecurveBow").transform;
            bow.SetParent(hand, false);
            var points = new[]
            {
                new Vector3(0,-.48f,.075f), new Vector3(0,-.36f,-.02f), new Vector3(0,-.19f,-.075f), Vector3.zero,
                new Vector3(0,.19f,-.075f), new Vector3(0,.36f,-.02f), new Vector3(0,.48f,.075f)
            };
            for (var i = 1; i < points.Length; i++)
                Rod(bow, "BowLimb", points[i - 1], points[i], i is 1 or 6 ? .014f : .022f, leather);
            Rod(bow, "Bowstring", points[0], points[^1], .005f, Shared("Steel"));

            var chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            var quiver = Socket("Quiver_BackSocket", chest, chest.position - root.forward * .15f + root.right * .11f,
                root.rotation * Quaternion.Euler(0, 0, -21));
            Rod(quiver, "LeatherQuiver", Vector3.down * .22f, Vector3.up * .21f, .083f, leather);
            Rod(quiver, "QuiverRim", Vector3.up * .18f, Vector3.up * .22f, .093f, wood);
            for (var i = -1; i <= 1; i++)
            {
                var tip = new Vector3(i * .027f, .36f + .035f * i, 0);
                Rod(quiver, "ArrowShaft", tip - Vector3.up * .30f, tip, .007f, wood);
                Rod(quiver, "Fletching", tip - Vector3.up * .065f, tip, .02f, Shared("Sash"));
            }
            var band = Socket("LeatherBracer", animator.GetBoneTransform(HumanBodyBones.LeftLowerArm),
                Vector3.Lerp(animator.GetBoneTransform(HumanBodyBones.LeftLowerArm).position, hand.position, .45f),
                Quaternion.FromToRotation(Vector3.up, hand.position - animator.GetBoneTransform(HumanBodyBones.LeftLowerArm).position));
            Rod(band, "Bracer", Vector3.down * .06f, Vector3.up * .06f, .075f, leather);
        }

        private static void BuildArcane(Transform root, Animator animator, Transform hand)
        {
            var staff = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.StaffPath), hand);
            staff.name = "ArcaneStaff";
            staff.transform.localPosition = new Vector3(0, -.23f, 0);
            staff.transform.localScale = Vector3.one * .86f;

            var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            var wrap = Socket("TatteredVestment", hips, hips.position + root.forward * .13f, root.rotation);
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Root + "/Skeleton_TatteredVestment.asset");
            wrap.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            wrap.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Shared("MageCloth");
            var sigil = Shared("Steel");
            var diamond = new[] { new Vector3(0,-.05f,.097f), new Vector3(.045f,-.115f,.097f),
                new Vector3(0,-.18f,.097f), new Vector3(-.045f,-.115f,.097f) };
            for (var i = 0; i < diamond.Length; i++) Rod(wrap, "ArcaneSigil", diamond[i], diamond[(i + 1) % diamond.Length], .009f, sigil);
        }

        private static void LiftVestmentSigil()
        {
            var root = PrefabUtility.LoadPrefabContents(MagePath);
            try
            {
                var marks = root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "ArcaneSigil").ToArray();
                if (marks.Length != 4) throw new InvalidOperationException("P3_FAIL vestment sigil");
                if (marks.All(t => t.localPosition.z >= .096f)) return;
                foreach (var mark in marks)
                    mark.localPosition = new Vector3(mark.localPosition.x, mark.localPosition.y, .097f);
                if (PrefabUtility.SaveAsPrefabAsset(root, MagePath) == null)
                    throw new InvalidOperationException("P3_FAIL vestment sigil save");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        private static void RefreshVestment()
        {
            const string path = Root + "/Skeleton_TatteredVestment.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            var vertices = new[] { new Vector3(-.17f,.075f,-.06f), new Vector3(-.03f,.065f,.025f), new Vector3(.15f,.06f,-.045f),
                new Vector3(.19f,-.22f,.055f), new Vector3(.065f,-.27f,.086f), new Vector3(.022f,-.19f,.06f),
                new Vector3(-.08f,-.26f,.084f), new Vector3(-.18f,-.20f,.048f) };
            if (mesh != null && mesh.vertices.SequenceEqual(vertices)) return;
            var create = mesh == null;
            if (create) mesh = new Mesh { name = "Tattered vestment" };
            mesh.vertices = vertices;
            var front = new[] { 0, 7, 6, 0, 6, 1, 1, 6, 5, 1, 5, 2, 2, 5, 4, 2, 4, 3 };
            mesh.triangles = front.Concat(front.Reverse()).ToArray();
            mesh.normals = Enumerable.Repeat(Vector3.forward, mesh.vertexCount).ToArray();
            mesh.RecalculateBounds();
            if (create) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            AssetDatabase.SaveAssets();
        }

        private static void Rod(Transform parent, string name, Vector3 start, Vector3 end, float width, Material material)
        {
            var node = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            node.name = name;
            Object.DestroyImmediate(node.GetComponent<Collider>());
            var axis = end - start;
            node.transform.SetParent(parent, false);
            node.transform.localPosition = (start + end) / 2;
            node.transform.localRotation = Quaternion.FromToRotation(Vector3.up, axis);
            node.transform.localScale = new Vector3(width, axis.magnitude / 2, width);
            node.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static HumanoidAnimationProfile AttackProfile(string name, HumanoidAnimationProfile shared, bool archer)
        {
            var profilePath = Root + "/" + name + "_Animation.asset";
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(profilePath);
            if (profile != null) return profile;
            using var baker = new HumanoidPoseRig(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Skeleton_Base.fbx"));
            var attack = baker.Bake(Root + "/" + name + "_Attack.anim", .9f, false, archer ? (Func<float, Pose>)Shoot : Cast);
            var controller = new AnimatorOverrideController(shared.Controller);
            controller[shared.Attack] = attack;
            AssetDatabase.CreateAsset(controller, Root + "/" + name + ".overrideController");
            profile = Object.Instantiate(shared);
            profile.Controller = controller;
            profile.Attack = attack;
            AssetDatabase.CreateAsset(profile, profilePath);
            return profile;
        }

        private static Pose Shoot(float time)
        {
            var draw = WarriorAnimationAuthor.Guard().Set(Pose.HipsRot, 0, 25, 0).Set(Pose.Head, 0, -19, 0)
                .Set(Pose.LHand, -.05f, -.03f, .48f).Set(Pose.LPole, .55f, -.6f, -.5f)
                .Set(Pose.RHand, -.03f, .11f, .16f).Set(Pose.RPole, 1, .2f, -.7f);
            var loose = draw.Copy().Set(Pose.RHand, .12f, .09f, -.10f);
            return Pose.Timeline(time, (0, WarriorAnimationAuthor.Guard()), (.30f, draw), (.49f, draw),
                (.56f, loose), (1, WarriorAnimationAuthor.Guard()));
        }

        private static Pose Cast(float time)
        {
            var draw = WarriorAnimationAuthor.Guard().Set(Pose.HipsRot, 0, -8, 0)
                .Set(Pose.RHand, .26f, -.13f, .18f).Set(Pose.LHand, .02f, .08f, .23f);
            var cast = draw.Copy().Set(Pose.LHand, -.015f, -.025f, .49f)
                .Set(Pose.RHand, .19f, .01f, .31f).Set(Pose.Chest, 7, 8, 0);
            return Pose.Timeline(time, (0, WarriorAnimationAuthor.Guard()), (.28f, draw), (.46f, cast),
                (.62f, cast), (1, WarriorAnimationAuthor.Guard()));
        }
    }
}
