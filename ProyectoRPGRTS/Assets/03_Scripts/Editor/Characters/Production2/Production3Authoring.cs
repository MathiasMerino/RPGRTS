using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    public static class Production3Authoring
    {
        public const string Root = "Assets/LocalOnly/Tripo/Skeleton_Base";
        public const string BasePath = Root + "/Skeleton_Base.prefab";
        public const string WarriorPath = Root + "/Skeleton_Warrior.prefab";
        public const string StaffPath = TripoClassIntegration.Mage + "/Staff_Modular_Alternative.prefab";

        public static void IntegrateWarrior()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WarriorPath) ?? CreateWarrior();
            if (!CharacterVisualContract.CanUse(prefab, true, out var reason, true))
                throw new InvalidOperationException("P3_FAIL skeleton visual " + reason);

            CapturePoses(prefab, "P3_Skeleton_Warrior_Poses");
            var scene = EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            var dungeon = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<DungeonExpedition>(true)).Single();
            using var entry = new SerializedObject(dungeon);
            entry.FindProperty("firstGuardianVisual").objectReferenceValue = prefab;
            entry.FindProperty("firstGuardianTitle").stringValue = "Guardián óseo";
            if (entry.ApplyModifiedPropertiesWithoutUndo() && !EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("P3_FAIL scene save");

            Debug.Log("P3_READY " + WarriorPath + " → " + scene.path);
        }

        private static GameObject CreateWarrior()
        {
            var basis = AssetDatabase.LoadAssetAtPath<GameObject>(BasePath);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath);
            var sourceSword = source.GetComponent<CharacterVisualModel>().WeaponAnchor.GetChild(0);
            var sourceShield = source.GetComponentsInChildren<Transform>(true).Single(t => t.name == "RoundShield");
            var root = (GameObject)PrefabUtility.InstantiatePrefab(basis);
            try
            {
                root.name = "Skeleton_Warrior";
                var model = root.GetComponent<CharacterVisualModel>();
                var animator = root.GetComponent<HumanoidVisualRig>().Animator;
                var hand = TripoWarriorPipeline.HandFrame(animator, true, out var fingers, out var palm, out var thumb);
                var weapon = model.WeaponAnchor;
                weapon.SetPositionAndRotation(hand.position + fingers * .085f + palm * .03f, Quaternion.LookRotation(thumb, fingers));
                var sword = CopyGear(sourceSword, weapon, "RustySword", .92f);

                var left = TripoWarriorPipeline.HandFrame(animator, false, out _, out var leftPalm, out _);
                var arm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                var shieldSocket = new GameObject("Shield_LeftForearmSocket").transform;
                shieldSocket.SetParent(arm, false);
                shieldSocket.SetPositionAndRotation(Vector3.Lerp(arm.position, left.position, .7f) - leftPalm * .075f,
                    Quaternion.LookRotation((left.position - arm.position).normalized, -leftPalm));
                var shield = CopyGear(sourceShield, shieldSocket, "WeatheredShield", .88f);
                var iron = WeatheredIron(shield.GetComponentsInChildren<Renderer>().Single(r => r.name == "Rim").sharedMaterial);
                foreach (var renderer in shield.GetComponentsInChildren<Renderer>())
                    if (renderer.name == "Rim" || renderer.name == "Boss") renderer.sharedMaterial = iron;
                foreach (var renderer in sword.GetComponentsInChildren<Renderer>())
                    if (renderer.name == "Steel" || renderer.name == "Guard" || renderer.name == "Pommel") renderer.sharedMaterial = iron;
                AddArmour(root.transform, animator.GetBoneTransform(HumanBodyBones.Chest), iron);
                model.ConfigureBindings(new[] { new EquipmentVisualBinding { Slot = VisualEquipmentSlot.Weapon,
                    Source = EquipmentStateSource.Weapon, ItemId = "training-sword", Visual = sword } });

                var prefab = PrefabUtility.SaveAsPrefabAsset(root, WarriorPath);
                if (prefab == null || PrefabUtility.GetPrefabAssetType(prefab) != PrefabAssetType.Variant)
                    throw new InvalidOperationException("P3_FAIL skeleton variant save");
                return prefab;
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static GameObject CopyGear(Transform source, Transform socket, string name, float size)
        {
            var item = Object.Instantiate(source.gameObject, socket, false);
            item.name = name;
            var scale = source.parent.lossyScale.x / socket.lossyScale.x * size;
            item.transform.localPosition = source.localPosition * scale;
            item.transform.localScale = source.localScale * scale;
            return item;
        }

        private static Material WeatheredIron(Material source)
        {
            const string path = Root + "/Skeleton_TarnishedIron.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var material = new Material(source) { color = new Color(.33f, .22f, .14f) };
            material.SetFloat("_Metallic", .52f);
            material.SetFloat("_Smoothness", .2f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void AddArmour(Transform root, Transform chest, Material iron)
        {
            const string path = Root + "/Skeleton_SalvagedPlates.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh { name = "Salvaged rib plates" };
                var vertices = new List<Vector3>();
                var faces = new List<int>();
                for (var row = 0; row < 3; row++)
                {
                    var x = .144f - row * .016f;
                    var y = .071f - row * .063f;
                    var first = vertices.Count;
                    var plate = new[] { new Vector3(-x, y, -.029f), new Vector3(0, y + .013f, .022f),
                        new Vector3(x, y - .009f, -.022f), new Vector3(x * .82f, y - .063f, -.02f),
                        new Vector3(.012f, y - .053f, .026f), new Vector3(-x * .9f, y - .067f, -.025f) };
                    vertices.AddRange(plate);
                    vertices.AddRange(plate.Select(v => v - Vector3.forward * .014f));
                    foreach (var face in new[] { 0, 5, 4, 0, 4, 1, 1, 4, 3, 1, 3, 2, 6, 10, 11, 6, 7, 10, 7, 9, 10, 7, 8, 9 })
                        faces.Add(first + face);
                    for (var i = 0; i < 6; i++)
                    {
                        var next = (i + 1) % 6;
                        faces.AddRange(new[] { first + i, first + next, first + next + 6, first + i, first + next + 6, first + i + 6 });
                    }
                }
                mesh.SetVertices(vertices);
                mesh.SetTriangles(faces, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, path);
            }
            var armour = new GameObject("SalvagedRibArmour");
            armour.transform.SetParent(chest, false);
            armour.transform.SetPositionAndRotation(chest.position + root.forward * .124f + Vector3.up * .035f, root.rotation);
            armour.transform.localScale = Vector3.one / chest.lossyScale.x;
            armour.AddComponent<MeshFilter>().sharedMesh = mesh;
            armour.AddComponent<MeshRenderer>().sharedMaterial = iron;
        }

        private static void PrepareMageAlternative()
        {
            var path = TripoClassIntegration.Visual(TripoClassIntegration.Mage);
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var animator = root.GetComponentInChildren<Animator>(true);
                var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                var chest = animator.GetBoneTransform(HumanBodyBones.UpperChest) ?? animator.GetBoneTransform(HumanBodyBones.Chest);
                if (hand == null || chest == null) throw new InvalidOperationException("P3_FAIL mage socket bones");
                var sockets = root.GetComponentsInChildren<Transform>(true);
                var handSocket = sockets.Single(t => t.name.StartsWith("StaffSocket") || t.name == "Staff_RightHandSocket");
                if (handSocket.parent != hand || handSocket.childCount != 0) throw new InvalidOperationException("P3_FAIL preserve existing staff setup");
                var changed = handSocket.name != "Staff_RightHandSocket";
                handSocket.name = "Staff_RightHandSocket";
                if (!sockets.Any(t => t.name == "Staff_BackSocket"))
                {
                    var back = new GameObject("Staff_BackSocket").transform; back.SetParent(chest, false);
                    back.position = chest.position - root.transform.forward * .16f;
                    back.rotation = root.transform.rotation * Quaternion.Euler(0, 0, -30);
                    changed = true;
                }
                if (changed && PrefabUtility.SaveAsPrefabAsset(root, path) == null) throw new InvalidOperationException("P3_FAIL mage sockets save");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(StaffPath) != null) return;
            var fallback = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/02_Prefabs/Characters/E08/mage_Animated.prefab");
            var authored = fallback.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Staff_Identity_NoItem");
            var alternative = Object.Instantiate(authored.gameObject);
            try
            {
                alternative.name = "Staff_Modular_Alternative";
                alternative.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                alternative.transform.localScale = Vector3.one;
                if (PrefabUtility.SaveAsPrefabAsset(alternative, StaffPath) == null) throw new InvalidOperationException("P3_FAIL modular staff save");
            }
            finally { Object.DestroyImmediate(alternative); }
        }

        public static void PrepareBase()
        {
            AssetDatabase.Refresh();
            var prefab = TripoClassIntegration.Prepare(Root, BasePath);
            PrepareMageAlternative();
            CapturePoses(prefab, "P3_Skeleton_Base_Poses");
        }

        internal static void CapturePoses(GameObject prefab, string filename)
        {
            using var studio = new P2Studio();
            var images = new List<Texture2D>();
            foreach (var motion in new[] { CharacterMotion.Idle, CharacterMotion.Walk, CharacterMotion.Attack, CharacterMotion.Hit, CharacterMotion.Defeat })
            {
                var node = Object.Instantiate(prefab);
                try
                {
                    var driver = node.GetComponent<HumanoidAnimationDriver>();
                    var animator = driver.Rig.Animator;
                    animator.runtimeAnimatorController = driver.Profile.Controller;
                    animator.enabled = true; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    foreach (var skin in node.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen = true;
                    animator.Rebind(); animator.Update(.12f);
                    if (motion == CharacterMotion.Walk) { animator.SetInteger("Locomotion", 1); animator.SetFloat("Speed", 1.4f); }
                    if (motion == CharacterMotion.Attack || motion == CharacterMotion.Hit) animator.SetTrigger(motion.ToString());
                    if (motion == CharacterMotion.Defeat) animator.SetBool("Defeated", true);
                    for (var i = 0; i < 12; i++) animator.Update(1f / 30);
                    Debug.Log("P3_RIG " + motion + " " + string.Join(",", animator.GetCurrentAnimatorClipInfo(0).Select(c => c.clip.name)));
                    images.Add(studio.Shot(new Vector3(0, .88f, 0), 25, 10, 4.6f, 420, 560));
                }
                finally { Object.DestroyImmediate(node); }
            }
            P2Studio.SaveSheet(filename, images, 5);
        }
    }
}
