using System;
using System.Linq;
using Aethernia.Editor.Characters;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    // PRODUCTION 2.0. Las pruebas del modelo privado se omiten cuando Assets/LocalOnly no esta presente.
    public class Production2Tests
    {
        private static readonly string[] Clips = { "Idle", "IdleCombat", "Walk", "Run", "TurnLeft", "TurnRight", "Attack", "Block", "Hit", "Defeat" };
        private static GameObject PrivateWarrior()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath);
            if (prefab == null) Assert.Ignore("Modelo privado del guerrero ausente en esta copia.");
            return prefab;
        }

        [Test] public void WarriorClipsAreHumanoidAndLoopWhereExpected()
        {
            foreach (var name in Clips)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorAnimationAuthor.Animations + "/Warrior_" + name + ".anim");
                Assert.NotNull(clip, name); Assert.IsTrue(clip.humanMotion, name + " humanoid"); Assert.IsFalse(clip.empty, name); Assert.Greater(clip.length, .4f, name);
                var loops = name == "Idle" || name == "IdleCombat" || name == "Walk" || name == "Run" || name == "Block";
                Assert.AreEqual(loops, clip.isLooping, name + " loop flag");
                Assert.GreaterOrEqual(AnimationUtility.GetCurveBindings(clip).Length, 95 + 7, name + " muscle and root curves");
            }
        }

        [Test] public void LoopingClipsCloseWithoutPop()
        {
            foreach (var name in new[] { "Idle", "IdleCombat", "Walk", "Run", "Block" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorAnimationAuthor.Animations + "/Warrior_" + name + ".anim");
                foreach (var binding in AnimationUtility.GetCurveBindings(clip))
                { var curve = AnimationUtility.GetEditorCurve(clip, binding); Assert.AreEqual(curve.Evaluate(0), curve.Evaluate(clip.length), .002f, name + " " + binding.propertyName); }
            }
        }

        [Test] public void LocomotionStaysInPlace()
        {
            // El agente mueve al actor: la raiz no debe desplazarse en el plano.
            foreach (var name in new[] { "Walk", "Run" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorAnimationAuthor.Animations + "/Warrior_" + name + ".anim");
                foreach (var axis in new[] { "RootT.x", "RootT.z" })
                {
                    var curve = AnimationUtility.GetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), axis));
                    Assert.Less(curve.keys.Max(k => k.value) - curve.keys.Min(k => k.value), .12f, name + " " + axis);
                }
            }
        }

        [Test] public void ProfileAndControllerSatisfyTheVisualContract()
        {
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(WarriorAnimationAuthor.ProfilePath); Assert.NotNull(profile);
            foreach (CharacterMotion motion in Enum.GetValues(typeof(CharacterMotion))) Assert.IsTrue(profile.HasClip(motion), motion.ToString());
            Assert.IsFalse(profile.AllowGenericClips);
            var controller = (AnimatorController)profile.Controller; var names = controller.parameters.Select(p => p.name).ToArray();
            foreach (var parameter in new[] { "Speed", "Locomotion", "GaitRate", "Combat", "Defending", "Defeated", "Attack", "Hit" }) CollectionAssert.Contains(names, parameter);
            var states = controller.layers[0].stateMachine.states.Select(s => s.state.name).ToArray();
            foreach (var state in new[] { "Locomotion", "IdleCombat", "Attack", "Hit", "Defend", "Defeat" }) CollectionAssert.Contains(states, state);
            Assert.IsInstanceOf<BlendTree>(controller.layers[0].stateMachine.defaultState.motion);
        }

        [Test] public void PrivateWarriorPrefabHonoursContractSocketsAndEquipment()
        {
            var prefab = PrivateWarrior();
            Assert.IsTrue(CharacterVisualContract.CanUse(prefab, true, out var reason, true), reason);
            foreach (var socket in new[] { "Socket_RightHand", "Socket_LeftHand", "Socket_Back", "Socket_Hip", "Socket_Head" })
                Assert.IsTrue(prefab.GetComponentsInChildren<Transform>(true).Any(t => t.name == socket), socket);
            var model = prefab.GetComponent<CharacterVisualModel>(); Assert.NotNull(model.WeaponAnchor);
            var instance = Object.Instantiate(prefab);
            try
            {
                var visual = instance.GetComponent<CharacterVisualModel>();
                visual.ApplyEquipment(new PrototypeState { ClassId = "warrior", Health = 1, Weapon = "training-sword" }); Assert.IsTrue(visual.SwordVisible, "sword follows inventory");
                visual.ApplyEquipment(new PrototypeState { ClassId = "warrior", Health = 1, Weapon = "" }); Assert.IsFalse(visual.SwordVisible, "sword hides when unequipped");
                var animator = instance.GetComponentInChildren<Animator>(true); Assert.IsTrue(animator.avatar.isHuman && animator.avatar.isValid); Assert.IsFalse(animator.applyRootMotion);
                var bounds = TripoWarriorPipeline.WorldBounds(instance); Assert.That(bounds.size.y, Is.InRange(1.7f, 1.9f)); Assert.That(bounds.min.y, Is.InRange(-.05f, .05f));
            }
            finally { Object.DestroyImmediate(instance); }
        }

        [Test] public void PrivateWarriorAnimatorFollowsGameplayParameters() => VerifyAnimator(PrivateWarrior());

        [TestCase("monk", TripoClassIntegration.Monk)]
        [TestCase("mage", TripoClassIntegration.Mage)]
        public void TripoCandidateRetargetsExistingAnimatorAndKeepsLocalMaterials(string role, string root)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TripoClassIntegration.Visual(root));
            Assert.NotNull(prefab);
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(Production2Builder.CatalogPath);
            Assert.That(catalog.Find(role), Is.SameAs(prefab));
            Assert.IsFalse(catalog.FindEntry(role).IsProvisional);
            var animator = prefab.GetComponentInChildren<Animator>(true);
            Assert.IsTrue(animator.avatar.isValid && animator.avatar.isHuman);
            Assert.IsFalse(animator.applyRootMotion);
            var skin = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
            Assert.That(skin.bones.Length, Is.GreaterThan(30));
            Assert.That(skin.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
            Assert.That(AssetDatabase.GetAssetPath(skin.sharedMaterial.GetTexture("_BaseMap")), Is.EqualTo(root + "/Textures/BaseColor.jpg"));
            Assert.NotNull(skin.sharedMaterial.GetTexture("_BumpMap"));
            Assert.NotNull(skin.sharedMaterial.GetTexture("_MetallicGlossMap"));
            var sockets = prefab.GetComponentsInChildren<Transform>(true);
            var staff = sockets.Single(t => role == "mage" ? t.name == "Staff_RightHandSocket" : t.name.StartsWith("StaffSocket"));
            Assert.That(staff.childCount, Is.Zero);
            Assert.That(staff.parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.RightHand)));
            if (role == "mage")
            {
                var back = sockets.Single(t => t.name == "Staff_BackSocket");
                Assert.That(back.childCount, Is.Zero);
                Assert.That(back.parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.UpperChest) ?? animator.GetBoneTransform(HumanBodyBones.Chest)));
                var alternative = AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.StaffPath);
                Assert.NotNull(alternative);
                Assert.NotNull(alternative.GetComponentInChildren<MeshRenderer>(true));
            }
            Assert.That(sockets.Single(t => t.name == "GrimoireSocket").childCount, Is.EqualTo(0));
            Assert.That(prefab.GetComponentsInChildren<Collider>(true), Is.Empty);
            VerifyAnimator(prefab);
        }

        [Test] public void SkeletonWarriorDerivesFromOneHumanoidBodyAndReusesClips()
        {
            var basis = AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.BasePath);
            var warrior = AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.WarriorPath);
            Assert.NotNull(basis);
            Assert.NotNull(warrior);
            Assert.That(PrefabUtility.GetPrefabAssetType(warrior), Is.EqualTo(PrefabAssetType.Variant));
            Assert.IsTrue(CharacterVisualContract.CanUse(warrior, true, out var reason, true), reason);
            var body = basis.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var skin = warrior.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
            Assert.That(skin.sharedMesh, Is.SameAs(body.sharedMesh));
            Assert.That(skin.sharedMaterial, Is.SameAs(body.sharedMaterial));
            Assert.That(skin.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
            Assert.NotNull(skin.sharedMaterial.GetTexture("_BumpMap"));
            var rig = warrior.GetComponent<HumanoidVisualRig>();
            Assert.That(rig.Animator.avatar, Is.SameAs(basis.GetComponent<HumanoidVisualRig>().Animator.avatar));
            Assert.IsFalse(rig.Animator.applyRootMotion);
            var model = warrior.GetComponent<CharacterVisualModel>();
            Assert.That(model.WeaponAnchor.parent, Is.SameAs(rig.Animator.GetBoneTransform(HumanBodyBones.RightHand)));
            Assert.That(model.WeaponAnchor.GetChild(0).name, Is.EqualTo("RustySword"));
            Assert.That(model.WeaponAnchor.childCount, Is.EqualTo(1));
            var shield = warrior.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Shield_LeftForearmSocket");
            Assert.That(shield.parent, Is.SameAs(rig.Animator.GetBoneTransform(HumanBodyBones.LeftLowerArm)));
            Assert.That(shield.GetChild(0).name, Is.EqualTo("WeatheredShield"));
            Assert.That(shield.childCount, Is.EqualTo(1));
            Assert.That(warrior.GetComponentsInChildren<MeshFilter>(true).Single(m => m.name == "SalvagedRibArmour").sharedMesh.vertexCount, Is.EqualTo(36));
            VerifyAnimator(warrior);
        }

        [TestCase(Production3RangedAuthoring.ArcherPath, "RecurveBow", "Quiver_BackSocket")]
        [TestCase(Production3RangedAuthoring.MagePath, "ArcaneStaff", "TatteredVestment")]
        public void RangedSkeletonUsesOneBodyAndItsOwnAttack(string path, string weapon, string extra)
        {
            var basis = AssetDatabase.LoadAssetAtPath<GameObject>(Production3Authoring.BasePath);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.NotNull(prefab);
            Assert.That(PrefabUtility.GetPrefabAssetType(prefab), Is.EqualTo(PrefabAssetType.Variant));
            Assert.IsTrue(CharacterVisualContract.CanUse(prefab, true, out var reason, true), reason);
            var skin = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
            Assert.That(skin.sharedMesh, Is.SameAs(basis.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMesh));
            var profile = prefab.GetComponent<HumanoidAnimationDriver>().Profile;
            Assert.That(profile.Walk, Is.SameAs(basis.GetComponent<HumanoidAnimationDriver>().Profile.Walk));
            Assert.That(profile.Attack.name, Is.EqualTo(prefab.name + "_Attack"));
            Assert.IsTrue(profile.Attack.humanMotion);
            var sockets = prefab.GetComponentsInChildren<Transform>(true);
            Assert.That(sockets.Count(t => t.name == weapon), Is.EqualTo(1));
            Assert.That(sockets.Count(t => t.name == extra), Is.EqualTo(1));
            VerifyAnimator(prefab);
        }

        [Test] public void ArcaneSplashSharesTheCastAndDoesReducedDamage()
        {
            TacticalCombatant Member(string id, bool hero, bool hostile)
            {
                var hp = 18;
                return new TacticalCombatant { Id = id, Hero = hero, Hostile = hostile,
                    Profile = new ClassProfile("warrior", id, 18, 6, 6, 2.5f),
                    ReadHealth = () => hp, WriteHealth = value => hp = value };
            }
            var hero = Member("hero", true, false);
            var ally = Member("ally", false, false);
            var mage = Member("mage", false, true);
            mage.GuardianStyle = GuardianStyle.Arcane;
            var combat = new GroupTurnSequence(new[] { hero, ally, mage }, 42);
            while (combat.Current != mage) Assert.IsTrue(combat.EndTurn());
            Assert.IsFalse(combat.GuardianSplash(ally));
            Assert.IsTrue(combat.Attack(hero, 4, true, 100));
            var mainDamage = combat.LastResolution.Damage;
            Assert.IsTrue(combat.GuardianSplash(ally));
            Assert.IsFalse(combat.GuardianSplash(ally), "one secondary impact per cast");
            Assert.That(combat.LastResolution.Damage, Is.EqualTo(mainDamage / 2));
            Assert.That(hero.Health, Is.EqualTo(18 - mainDamage));
            Assert.That(ally.Health, Is.EqualTo(18 - combat.LastResolution.Damage));
            Assert.IsFalse(combat.ActionAvailable);
        }

        private static void VerifyAnimator(GameObject prefab)
        {
            var instance = Object.Instantiate(prefab);
            try
            {
                var animator = instance.GetComponentInChildren<Animator>(true); var profile = instance.GetComponent<HumanoidAnimationDriver>().Profile;
                animator.runtimeAnimatorController = profile.Controller; animator.enabled = true; animator.Rebind();
                void Advance(float seconds) { for (var t = 0f; t < seconds; t += 1 / 30f) animator.Update(1 / 30f); }
                bool In(string state) => animator.GetCurrentAnimatorStateInfo(0).IsName(state);
                Advance(.2f); Assert.IsTrue(In("Locomotion"), "starts in locomotion");
                bool Plays(AnimationClip clip) => animator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip == clip && c.weight > .15f);
                Assert.IsTrue(Plays(profile.Idle), "idle clip");
                animator.SetInteger("Locomotion", 1); animator.SetFloat("Speed", 1.4f); Advance(.35f);
                Assert.IsTrue(Plays(profile.Walk), "walk clip");
                animator.SetInteger("Locomotion", 2); animator.SetFloat("Speed", 3.5f); Advance(.35f);
                Assert.IsTrue(Plays(profile.Run), "run clip");
                animator.SetInteger("Locomotion", 0); animator.SetFloat("Speed", 0); Advance(.35f);
                animator.SetBool("Combat", true); Advance(.6f); Assert.IsTrue(In("IdleCombat"), "combat stance");
                animator.SetTrigger("Attack"); Advance(.3f); Assert.IsTrue(In("Attack"), "attack plays"); Advance(1.2f); Assert.IsTrue(In("IdleCombat"), "returns to guard");
                animator.SetBool("Defending", true); Advance(.4f); Assert.IsTrue(In("Defend"), "block"); animator.SetBool("Defending", false); Advance(.4f); Assert.IsTrue(In("IdleCombat"));
                animator.SetTrigger("Hit"); Advance(.2f); Assert.IsTrue(In("Hit"), "hit reaction"); Advance(.9f);
                animator.SetFloat("Speed", 3.2f); Advance(.5f); Assert.IsTrue(In("Locomotion"), "moving leaves the stance");
                animator.SetFloat("Speed", 0); animator.SetBool("Defeated", true); Advance(.4f); Assert.IsTrue(In("Defeat"), "defeat");
                animator.SetTrigger("Attack"); Advance(.3f); Assert.IsTrue(In("Defeat"), "no attack while defeated");
            }
            finally { Object.DestroyImmediate(instance); }
        }

        [Test] public void CatalogFallsBackToAnExistingWarrior()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(Production2Builder.CatalogPath); Assert.NotNull(catalog);
            foreach (var id in new[] { "warrior", "mage", "monk" }) { var prefab = catalog.Find(id); Assert.NotNull(prefab, id); Assert.IsTrue(CharacterVisualContract.CanUse(prefab, false, out var reason), id + ": " + reason); }
            var entry = catalog.FindEntry("warrior"); Assert.NotNull(entry.HumanoidPrefab, "published fallback stays assigned");
            Assert.IsFalse(AssetDatabase.GetAssetPath(entry.HumanoidPrefab).Contains("LocalOnly"));
        }

        [Test] public void TypographyUsesSpanishGlyphsAndMatchingAtlases()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath, OpenSceneMode.Single);
            var profile = AssetDatabase.LoadAssetAtPath<TypographyProfile>(Production2TypographyAuthoring.ProfilePath);
            Assert.NotNull(profile);
            foreach (var font in new[] { profile.Body, profile.Strong, profile.Italic, profile.Heading, profile.Title })
            {
                Assert.NotNull(font);
                Assert.That(font.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static), font.name);
                foreach (var character in "ÁÉÍÓÚÜÑáéíóúüñ¿¡")
                    Assert.IsTrue(font.HasCharacter(character), font.name + " " + character);
            }
            Assert.That(profile.Body.faceInfo.familyName, Does.Contain("Source Sans 3"));
            Assert.That(profile.Title.faceInfo.familyName, Does.Contain("Cinzel"));
            foreach (var (font, material) in new[] { (profile.Body, profile.HudMaterial), (profile.Body, profile.DialogueMaterial),
                         (profile.Strong, profile.ButtonMaterial), (profile.Strong, profile.NoticeMaterial),
                         (profile.Strong, profile.DamageMaterial), (profile.Heading, profile.HeadingMaterial),
                         (profile.Title, profile.TitleMaterial) })
            {
                Assert.NotNull(material);
                Assert.That(material.mainTexture, Is.SameAs(font.atlasTexture), material.name);
            }
            var front = Object.FindAnyObjectByType<DemoFrontEnd>(FindObjectsInactive.Include);
            Assert.That(front.Typography, Is.SameAs(profile));
            Assert.That(front.Font, Is.SameAs(profile.Body));
            Assert.IsFalse(Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(c => c.pixelPerfect));
            var adapters = Object.FindObjectsByType<LegacySdfPresenter>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.That(adapters.Length, Is.EqualTo(61));
            Assert.IsTrue(adapters.All(a => a.Source != null && a.Target != null
                && new[] { profile.Body, profile.Strong, profile.Heading }.Contains(a.Target.font)));
        }

        [Test] public void AudioLibraryIsCompleteAndRouted()
        {
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(Production2Builder.LibraryPath); Assert.NotNull(library);
            foreach (var clip in new[] { library.MainMenu, library.Exploration, library.Village, library.Dungeon, library.RpgCombat, library.RtsCombat, library.Tavern, library.Mystery, library.Victory, library.Defeat,
                         library.AmbienceVillage, library.AmbienceForest, library.AmbienceDungeon, library.AmbienceFire, library.Door, library.Anvil, library.Order, library.Notify, library.Build, library.UnitMove })
                Assert.NotNull(clip);
            Assert.AreEqual(4, library.Steps.Length); Assert.IsTrue(library.Steps.All(s => s != null));
            Assert.Greater(library.Village.length, 45f); Assert.Greater(library.RpgCombat.length, 30f);
            Assert.NotNull(library.Mixer); foreach (var group in new[] { library.MusicGroup, library.AmbienceGroup, library.SfxGroup, library.UiGroup }) Assert.NotNull(group);
            CollectionAssert.AreEquivalent(new[] { "Master", "Music", "Ambience", "SFX", "UI" }, library.Mixer.FindMatchingGroups("").Select(g => g.name).ToArray());
            foreach (var clip in new[] { library.MainMenu, library.Exploration, library.Village, library.Dungeon,
                         library.RpgCombat, library.RtsCombat, library.Tavern, library.Mystery, library.Victory, library.Defeat })
            {
                Assert.That(clip.loadType, Is.EqualTo(AudioClipLoadType.CompressedInMemory), clip.name);
                Assert.IsFalse(clip.loadInBackground, clip.name);
                if (clip != library.Victory && clip != library.Defeat)
                    Assert.IsTrue(clip.preloadAudioData, clip.name);
            }
        }

        [Test] public void AudioZoneUsesHorizontalDistance()
        {
            var zone = new AudioZone { Center = new Vector3(10, 0, 0), Radius = 5 };
            Assert.IsTrue(zone.Contains(new Vector3(13, 40, 3))); Assert.IsFalse(zone.Contains(new Vector3(16, 0, 0)));
        }

        [Test] public void MainSceneMenuOpensTheFirstWindowsScene()
        {
            // The current playable Windows profile supersedes the archived Production2 profile.
            var profile = BuildProfile.GetActiveBuildProfile();
            Assert.NotNull(profile, "An active Windows profile is required");
            Assert.That(EditorUserBuildSettings.activeBuildTarget, Is.EqualTo(BuildTarget.StandaloneWindows64));
            Assert.IsTrue(profile.overrideGlobalScenes);
            var enabledScenes = profile.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            Assert.That(enabledScenes, Is.Not.Empty);
            Assert.That(enabledScenes[0], Is.EqualTo(Chapter01Flow.ScenePath));
            Assert.That(enabledScenes, Does.Contain("Assets/01_Scenes/01_GAMEPLAY/Aethernia_Player_Settlement_01.unity"));
            foreach (var entry in profile.scenes)
                Assert.NotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path), entry.path);

            EditorSceneManager.OpenScene("Assets/01_Scenes/02_SUPPORT/SampleScene.unity", OpenSceneMode.Single);
            Assert.IsTrue(EditorApplication.ExecuteMenuItem("Tools/Aethernia/Open Main Scene"));
            var scene = SceneManager.GetActiveScene();
            Assert.That(scene.path, Is.EqualTo(Chapter01Flow.ScenePath));
            Assert.That(SceneManager.sceneCount, Is.EqualTo(1));
            var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);
            Assert.That(Selection.activeObject, Is.SameAs(asset));
            Assert.That(AssetDatabase.GetLabels(asset), Does.Contain("MAIN_SCENE"));
            Assert.NotNull(Object.FindAnyObjectByType<DemoFlow>(FindObjectsInactive.Include));
            Assert.NotNull(Object.FindAnyObjectByType<PlayerCommands>(FindObjectsInactive.Include));
            Assert.NotNull(Object.FindAnyObjectByType<IsometricCameraRig>(FindObjectsInactive.Include));
            EnvironmentValidationTests.AssertSceneReferences(scene);
        }

        [Test] public void SceneHasOneAudioDirectorAndAVisualOnlyVillagePass()
        {
            var scene = EditorSceneManager.OpenScene(Production2Builder.ScenePath, OpenSceneMode.Single);
            var directors = Object.FindObjectsByType<AudioDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None); Assert.AreEqual(1, directors.Length, "single music authority");
            Assert.NotNull(directors[0].Library); Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length, "one listener");
            var serialized = new SerializedObject(directors[0]); Assert.NotNull(serialized.FindProperty("flow").objectReferenceValue); Assert.AreEqual(2, serialized.FindProperty("zones").arraySize);
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(Production2Builder.CatalogPath);
            foreach (var presenter in Object.FindObjectsByType<CharacterVisualPresenter>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Assert.AreSame(catalog, presenter.Catalog);
            var village = scene.GetRootGameObjects().Single(r => r.name == Production2VillageArt.RootName);
            Assert.AreEqual(0, village.GetComponentsInChildren<Collider>(true).Count(c => c.enabled), "no new physics");
            Assert.AreEqual(0, village.GetComponentsInChildren<MonoBehaviour>(true).Count(b => b != null && b.enabled && !(b is AmbientEmitter) && b.GetType().Namespace == "Aethernia"), "no gameplay scripts");
            Assert.Greater(village.GetComponentsInChildren<Renderer>(true).Length, 600); Assert.LessOrEqual(village.GetComponentsInChildren<Light>(true).Count(l => l.enabled), 4);
            // Placement is conditional on real clearings. Validate authored blockers, not five attempted placements.
            var blockers = village.GetComponentsInChildren<NavMeshObstacle>(true).Where(o => o.enabled && o.carving).ToArray();
            Assert.That(blockers.Length, Is.InRange(0, 5), "only placed walkable landmarks may carve");
            Assert.IsFalse(village.GetComponentsInChildren<NavMeshObstacle>(true).Single(o => o.name.StartsWith("Fogata")).enabled, "construction fire retained inactive");
            foreach (var blocker in blockers)
            {
                Assert.IsTrue(blocker.gameObject.activeInHierarchy && blocker.carveOnlyStationary, blocker.name);
                Assert.AreEqual(NavMeshObstacleShape.Box, blocker.shape, blocker.name);
                Assert.Greater(blocker.size.x * blocker.size.z, 1, blocker.name + " useful footprint");
            }
            Assert.AreEqual(2, village.GetComponentsInChildren<AmbientEmitter>(true).Count(e => e.Clip != null) >= 2 ? 2 : 0, "fire emitters");
        }
    }
}
