using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aethernia.Editor.Characters;
using Aethernia.Editor.Environment;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Aethernia.Tests.Editor
{
    // Integration against the authored scene. All saves/evidence are isolated outside Assets.
    public sealed class Production2IntegrationTests
    {
        private DemoFlow flow;
        private readonly List<string> combatAudioFailures = new List<string>();
        private string output;
        private IEnumerator Initialize()
        {
            yield return null; yield return null;
            Assert.IsTrue(Application.isPlaying, "integration runs in Play Mode");
            flow = Object.FindAnyObjectByType<DemoFlow>();
            Assert.NotNull(flow);
            output = "Logs/PRODUCTION2/Integration/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6) + "/";
            Directory.CreateDirectory(output);
            flow.SlotPath = output + "save.json";
            flow.Director.SavePathOverride = flow.SlotPath;
        }
        private void Begin(string cls = "warrior")
        {
            Assert.IsTrue(flow.StartNew("Prueba local", cls, "human"));
            flow.CompleteIntro();
        }
        private static GameObject Village() => GameObject.Find(Production2VillageArt.RootName);

        [Test] public void PrivateFbxMaterialsAndRigAreImportedForUrp()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath);
            if (prefab == null) Assert.Ignore("Private source absent in this copy.");
            var importer = (ModelImporter)AssetImporter.GetAtPath(TripoWarriorPipeline.FbxPath);
            Assert.That(importer.animationType, Is.EqualTo(ModelImporterAnimationType.Human));
            Assert.IsFalse(importer.isReadable);
            var skins = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.That(skins.Length, Is.GreaterThan(0));
            foreach (var skin in skins)
            {
                Assert.NotNull(skin.sharedMesh); Assert.NotNull(skin.rootBone);
                Assert.That(skin.bones.Length, Is.GreaterThan(15));
                Assert.IsTrue(skin.bones.All(b => b != null));
                foreach (var mat in skin.sharedMaterials)
                {
                    Assert.NotNull(mat); Assert.That(mat.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
                    foreach (var slot in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap" }) Assert.NotNull(mat.GetTexture(slot), slot);
                }
            }
        }

        [Test] public void PrivateFbxCandidateSupportsHandAndHipEquipmentWithoutActivation()
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.FbxPath);
            if (fbx == null) Assert.Ignore("Private source absent in this copy.");
            var material = AssetDatabase.LoadAssetAtPath<Material>(TripoWarriorPipeline.MaterialPath);
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(WarriorAnimationAuthor.ProfilePath);
            Assert.NotNull(material); Assert.NotNull(profile);
            Assert.That(HumanoidImportPipeline.AuditCandidate(fbx, material), Is.Empty);
            var directory = HumanoidImportPipeline.CandidateDirectory(fbx);
            Assert.That(directory, Is.EqualTo(TripoWarriorPipeline.Root));
            Assert.Throws<InvalidOperationException>(() => HumanoidImportPipeline.CreateCandidate(fbx, profile, material, HumanoidPipelineBuilder.Prefabs + "/__QA_Private.prefab"));
            var path = AssetDatabase.GenerateUniqueAssetPath(directory + "/__QA_Humanoid.prefab");
            GameObject instance = null;
            try
            {
                var prefab = HumanoidImportPipeline.CreateCandidate(fbx, profile, material, path);
                Assert.NotNull(prefab);
                instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                var driver = instance.GetComponent<HumanoidAnimationDriver>();
                var animator = driver.Rig.Animator;
                var sockets = instance.GetComponentsInChildren<Transform>(true);
                Transform Socket(string name) => sockets.Single(t => t.name.StartsWith(name, StringComparison.Ordinal));
                Assert.That(driver.Profile, Is.SameAs(profile));
                Assert.That(instance.GetComponent<CharacterVisualModel>().WeaponAnchor.parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.RightHand)));
                Assert.That(Socket("StaffSocket").parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.RightHand)));
                Assert.That(Socket("GrimoireSocket").parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.LeftHand)));
                Assert.That(Socket("AccessorySocket").parent, Is.SameAs(animator.GetBoneTransform(HumanBodyBones.Hips)));
                Assert.That(HumanoidImportPipeline.Audit(instance), Is.Empty);
                var catalog = AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>(Production2Builder.CatalogPath);
                Assert.That(AssetDatabase.GetAssetPath(catalog.Find("warrior")), Is.EqualTo(TripoWarriorPipeline.PrefabPath));
            }
            finally
            {
                if (instance != null) Object.DestroyImmediate(instance);
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            }
        }

        [UnityTest] public IEnumerator CampfireClearingAndQuestPathsRemainComplete()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin(); yield return UxExperienceRoute.Wait(1);
            var village = Village(); Assert.NotNull(village);
            var blockers = village.GetComponentsInChildren<NavMeshObstacle>().Where(o => o.enabled && o.carving).ToArray();
            var retired = village.GetComponentsInChildren<NavMeshObstacle>(true).Single(o => o.name.StartsWith("Fogata"));
            Assert.IsFalse(retired.enabled, "decorative fire must not carve the construction area");
            var formerFootprint = retired.transform.position;
            formerFootprint.y = flow.Director.Hero.transform.position.y;
            Assert.IsTrue(NavMesh.SamplePosition(formerFootprint, out _, .14f, NavMesh.AllAreas), "old fire no longer cuts a hole in the construction area");
            var fires = village.GetComponentsInChildren<AmbientEmitter>(true).Where(e => e.name.StartsWith("P2_Fogata")).ToArray();
            Assert.That(fires.Length, Is.EqualTo(2), "preserve both authored instances");
            var retained = fires.Single(e => e.gameObject.activeInHierarchy);
            var retainedFootprint = retained.transform.position; retainedFootprint.y = formerFootprint.y;
            Assert.IsFalse(NavMesh.SamplePosition(retainedFootprint, out _, .2f, NavMesh.AllAreas), "remaining decorative fire is off the walkable surface");
            var ground = retained.transform.Find("Suelo de la fogata");
            Assert.IsTrue(ground != null && ground.GetComponent<MeshRenderer>().sharedMaterial.shader.name == "Universal Render Pipeline/Lit");
            foreach (var blocker in blockers)
            {
                var centre = blocker.transform.TransformPoint(blocker.center); centre.y = flow.Director.Hero.transform.position.y;
                Assert.IsFalse(NavMesh.SamplePosition(centre, out _, .08f, NavMesh.AllAreas), blocker.name + " must actually remove walkable ground");
            }
            var cargo = Object.FindAnyObjectByType<LostCargoController>();
            var points = new[] { cargo.Npc.transform.position, cargo.Cargo.transform.position, flow.Patrol.transform.position }
                .Select(p => p + Vector3.back * 1.1f).Concat(flow.GetComponent<WorldExploration>().RoutePoints.Take(5).Select(p => p.position));
            foreach (var point in points)
            {
                Assert.IsTrue(NavMesh.SamplePosition(point, out var hit, .6f, NavMesh.AllAreas), "target " + point);
                var path = new NavMeshPath();
                Assert.IsTrue(flow.Director.Hero.Agent.CalculatePath(hit.position, path), "path " + point);
                Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete), "route " + point);
            }
            yield return DemoCapture.Save(output + "Village.png", 1280, 720);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator FireAmbienceFollowsDirectorVolumeAndMixer()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin(); yield return UxExperienceRoute.Wait(.3f);
            var audio = AudioDirector.Instance; Assert.NotNull(audio);
            var emitters = Village().GetComponentsInChildren<AmbientEmitter>();
            Assert.That(emitters.Length, Is.GreaterThanOrEqualTo(2));
            foreach (var emitter in emitters)
                Assert.That(emitter.GetComponent<AudioSource>().outputAudioMixerGroup, Is.SameAs(audio.Library.AmbienceGroup));
            audio.SetGains(.7f, 0, .85f); yield return null; yield return null;
            foreach (var emitter in emitters) Assert.That(emitter.GetComponent<AudioSource>().volume, Is.EqualTo(0).Within(.001f), emitter.name + " respects ambience mute");
            audio.SetGains(.7f, .4f, .85f); yield return null; yield return null;
            foreach (var emitter in emitters) Assert.That(emitter.GetComponent<AudioSource>().volume, Is.EqualTo(emitter.Volume * .4f).Within(.001f));
        }

        [UnityTest, Timeout(240000)] public IEnumerator ThreeTripoClassesUsePreviewGameplayCombatAndContinue()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var until = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(until));
                yield return null;
            }
            yield return Initialize();
            yield return ExerciseTripoClasses();
        }

        private IEnumerator ExerciseTripoClasses()
        {
            foreach (var id in new[] { "warrior", "monk", "mage" })
            {
                var expected = id == "warrior" ? "WarriorHuman_Visual" : id == "monk" ? "MonkHuman_Visual" : "MageHuman_Visual";
                Assert.That(flow.Front.Screen, Is.EqualTo(DemoScreen.Main));
                flow.Front.Controls["new"].onClick.Invoke();
                flow.Front.Controls["race-human"].onClick.Invoke();
                flow.Front.Controls["class-" + id].onClick.Invoke();
                yield return null; yield return null;
                var preview = flow.Front.GetComponentsInChildren<RuntimeClassPreview>().Single(p => p.IsShowing);
                Assert.That(preview.Model.name, Does.StartWith(expected));
                var initialYaw=preview.Model.transform.localRotation;
                var drag=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
                { button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,delta=new Vector2(80,0),scrollDelta=new Vector2(0,1) };
                preview.OnDrag(drag);preview.OnScroll(drag);
                yield return UxExperienceRoute.Wait(.35f);
                Assert.That(Quaternion.Angle(initialYaw,preview.Model.transform.localRotation),Is.GreaterThan(30));
                Assert.That(flow.Front.GetComponentsInChildren<Image>().Any(i=>i.name=="Selected concept"),Is.False);
                yield return DemoCapture.Save(output + id + "-selection.png", 1280, 720);
                flow.SlotPath = output + id + ".json";
                flow.Director.SavePathOverride = flow.SlotPath;
                flow.Front.Controls["begin"].onClick.Invoke();
                Assert.That(flow.Front.Screen, Is.EqualTo(DemoScreen.Intro));
                flow.CompleteIntro();
                yield return UxExperienceRoute.Wait(.25f);
                var hero = flow.Director.Hero;
                var presenter = hero.GetComponent<CharacterVisualPresenter>();
                Assert.That(flow.Session.State.ClassId, Is.EqualTo(id));
                Assert.That(presenter.Model.name, Does.StartWith(expected));
                Assert.That(presenter.Model.SwordVisible, Is.EqualTo(id == "warrior"));
                var start = hero.transform.position;
                Assert.IsTrue(hero.TryMoveTo(start + Vector3.right * 3), "navigation " + id);
                yield return UxExperienceRoute.Arrive(hero);
                Assert.That(Vector3.Distance(start, hero.transform.position), Is.GreaterThan(1));
                yield return DemoCapture.Save(output + id + "-world.png", 1280, 720);
                Assert.IsTrue(flow.Director.Encounter.Begin(42));
                yield return UxExperienceRoute.Wait(.4f);
                Assert.That(flow.Session.Mode, Is.EqualTo(PrototypeMode.TurnCombat));
                var driver = presenter.Model.GetComponent<HumanoidAnimationDriver>();
                Assert.IsTrue(driver.TryPlay(CharacterMotion.Attack));
                yield return UxExperienceRoute.Wait(.25f);
                Assert.IsTrue(driver.Rig.Animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"), id);
                Assert.That(presenter.Model.name, Does.StartWith(expected));
                flow.Director.Encounter.Clear();
                Assert.IsTrue(flow.Director.Execute("explore"));
                Assert.IsTrue(flow.Director.Save(flow.SlotPath));
                Assert.IsTrue(flow.ReturnToTitle() && flow.Continue());
                Assert.That(flow.Session.State.ClassId, Is.EqualTo(id));
                Assert.That(presenter.Model.name, Does.StartWith(expected));
                Assert.IsTrue(flow.ReturnToTitle());
                File.AppendAllText(output + "tripo-classes.txt", id + ": preview, navigation, RPG animation, save and Continue passed\n");
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator LiveWarriorUsesIdleWalkRunAttackAndMusic()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize();
            var audio = AudioDirector.Instance; Assert.That(audio.CurrentMusic, Is.SameAs(audio.Library.MainMenu));
            // Existing classes remain selectable against the same catalog and session.
            foreach (var cls in new[] { "mage", "monk", "warrior" })
            {
                Begin(cls); yield return null; yield return null;
                Assert.That(flow.Director.Hero.GetComponent<CharacterVisualPresenter>().DisplayedClass, Is.EqualTo(cls));
            }
            var hero = flow.Director.Hero;
            var model = hero.GetComponent<CharacterVisualPresenter>().Model;
            Assert.That(model.name, Does.StartWith("WarriorHuman_Visual"), "local private replacement actually selected");
            var driver = model.GetComponent<HumanoidAnimationDriver>();
            Assert.IsTrue(driver.CanAnimate); var animator = driver.Rig.Animator;
            yield return UxExperienceRoute.Wait(.4f);
            Assert.IsTrue(animator.isHuman && animator.avatar.isValid);
            Assert.That(audio.CurrentMusic, Is.SameAs(audio.Library.Village));
            Assert.That(audio.CurrentAmbience, Is.SameAs(audio.Library.AmbienceVillage));
            Assert.That(animator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip.name == "Warrior_Idle" && c.weight > .1f), Is.True);
            var forearm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            var shield = forearm.Find("Socket_LeftHand/RoundShield");
            Assert.That(shield, Is.Not.Null, "shield is carried by the left forearm");
            Assert.That(shield.localScale.x, Is.EqualTo(.9f).Within(.001f));
            Assert.That(shield.localPosition.y, Is.EqualTo(.026f).Within(.001f));
            yield return Portrait("Idle", model);
            var origin = hero.transform.position; var speed = hero.Agent.speed; var acceleration = hero.Agent.acceleration;
            var steps = audio.StepsPlayed;
            // Hold the live speed only for the visual probe; session refresh otherwise restores class speed.
            var directorEnabled = flow.Director.enabled; flow.Director.enabled = false;
            try
            {
                hero.Agent.acceleration = 40;
                foreach (var move in new[] { (1.4f, "Walk", 1), (3.2f, "Run", 2) })
                {
                    hero.Stop(); Assert.IsTrue(hero.Warp(origin)); hero.Agent.speed = move.Item1;
                    Assert.IsTrue(hero.TryMoveTo(origin + Vector3.right * 7));
                    yield return UxExperienceRoute.Wait(.65f);
                    Assert.That(driver.ObservedSpeed, Is.GreaterThan(.7f));
                    Assert.That(animator.GetInteger("Locomotion"), Is.EqualTo(move.Item3));
                    Assert.That(animator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip.name == "Warrior_" + move.Item2 && c.weight > .1f), Is.True, move.Item2);
                    yield return Portrait(move.Item2, model);
                }
            }
            finally { hero.Stop(); hero.Agent.speed = speed; hero.Agent.acceleration = acceleration; flow.Director.enabled = directorEnabled; }
            Assert.That(audio.StepsPlayed, Is.GreaterThan(steps));
            driver.SetCombat(true); yield return UxExperienceRoute.Wait(.3f);
            Assert.IsTrue(driver.TryPlay(CharacterMotion.Attack)); yield return UxExperienceRoute.Wait(.2f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"));
            yield return Portrait("Attack", model);
            driver.SetCombat(false);
            Assert.IsTrue(flow.Director.Save(flow.SlotPath));
            Assert.IsTrue(flow.ReturnToTitle() && flow.Continue()); yield return null;
            Assert.That(flow.Session.State.ClassId, Is.EqualTo("warrior"));
            Assert.That(hero.GetComponent<CharacterVisualPresenter>().Model, Is.SameAs(model));
            LogAssert.NoUnexpectedReceived();
        }

        private IEnumerator Portrait(string label, CharacterVisualModel model)
        {
            var camera = Camera.main; var position = camera.transform.position; var rotation = camera.transform.rotation; var size = camera.orthographicSize;
            var rigEnabled = flow.CameraRig.enabled; flow.CameraRig.enabled = false;
            try
            {
                var centre = model.transform.position + Vector3.up * .95f;
                camera.transform.position = centre + new Vector3(2.8f, 2.2f, 3.5f);
                camera.transform.LookAt(centre); camera.orthographicSize = 1.5f;
                yield return DemoCapture.Save(output + "Warrior-" + label + ".png", 960, 960);
            }
            finally { camera.transform.SetPositionAndRotation(position, rotation); camera.orthographicSize = size; flow.CameraRig.enabled = rigEnabled; }
        }

        [UnityTest] public IEnumerator MusicAndAmbiencePlayInVillageForestAndDungeon()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var readyBy = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(readyBy), "wait for scene audio initialization");
                yield return null;
            }
            yield return Initialize();
            var audio = Object.FindAnyObjectByType<AudioDirector>();
            Assert.IsTrue(audio != null && audio == AudioDirector.Instance, "active audio authority");
            Assert.IsTrue(audio.Library != null, "imported OGG library");
            File.WriteAllText(output + "audio-regions.txt", "ready: " + audio.Library.name + "\n");
            Begin(); yield return null; yield return null;
            var world = Object.FindAnyObjectByType<WorldExploration>();
            Assert.IsTrue(world != null && world.RoutePoints.Length > 1 && world.RoutePoints[1] != null, "authored forest waypoint");
            yield return CheckPlayingRegion(flow.Director.Hero.transform.position, GameAudioState.Exploration, audio.Library.Village, audio.Library.AmbienceVillage);
            yield return CheckLoopAndRapidReturn(audio, world.RoutePoints[1].position);
            yield return CheckPlayingRegion(world.RoutePoints[1].position, GameAudioState.Exploration, audio.Library.Exploration, audio.Library.AmbienceForest);
            yield return CheckPlayingRegion(new Vector3(71, 0, -4), GameAudioState.Dungeon, audio.Library.Dungeon, audio.Library.AmbienceDungeon);
            LogAssert.NoUnexpectedReceived();
        }
        private IEnumerator CheckLoopAndRapidReturn(AudioDirector audio, Vector3 forest)
        {
            var hero = flow.Director.Hero;
            var village = hero.transform.position;
            audio.SetGains(.7f, .7f, .85f);
            yield return UxExperienceRoute.Wait(audio.Library.MusicFade + .2f);
            var voices = audio.GetComponentsInChildren<AudioSource>();
            var villageVoice = voices.Single(a => a.clip == audio.Library.Village && a.isPlaying);
            var bed = voices.Single(a => a.clip == audio.Library.AmbienceVillage && a.isPlaying);
            bed.timeSamples = bed.clip.samples - bed.clip.frequency / 5;
            yield return UxExperienceRoute.Wait(.55f);
            Assert.IsTrue(bed.isPlaying && bed.timeSamples < bed.clip.frequency * 3, "village ambience actually wraps");
            Assert.IsTrue(hero.Warp(forest)); yield return null; yield return null;
            Assert.That(audio.CurrentMusic, Is.SameAs(audio.Library.Exploration));
            var fadingGain = villageVoice.volume;
            Assert.That(fadingGain, Is.GreaterThan(.05f), "village source is still fading");
            Assert.IsTrue(hero.Warp(village)); yield return null; yield return null;
            Assert.That(audio.CurrentMusic, Is.SameAs(audio.Library.Village));
            Assert.That(villageVoice.volume, Is.GreaterThanOrEqualTo(fadingGain - .01f), "quick return must not cut the outgoing voice");
            yield return UxExperienceRoute.Wait(audio.Library.MusicFade + .2f);
            Assert.That(audio.ActiveMusicSources, Is.EqualTo(1), "crossfade settles to one playing voice");
            File.AppendAllText(output + "audio-regions.txt", "Ambience wrapped; rapid return preserved gain; one music voice after fade.\n");
        }
        private IEnumerator CheckPlayingRegion(Vector3 point, GameAudioState state, AudioClip music, AudioClip ambience)
        {
            Assert.IsTrue(flow.Director.Hero.Warp(point), "existing navigation at " + point);
            yield return UxExperienceRoute.Wait(.4f);
            var audio = AudioDirector.Instance;
            Assert.IsTrue(audio != null, "director at " + point);
            Assert.That(audio.State, Is.EqualTo(state));
            Assert.That(audio.CurrentMusic, Is.SameAs(music));
            Assert.That(audio.CurrentAmbience, Is.SameAs(ambience));
            var sources = audio.GetComponentsInChildren<AudioSource>();
            Assert.IsTrue(sources.Any(a => a.clip == music && a.isPlaying && a.loop && a.outputAudioMixerGroup == audio.Library.MusicGroup), "playing music at " + point);
            Assert.IsTrue(sources.Any(a => a.clip == ambience && a.isPlaying && a.loop && a.outputAudioMixerGroup == audio.Library.AmbienceGroup), "playing ambience at " + point);
            File.AppendAllText(output + "audio-regions.txt", $"{state} {point}: {music.name} + {ambience.name} playing and routed\n");
        }

        [UnityTest] public IEnumerator CombatTransitionsProduceSignalWithUnityAudioCapture()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var readyBy = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(readyBy), "wait for scene audio initialization");
                yield return null;
            }
            yield return Initialize();
            Begin();
            yield return CaptureCombatSignal(AudioDirector.Instance);
        }

        private IEnumerator CaptureCombatSignal(AudioDirector audio)
        {
            var oldRate = Time.captureFramerate;
            var oldVolume = AudioListener.volume;
            const float musicGain = .7f;
            var capturing = false;
            try
            {
                Time.captureFramerate = 30;
                AudioListener.volume = 1;
                audio.SetGains(musicGain, 0, 0);
                capturing = AudioRenderer.Start();
                Assert.IsTrue(capturing, "native Unity audio capture available");
                var channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
                var targetVolume = audio.Library.MusicLevel * musicGain;
                var report = output + "audio-signal.csv";
                File.WriteAllText(report, "cycle,mode,track,load,volume,buffers,samples,rms,peak,silentBuffers,changes\n");
                yield return CaptureMusicBlock(audio, PrototypeMode.Exploration, audio.Library.Village, channels, targetVolume, 0, report);
                var initialChanges = audio.MusicChanges;
                for (var cycle = 1; cycle <= 10; cycle++)
                {
                    var rpg = cycle % 2 == 1;
                    yield return CaptureMusicBlock(audio, rpg ? PrototypeMode.TurnCombat : PrototypeMode.Rts,
                        rpg ? audio.Library.RpgCombat : audio.Library.RtsCombat, channels, targetVolume, cycle, report);
                    Assert.That(audio.MusicChanges, Is.EqualTo(initialChanges + 2 * cycle - 1), "one change into combat");
                    yield return CaptureMusicBlock(audio, PrototypeMode.Exploration, audio.Library.Village, channels, targetVolume, cycle, report);
                    Assert.That(audio.MusicChanges, Is.EqualTo(initialChanges + 2 * cycle), "one change out of combat");
                }
            }
            finally
            {
                if (capturing) AudioRenderer.Stop();
                Time.captureFramerate = oldRate;
                AudioListener.volume = oldVolume;
            }
            LogAssert.NoUnexpectedReceived();
        }

        private IEnumerator CaptureMusicBlock(AudioDirector audio, PrototypeMode mode, AudioClip clip,
            int channels, float targetVolume, int cycle, string report)
        {
            var voices = audio.GetComponentsInChildren<AudioSource>();
            var state = mode == PrototypeMode.Rts ? GameAudioState.RTSCombat
                : mode == PrototypeMode.TurnCombat ? GameAudioState.RPGCombat : GameAudioState.Exploration;
            flow.Session.SetMode(mode);
            const int settledBuffers = 12;
            var deadline = Time.realtimeSinceStartup + audio.Library.MusicFade + 5f;
            var buffers = 0;
            var samples = 0;
            var silent = 0;
            var peak = 0f;
            var sum = 0d;
            AudioSource voice = null;
            while (buffers < settledBuffers && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                var frames = AudioRenderer.GetSampleCountForCaptureFrame();
                if (frames <= 0) continue;
                using var buffer = new Unity.Collections.NativeArray<float>(frames * channels, Unity.Collections.Allocator.Temp);
                Assert.IsTrue(AudioRenderer.Render(buffer), "native audio buffer rendered");
                voice = voices.FirstOrDefault(v => v.clip == clip && v.isPlaying && v.loop
                    && v.outputAudioMixerGroup == audio.Library.MusicGroup);
                if (audio.State != state || audio.CurrentMusic != clip || audio.ActiveMusicSources != 1
                    || clip.loadState != AudioDataLoadState.Loaded || voice == null || Mathf.Abs(voice.volume - targetVolume) > .002f)
                    continue;

                var energy = 0d;
                foreach (var sample in buffer)
                {
                    energy += (double)sample * sample;
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                }
                sum += energy;
                samples += buffer.Length;
                if (energy / buffer.Length <= 1e-8) silent++;
                buffers++;
            }
            var rms = samples > 0 ? Math.Sqrt(sum / samples) : 0;
            File.AppendAllText(report, FormattableString.Invariant($"{cycle},{mode},{clip.name},{clip.loadState},{voice?.volume ?? 0:F6},{buffers},{samples},{rms:F8},{peak:F8},{silent},{audio.MusicChanges}\n"));
            var label = $"cycle {cycle} {mode} {clip.name}";
            Assert.That(buffers, Is.EqualTo(settledBuffers), "playing, loaded, routed and settled at expected volume: " + label);
            Assert.That(rms, Is.GreaterThan(.0001), "nonzero mixed output: " + label);
            Assert.That(silent, Is.Zero, "no silent capture buffers after fade: " + label);
        }

        [Test] public void EnvironmentPipelineKeepsMeasuredScaleAndSeparatePhysics()
        {
            const string path="Assets/23_Production2/Environment/RefinementVillage/Prefabs/Cottage_MasonryAndJoinery.prefab";
            var sample=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.NotNull(sample);
            var preview=TripoEnvironmentPipeline.Build(sample,null,null,3.6f,28,TripoFootprint.Building,new Vector2(4,3),"Pipeline preview");
            try
            {
                var renderers=preview.GetComponentsInChildren<MeshRenderer>();
                Assert.That(renderers.Length,Is.GreaterThan(0));
                var bounds=renderers[0].bounds;
                foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
                Assert.That(bounds.size.y,Is.EqualTo(3.6f).Within(.01f));
                Assert.That(bounds.min.y,Is.EqualTo(0f).Within(.01f));
                Assert.That(bounds.center.x,Is.EqualTo(0f).Within(.01f));
                Assert.That(preview.GetComponent<BoxCollider>().size,Is.EqualTo(new Vector3(4,3.6f,3)));
                Assert.IsTrue(preview.GetComponent<NavMeshObstacle>().carving);
                Assert.IsNull(sample.GetComponent<NavMeshObstacle>(),"source asset is preserved");
            }
            finally{Object.DestroyImmediate(preview);}
        }

        [UnityTest] public IEnumerator RtsHeroDeathIsOneDefeatAndCheckpointIsPlayable()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            yield return ExerciseRtsHeroDeath();
        }

        private IEnumerator ExerciseRtsHeroDeath()
        {
            var game=flow.Session;
            var rts=flow.Director.Rts;
            Assert.IsTrue(rts.BeginWithHero(flow.Director.Hero));
            var results=new List<bool>();
            rts.Resolved+=result=>results.Add(result);
            Assert.That(rts.Allies,Is.GreaterThan(1));
            game.State.Health=0;
            var until=Time.realtimeSinceStartup+5;
            while(rts.Active&&Time.realtimeSinceStartup<until)yield return null;
            Assert.That(results,Is.EqualTo(new[]{false}));
            Assert.That(flow.Front.Screen,Is.EqualTo(DemoScreen.Retry));
            Assert.IsFalse(flow.Director.Save(flow.SlotPath));
            flow.Front.Controls["retry"].onClick.Invoke();
            Assert.That(game.HeroLifeState,Is.EqualTo(HeroLife.Alive));
            Assert.That(game.Mode,Is.EqualTo(PrototypeMode.Exploration));
            Assert.IsFalse(rts.Active);
            Assert.That(results.Count,Is.EqualTo(1));
        }

        [UnityTest] public IEnumerator GroupDefeatReturnsToLastPlayableCheckpoint()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var game=flow.Session;
            var encounter=flow.Director.Encounter;
            var start=new Vector3(-10,0,1);
            Assert.IsTrue(flow.Director.Hero.Warp(start));
            var life=game.State.Health;
            Assert.IsTrue(flow.Director.Save(flow.SlotPath));
            game.State.Health=1;
            Assert.IsTrue(encounter.BeginGroup(start+new Vector3(2.15f,0,-1.5f),42,loneSentry:true));
            var end=Time.realtimeSinceStartup+15;
            while(flow.Front.Screen!=DemoScreen.Retry&&Time.realtimeSinceStartup<end)
            {
                if(encounter.GroupActive&&encounter.Group.Current.Hero)encounter.GroupEnd();
                yield return null;
            }
            Assert.That(flow.Front.Screen,Is.EqualTo(DemoScreen.Retry));
            Assert.That(game.HeroLifeState,Is.EqualTo(HeroLife.Dead));
            Assert.IsFalse(encounter.GroupActive);
            flow.Front.Controls["retry"].onClick.Invoke();
            Assert.That(game.State.Health,Is.EqualTo(life));
            Assert.That(game.Mode,Is.EqualTo(PrototypeMode.Exploration));
            Assert.IsNull(encounter.Group);
        }

        [UnityTest] public IEnumerator ShortRestUsesSuppliesAndPersists()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var game=flow.Session;
            var camp=Object.FindAnyObjectByType<DungeonExpedition>();
            Assert.IsTrue(flow.Director.Hero.Warp(new Vector3(9,0,-10)));
            Assert.IsFalse(camp.TryShortRest(),"full health");
            var full=game.HeroProfile.Health;
            game.State.Health=full-12;
            game.State.Food=camp.RestCost;
            var healed=camp.RestHealing;
            Assert.That(healed,Is.GreaterThan(0).And.LessThan(12));
            yield return UxExperienceRoute.Wait(.4f);
            var fill=flow.ExistingHud.GetComponentsInChildren<RectTransform>(true).Single(t=>t.name=="Short rest progress");
            var button=fill.parent.GetComponent<Button>();
            Assert.That(button,Is.Not.Null);
            Assert.IsTrue(button.isActiveAndEnabled&&button.IsInteractable(),"the camp HUD offers rest");
            yield return CaptureTypography("Descanso");
            button.onClick.Invoke();
            Assert.That(game.HeroLifeState,Is.EqualTo(HeroLife.Recovering));
            Assert.IsFalse(game.HeroCanAct);
            Assert.IsFalse(camp.TryShortRest(),"no concurrent rest");
            yield return UxExperienceRoute.Wait(.35f);
            Assert.That(camp.ShortRestProgress,Is.InRange(.01f,.99f));
            Assert.IsTrue(fill.gameObject.activeInHierarchy);
            Assert.That(fill.rect.width,Is.GreaterThan(0),"the live HUD shows progress");
            yield return UxExperienceRoute.Wait(camp.Rules.ShortRestSeconds+.4f);
            Assert.IsFalse(fill.gameObject.activeSelf);
            Assert.That(game.HeroLifeState,Is.EqualTo(HeroLife.Alive));
            Assert.That(game.State.Health,Is.EqualTo(full-12+healed));
            Assert.That(game.State.Food,Is.Zero);
            Assert.IsFalse(camp.TryShortRest(),"provisions exhausted");
            Assert.IsTrue(flow.Continue());
            Assert.That(game.State.Health,Is.EqualTo(full-12+healed));
            Assert.That(game.State.Food,Is.Zero);
            Assert.IsTrue(camp.Rest(),"the existing camp recovery remains available without short-rest supplies");
            var until=Time.realtimeSinceStartup+25;
            while(camp.Resting&&Time.realtimeSinceStartup<until)yield return null;
            Assert.IsFalse(camp.Resting);
            Assert.That(game.State.Health,Is.GreaterThan(full-12+healed));
            Assert.That(game.State.Food,Is.Zero);
            game.State.Food=camp.RestCost;
            Assert.IsTrue(flow.Director.Encounter.Begin(42));
            Assert.IsFalse(camp.TryShortRest(),"combat blocks rest");
        }

        [UnityTest, Timeout(120000)] public IEnumerator AudioOptionsAndDefeatUseTheIntegratedScene()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var readyBy = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(readyBy), "wait for menu audio");
                yield return null;
            }
            yield return Initialize();
            yield return ExerciseAudioOptionsAndDefeat();
        }

        private IEnumerator ExerciseAudioOptionsAndDefeat()
        {
            var audio = AudioDirector.Instance;
            yield return AssertCombatTrack(audio, GameAudioState.MainMenu, audio.Library.MainMenu);
            Assert.IsFalse(Village().GetComponentsInChildren<AmbientEmitter>().Any(emitter =>
                emitter.GetComponents<AudioSource>().Any(s => s.volume > .001f)), "no audible village emitter on the title screen");

            var preferences = flow.Front.Preferences;
            var saved = (preferences.StorageKey, preferences.Master, preferences.Effects, preferences.Music, preferences.Ambience);
            var isolatedKey = output + "options";
            preferences.StorageKey = isolatedKey;
            try
            {
                flow.Front.ShowOptions();
                var sliders = flow.Front.GetComponentsInChildren<Slider>();
                sliders.Single(s => s.name == "Master").value = .6f;
                sliders.Single(s => s.name == "Effects").value = .3f;
                sliders.Single(s => s.name == "Music").value = .4f;
                yield return UxExperienceRoute.Wait(audio.Library.MusicFade + .25f);
                Assert.That(AudioListener.volume, Is.EqualTo(.6f).Within(.001f));
                Assert.That(flow.Front.Audio.EffectsGain, Is.EqualTo(.3f).Within(.001f));
                Assert.That(audio.AmbienceGain, Is.EqualTo(.4f).Within(.001f));
                var music = audio.GetComponentsInChildren<AudioSource>().Single(s => s.clip == audio.Library.MainMenu && s.isPlaying);
                Assert.That(music.volume, Is.EqualTo(audio.Library.MusicLevel * .4f * .5f).Within(.01f), "title keeps its paused-session attenuation");
                var cue = audio.GetComponentsInChildren<AudioSource>().Single(s => s.name == "Interface");
                Assert.IsTrue(audio.PlayInterface(audio.Library.Order));
                Assert.IsTrue(cue.isPlaying && cue.volume > 0 && cue.outputAudioMixerGroup == audio.Library.UiGroup);
                yield return CaptureTypography("Opciones");
            }
            finally
            {
                PlayerPrefs.DeleteKey(isolatedKey);
                preferences.StorageKey = saved.StorageKey;
                preferences.Master = saved.Master;
                preferences.Effects = saved.Effects;
                preferences.Music = saved.Music;
                preferences.Ambience = saved.Ambience;
                preferences.Apply(flow.Front.Audio, flow.CameraRig, false);
            }

            Begin();
            var encounter = flow.Director.Encounter;
            flow.Session.State.Health = 1;
            flow.EncounterSeed = 42;
            Assert.IsTrue(flow.BeginFirstCombat());
            var deadline = Time.realtimeSinceStartup + 20;
            while (!encounter.Battle.Finished && Time.realtimeSinceStartup < deadline)
            {
                if (encounter.Battle.Phase == TurnPhase.Player) encounter.EndTurn();
                yield return null;
            }
            Assert.IsTrue(encounter.Battle.Finished && !encounter.Battle.Won);
            yield return null;
            AssertOutcome(audio, false);
            Assert.That(flow.Front.Screen, Is.EqualTo(DemoScreen.Retry));
            yield return CaptureTypography("Aviso-derrota");
            Assert.That(flow.Session.HeroLifeState,Is.EqualTo(HeroLife.Dead));
            Assert.IsFalse(flow.Director.Save(flow.SlotPath),"a death must not overwrite the live checkpoint");
            var retry=flow.Front.Controls["retry"];
            Assert.IsTrue(retry.interactable);
            retry.onClick.Invoke();
            Assert.That(flow.Session.HeroLifeState,Is.EqualTo(HeroLife.Alive));
            Assert.That(flow.Front.Screen,Is.EqualTo(DemoScreen.None));
            Assert.That(flow.Session.Mode,Is.EqualTo(PrototypeMode.Exploration));
            Assert.That(combatAudioFailures, Is.Empty);
        }

        private void AssertOutcome(AudioDirector audio, bool won)
        {
            var expected = won ? audio.Library.Victory : audio.Library.Defeat;
            var previous = flow.Front.Audio.Bank.Find(won ? FeedbackSound.Victory : FeedbackSound.Defeat);
            var voice = audio.GetComponentsInChildren<AudioSource>().Single(s => s.name == "Stinger");
            Assert.That(voice.clip, Is.SameAs(expected));
            Assert.That(expected.loadState, Is.EqualTo(AudioDataLoadState.Loaded));
            Assert.IsTrue(voice.isPlaying && voice.volume > 0 && !voice.loop && voice.outputAudioMixerGroup == audio.Library.MusicGroup);
            Assert.IsFalse(flow.Front.Audio.GetComponentsInChildren<AudioSource>().Any(s => previous != null && s.clip == previous && s.isPlaying),
                "legacy result sound stays silent when the integrated cue is available");
            File.AppendAllText(output + "outcomes.txt", $"{expected.name}: playing, routed, volume {voice.volume:F3}\n");
        }

        private IEnumerator CaptureTypography(string name)
        {
            foreach (var size in new[] { new Vector2Int(1920, 1080), new Vector2Int(1366, 768) })
            {
                var overflow = Array.Empty<string>();
                yield return DemoCapture.Save(output + $"UI-{name}-{size.x}x{size.y}.png", size.x, size.y,
                    validate: (_, width, height) =>
                    {
                        var active = Object.FindObjectsByType<TextMeshProUGUI>().Where(t => t.isActiveAndEnabled
                            && t.canvas != null && t.canvas.rootCanvas.enabled && !string.IsNullOrWhiteSpace(t.text));
                        overflow = active.Where(t => t.isTextOverflowing).Select(t => t.name + "=" + t.text.Replace('\n', ' ')).ToArray();
                        File.AppendAllText(output + "typography-layout.txt", $"{name} {width}x{height}: {string.Join(" | ", overflow)}\n");
                    });
                Assert.That(overflow, Is.Empty, $"{name} at {size.x}x{size.y}");
            }
        }

        [UnityTest] public IEnumerator ContinuousMovementPreviewMatchesTheTurnCost()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var encounter=flow.Director.Encounter;
            var hero=flow.Director.Hero;
            Assert.IsTrue(hero.Warp(new Vector3(-10,0,1)));
            Assert.IsTrue(encounter.BeginAt(new Vector3(-8.85f,0,1),42));
            yield return UxExperienceRoute.Wait(.6f);
            var hud=flow.GetComponent<CoreTacticalHud>();
            Assert.That(hud.VisibleActors,Is.EqualTo(2));
            Assert.That(encounter.ActiveTacticalUnit,Is.EqualTo(hero));
            var start=encounter.TacticalMovementLeft;
            var point=hero.transform.position+Vector3.left*2;
            var status=encounter.PreviewMovement(point,out var corners,out var length);
            Assert.That(status,Is.EqualTo(TacticalRouteStatus.Reachable));
            var measured=0f;
            for(var i=1;i<corners.Length;i++)measured+=Vector3.Distance(corners[i-1],corners[i]);
            Assert.That(length,Is.EqualTo(measured).Within(.01f));
            Assert.That(encounter.TacticalMovementLeft,Is.EqualTo(start),"hover must not spend movement");
            Assert.IsTrue(encounter.Move(point));
            Assert.That(encounter.TacticalMovementLeft,Is.EqualTo(start-length).Within(.02f));
            Assert.That(encounter.Battle.ActionAvailable,Is.True);
            yield return UxExperienceRoute.Arrive(hero);
            Assert.That(Vector3.Distance(hero.transform.position,corners[^1]),Is.LessThan(.4f));
            Assert.That(encounter.PreviewMovement(new Vector3(300,0,300),out _,out _),Is.EqualTo(TacticalRouteStatus.Blocked));
            Assert.IsFalse(encounter.Move(new Vector3(300,0,300)));
            yield return CaptureTypography("Iniciativa-Ruta");
        }

        [UnityTest, Timeout(120000)] public IEnumerator TacticalGridMovesThroughRealCellsAndResolvesOpportunity()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            yield return ExerciseTacticalGrid();
        }

        private IEnumerator ExerciseTacticalGrid()
        {
            var encounter=flow.Director.Encounter;
            var hero=flow.Director.Hero;
            var start=new Vector3(-10,0,1);
            var away=new Vector3(-11,0,1);
            var target=new Vector3(-8.85f,0,1);
            var reactions=new List<CombatResolution>();
            encounter.ActionResolved+=impact=>{if(impact.Result.IsOpportunity)reactions.Add(impact.Result);};
            Assert.IsTrue(hero.Warp(start));
            Assert.IsTrue(encounter.BeginAt(target,42));
            yield return UxExperienceRoute.Wait(.7f);
            var dock=flow.ExistingHud.transform.Find("CORE Acciones");
            Assert.NotNull(dock,"RPG action dock exists");
            var control=dock.Find("Cuadrícula");
            Assert.NotNull(control,"grid control exists in the Production 2 HUD");
            var toggle=control.GetComponent<Button>();
            Assert.IsTrue(toggle.interactable);
            toggle.onClick.Invoke();
            Assert.IsTrue(encounter.GridEnabled);
            Assert.IsFalse(encounter.Move(encounter.EnemyPosition),"occupied square is rejected");
            yield return CaptureTypography("Cuadricula");
            var outlines=GameObject.Find("Aethernia · trazado de combate");
            Assert.NotNull(outlines,"movement cells are rendered in the real arena");
            Assert.That(outlines.GetComponentsInChildren<LineRenderer>().Length,Is.GreaterThan(3));
            var initial=encounter.Battle.MovementRemaining;
            Assert.IsTrue(encounter.Move(away),"one walkable square");
            Assert.IsFalse(encounter.RequestEndTurn(),"turn waits for the walk");
            yield return ArriveGrid(encounter);
            Assert.That(TacticalBoardDistance(hero.transform.position,away),Is.LessThan(.28f));
            Assert.That(encounter.Battle.MovementRemaining,Is.EqualTo(initial-1).Within(.1f));
            Assert.IsTrue(encounter.Battle.ActionAvailable,"movement and reactions do not use the regular action");
            Assert.That(reactions.Count,Is.EqualTo(1));
            Assert.That(reactions[0].Actor,Is.EqualTo(CombatSide.Enemy));
            Assert.IsTrue(encounter.Move(start),"re-enter threat range");
            yield return ArriveGrid(encounter);
            Assert.IsTrue(encounter.Move(away),"exit range again in the same turn");
            yield return ArriveGrid(encounter);
            Assert.That(reactions.Count,Is.EqualTo(1),"one reaction until the rival's next turn");

            encounter.Clear();
            Assert.IsTrue(flow.Director.Execute("explore"));
            Assert.IsTrue(hero.Warp(start));
            Assert.IsTrue(encounter.BeginAt(target,42));
            yield return UxExperienceRoute.Wait(.55f);
            toggle.onClick.Invoke();
            var retreat=dock.Find("Destrabarse").GetComponent<Button>();
            Assert.IsTrue(retreat.interactable);
            retreat.onClick.Invoke();
            Assert.IsTrue(encounter.GridDisengaged);
            Assert.IsFalse(encounter.Battle.ActionAvailable,"safe withdrawal costs one action");
            Assert.IsTrue(encounter.Move(away));
            yield return ArriveGrid(encounter);
            Assert.That(reactions.Count,Is.EqualTo(1),"disengage suppresses opportunity");
            Assert.That(TacticalBoardDistance(hero.transform.position,away),Is.LessThan(.28f));
            LogAssert.NoUnexpectedReceived();
        }

        private static float TacticalBoardDistance(Vector3 a,Vector3 b)
        {
            var delta=a-b;
            return new Vector2(delta.x,delta.z).magnitude;
        }

        private static IEnumerator ArriveGrid(TurnEncounter encounter)
        {
            var until=Time.realtimeSinceStartup+9;
            while(encounter.GridMoving&&Time.realtimeSinceStartup<until)yield return null;
            Assert.IsFalse(encounter.GridMoving,"grid walk completes");
        }

        [UnityTest] public IEnumerator TacticalGridUsesGroupTurnRules()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            yield return ExerciseGroupGrid();
        }

        private IEnumerator ExerciseGroupGrid()
        {
            var encounter=flow.Director.Encounter;
            var hero=flow.Director.Hero;
            var start=new Vector3(-10,0,1);
            Assert.IsTrue(hero.Warp(start));
            Assert.IsTrue(encounter.BeginGroup(start+new Vector3(2.15f,0,-1.5f),42,loneSentry:true));
            yield return UxExperienceRoute.Wait(.6f);
            Assert.IsTrue(encounter.Group.Current.Hero);
            Assert.IsTrue(encounter.EnableGrid());
            var reactions=new List<CombatResolution>();
            encounter.GroupActionResolved+=impact=>{if(impact.Result.IsOpportunity)reactions.Add(impact.Result);};
            Assert.IsTrue(encounter.Move(start+Vector3.left));
            yield return ArriveGrid(encounter);
            Assert.That(reactions.Count,Is.EqualTo(1));
            Assert.That(reactions[0].Actor,Is.EqualTo(CombatSide.Enemy));
            Assert.IsTrue(encounter.Group.ActionAvailable);
            Assert.That(encounter.Group.MovementRemaining,Is.EqualTo(3).Within(.1f));
            Assert.IsTrue(encounter.GridDisengage());
            Assert.IsFalse(encounter.Group.ActionAvailable);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator RefinementVillagersAnimateAndKeepExistingInteractions()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var resident=Object.FindAnyObjectByType<LostCargoController>().Npc;
            var merchant=flow.GetComponent<WorldExploration>().Interactions
                .Single(i=>i.GetComponent<InteractionPoint>().FactId==FrontierChapter.Merchant).GetComponent<InteractionPoint>();
            foreach(var pair in new[]{(resident,"VillagerWoman","Hablar"),(merchant,"VillagerMan","Comerciar")})
            {
                var model=pair.Item1.GetComponentsInChildren<CharacterVisualModel>().Single();
                Assert.That(model.name,Does.StartWith(pair.Item2));
                var animator=model.GetComponentInChildren<Animator>();
                Assert.IsTrue(animator.isHuman && animator.avatar.isValid && animator.runtimeAnimatorController!=null);
                Assert.That(pair.Item1.ContextAction,Is.EqualTo(pair.Item3));
            }
            var activity=merchant.GetComponent<VillageNpcActivity>();
            var position=merchant.transform.position;
            var until=Time.realtimeSinceStartup+13;
            while(Vector3.Distance(position,merchant.transform.position)<.35f&&Time.realtimeSinceStartup<until)
                yield return null;
            Assert.That(Vector3.Distance(position,merchant.transform.position),Is.GreaterThanOrEqualTo(.35f),
                $"Merchant moves on NavMesh. {activity.Activity}; agent {activity.Actor.Agent.enabled}; grounded {activity.Actor.Agent.isOnNavMesh}");
            var commands=Object.FindAnyObjectByType<PlayerCommands>();
            yield return WorldExplorationRoute.MoveTo(flow,resident.transform.position+Vector3.back*1.05f);
            yield return UxExperienceRoute.Wait(.25f);
            Assert.That(commands.RefreshNearby(),Is.SameAs(resident));
            Assert.That(flow.GetComponent<UxExperienceView>().PromptText,Does.Contain("Hablar"));
            flow.CameraRig.SetZoom(3.7f);
            yield return UxExperienceRoute.Wait(.6f);
            yield return DemoCapture.Save(output+"Refinement-Villagers.png",1920,1080);
            Assert.IsTrue(commands.Interact());
            Assert.IsTrue(resident.GetComponentInParent<LostCargoController>().GetComponent<LostCargoView>().DialogueOpen);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator RefinementVillageComparison()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var camera=flow.CameraRig.GetComponent<Camera>();
            flow.CameraRig.SetZoom(7);
            yield return UxExperienceRoute.Wait(1);
            File.WriteAllText(output+"refinement-camera.txt",$"{camera.transform.position:F3}; {camera.transform.eulerAngles:F3}; zoom={camera.orthographicSize:F3}");
            yield return DemoCapture.Save(output+"Refinement-Village.png",1920,1080);
        }

        [UnityTest] public IEnumerator RefinementCameraAndWorldPointerRouting()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize(); Begin();
            var rig=flow.CameraRig;var camera=rig.GetComponent<Camera>();var hero=flow.Director.Hero;
            Assert.IsTrue(rig.CinematicControls);
            yield return UxExperienceRoute.Wait(.5f);
            rig.SetZoom(0);
            Assert.That(rig.Size,Is.EqualTo(2.25f));
            yield return UxExperienceRoute.Wait(.6f);
            Assert.That(camera.orthographicSize,Is.EqualTo(2.25f).Within(.04f));
            yield return DemoCapture.Save(output+"Refinement-Camera-Close.png",1920,1080);
            rig.SetZoom(6);
            yield return UxExperienceRoute.Wait(.6f);
            var commands=Object.FindAnyObjectByType<PlayerCommands>();
            var point=Vector3.zero;var found=false;
            foreach(var direction in new[]{Vector3.forward,Vector3.right,Vector3.left,Vector3.back})
            {
                if(!NavMesh.SamplePosition(hero.transform.position+direction*2.4f,out var candidate,.3f,NavMesh.AllAreas))continue;
                var screen=camera.WorldToScreenPoint(candidate.position);
                if(screen.z<=0||screen.x<=0||screen.x>=Screen.width||screen.y<=0||screen.y>=Screen.height||UiInputGuard.HasUiAt(screen))continue;
                if(!Physics.Raycast(camera.ScreenPointToRay(screen),out var hit,150,~0,QueryTriggerInteraction.Ignore)||Vector3.Distance(hit.point,candidate.position)>.3f)continue;
                point=candidate.position;found=true;break;
            }
            Assert.IsTrue(found,"walkable ground visible outside UI");
            var at=(Vector2)camera.WorldToScreenPoint(point);
            var trigger=new GameObject("Temporary order test trigger");
            try
            {
                trigger.transform.position=point+Vector3.up*.55f;
                var volume=trigger.AddComponent<BoxCollider>();volume.isTrigger=true;volume.size=Vector3.one*1.1f;
                Physics.SyncTransforms();
                hero.Select(false);
                Assert.IsFalse(commands.IssuePointer(at,false,true),"UI blocks the order");
                Assert.IsTrue(commands.IssuePointer(at,false,false),"valid ground under a trigger is accessible");
                Assert.IsFalse(commands.IssuePointer(new Vector2(-99999,-99999),false,false),"invalid replacement keeps the previous route");
                var deadline=Time.realtimeSinceStartup+5;
                while(Vector3.Distance(hero.transform.position,point)>.6f&&Time.realtimeSinceStartup<deadline)yield return null;
                Assert.That(Vector3.Distance(hero.transform.position,point),Is.LessThanOrEqualTo(.6f));
            }
            finally{Object.Destroy(trigger);}
            yield return UxExperienceRoute.Wait(.6f);
            Assert.That(Vector3.Distance(rig.Focus,hero.transform.position),Is.LessThan(.5f));
            var yaw=camera.transform.eulerAngles.y;
            rig.ApplyOrbit(110);
            yield return UxExperienceRoute.Wait(.7f);
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(yaw,camera.transform.eulerAngles.y)),Is.GreaterThan(10));
            var angle=camera.transform.eulerAngles.y;
            flow.Session.SetMode(PrototypeMode.TurnCombat);rig.SetZoom(0);
            Assert.That(rig.Size,Is.EqualTo(4.5f));
            flow.Session.SetMode(PrototypeMode.Rts);rig.SetZoom(100);
            Assert.That(rig.Size,Is.EqualTo(24f));
            yield return UxExperienceRoute.Wait(.7f);
            Assert.That(camera.orthographicSize,Is.EqualTo(24f).Within(.08f));
            Assert.That(camera.transform.eulerAngles.y,Is.EqualTo(angle).Within(.1f));
            Assert.IsTrue(camera.orthographic);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest, Timeout(120000)] public IEnumerator TypographyFitsBothGameResolutions()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var readyBy = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(readyBy), "wait for menu audio");
                yield return null;
            }
            yield return Initialize();
            yield return ExerciseTypographyViews();
        }

        private IEnumerator ExerciseTypographyViews()
        {
            yield return CaptureStage("01-Menu");
            flow.Front.Controls["new"].onClick.Invoke();
            flow.Front.Controls["class-warrior"].onClick.Invoke();
            yield return UxExperienceRoute.Wait(.25f);
            yield return CaptureStage("02-Creation");
            Begin();
            yield return CaptureStage("04-SafeVillage");

            var cargo = Object.FindAnyObjectByType<LostCargoController>();
            var hero = flow.Director.Hero;
            Assert.IsTrue(hero.TryMoveTo(cargo.Npc.transform.position + Vector3.back * 1.1f));
            yield return UxExperienceRoute.Arrive(hero);
            var commands = Object.FindAnyObjectByType<PlayerCommands>();
            Assert.That(commands.RefreshNearby(), Is.SameAs(cargo.Npc));
            Assert.IsTrue(commands.Interact());
            yield return CaptureStage("08-Dialogue");
            cargo.GetComponent<LostCargoView>().CloseDialogue();
            Assert.IsTrue(hero.Warp(new Vector3(-10, 0, 1.4f)));

            flow.EncounterSeed = 42;
            Assert.IsTrue(flow.BeginFirstCombat());
            var encounter = flow.Director.Encounter;
            Assert.IsTrue(encounter.TrySelect(encounter.Enemy.GetComponentInChildren<Collider>()));
            yield return CaptureStage("11-FirstRpg");
            var end = Time.realtimeSinceStartup + 20;
            TextMeshPro FindDamage() => Object.FindObjectsByType<TextMeshPro>().FirstOrDefault(t => t.text.StartsWith("−", StringComparison.Ordinal));
            while (FindDamage() == null && !encounter.Battle.Finished && Time.realtimeSinceStartup < end)
            {
                if (encounter.Battle.Phase != TurnPhase.Player) { yield return null; continue; }
                if (encounter.Battle.ActionAvailable)
                {
                    encounter.Approach();
                    yield return UxExperienceRoute.Arrive(hero);
                    encounter.Attack();
                    var wait = Time.realtimeSinceStartup + .9f;
                    while (FindDamage() == null && Time.realtimeSinceStartup < wait) yield return null;
                }
                if (FindDamage() == null) encounter.EndTurn();
                yield return null;
            }
            var label = FindDamage();
            Assert.NotNull(label);
            Assert.That(label.fontSharedMaterial, Is.SameAs(flow.Front.Typography.DamageMaterial));
            yield return CaptureTypography("Dano");
        }

        [UnityTest, Timeout(240000)] public IEnumerator SkeletonWarriorGuardsTheFirstRuinsEncounter()
        {
            const string checkpoint = "Logs/PRODUCTION2/Integration/CampaignCheckpoint.json";
            if (!File.Exists(checkpoint)) Assert.Ignore("Local campaign checkpoint unavailable.");
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var until = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(until));
                yield return null;
            }
            yield return Initialize();
            yield return ExerciseSkeletonWarrior(checkpoint);
        }

        private IEnumerator ExerciseSkeletonWarrior(string checkpoint)
        {
            var session = flow.Session;
            Assert.IsTrue(PrototypeSaveStore.Load(checkpoint, session.Rules, out var isolated));
            var ruinsFacts = new[] { "umbral-battle-1", "umbral-battle-2", "umbral-reward" };
            isolated.Facts.RemoveAll(f => ruinsFacts.Contains(f) || f == FrontierChapter.Dossier || f == FrontierChapter.Finished
                || f == EquipmentOperations.LootPending || f == EquipmentOperations.LootClaimed
                || ruinsFacts.Any(id => f == ProgressionOperations.LedgerPrefix + id)
                || f.StartsWith("troop-e18:umbral-battle-", StringComparison.Ordinal));
            var rules = session.Rules.Progression;
            isolated.Experience = rules.Rewards.Where(r => isolated.Facts.Contains(ProgressionOperations.LedgerPrefix + r.Fact)).Sum(r => r.Amount);
            isolated.HeroLevel = rules.LevelAt(isolated.Experience);
            isolated.Health = Mathf.Min(isolated.Health, ProgressionOperations.ResolveProfile(isolated, session.Rules).Health);
            foreach (var recruit in isolated.Companions)
            {
                recruit.Experience = 0;
                recruit.Level = 1;
                recruit.Health = Mathf.Min(recruit.Health, rules.Units.Find(recruit.Role).Health);
            }
            Assert.IsTrue(PrototypeSaveStore.Save(flow.SlotPath, isolated, session.Rules), PrototypeSaveStore.LastWriteFailure);
            Assert.IsTrue(flow.Continue());
            var dungeon = Object.FindAnyObjectByType<DungeonExpedition>();
            Assert.IsTrue(dungeon.Travel(true));
            Assert.IsTrue(dungeon.Inside && flow.Director.Hero.Agent.isOnNavMesh);

            var encounter = flow.Director.Encounter;
            var actions = new HashSet<CombatActionKind>();
            var moved = false;
            var arrow = false;
            var bolt = false;
            var splash = false;
            Assert.IsTrue(NavMesh.SamplePosition(new Vector3(77, 0, 1.5f), out var spawn, .6f, NavMesh.AllAreas));
            void Observe(CombatFeedback feedback)
            {
                var active = encounter.Group.Current.Id;
                var unit = encounter.GroupUnit(active);
                if (unit.name == "Guardián óseo")
                {
                    actions.Add(feedback.Result.Kind);
                    moved |= Vector3.Distance(spawn.position, feedback.Source) > .2f;
                }
                if (active != "enemy-1" || feedback.Result.Kind != CombatActionKind.Attack) return;
                if (unit.name == "Arquero óseo")
                    arrow |= GameObject.Find("Arrow trace · presentation only") != null;
                if (unit.name == "Mago óseo")
                {
                    bolt |= GameObject.Find("Arcane trace · presentation only") != null;
                    splash |= feedback.Result.Hit && feedback.Result.Roll == 0;
                }
            }
            IEnumerator CheckEncounter(string frame)
            {
                if (frame == "C05-Guardian-2-Prompt")
                    Assert.IsTrue(dungeon.Party.Regroup(flow.Director.Hero.transform.position));
                if (frame == "C06-Group-1")
                {
                    var guardian = encounter.GroupUnit("enemy-0");
                    Assert.That(guardian.name, Is.EqualTo("Guardián óseo"));
                    Assert.IsTrue(guardian.Agent.isOnNavMesh);
                    var visual = guardian.GetComponentInChildren<CharacterVisualModel>();
                    Assert.That(visual.name, Does.StartWith("Skeleton_Warrior"));
                    Assert.IsTrue(visual.SwordVisible);
                    Assert.IsTrue(visual.GetComponent<HumanoidAnimationDriver>().CanAnimate);
                    var role = dungeon.Party.Roles.Find("swordsman");
                    var profile = encounter.Group.Members.Single(a => a.Id == "enemy-0").Profile;
                    Assert.That(profile.Range, Is.EqualTo(role.Range));
                    Assert.That(profile.Health, Is.EqualTo(role.Health + session.Rules.Progression.DungeonHealthBonus));
                    Assert.That(profile.Damage, Is.EqualTo(role.Damage + session.Rules.Progression.DungeonDamageBonus));
                    CheckRanged("Arquero óseo", "Skeleton_Archer");
                    yield return DemoCapture.Save(output + "Skeleton-Combat.png", 1280, 720);

                    // Let the guardian act against a hero standing past melee range in a clear lane.
                    // The general route otherwise lets the party close first, so movement is optional.
                    Assert.IsTrue(encounter.Group.Current.Hero);
                    var hero = flow.Director.Hero;
                    var start = guardian.transform.position;
                    var towardHero = Vector3.ProjectOnPlane(hero.transform.position - start, Vector3.up).normalized;
                    var foundLane = false;
                    foreach (var yaw in new[] { 0, 45, -45, 90, -90, 135, -135, 180 })
                    {
                        var point = start + Quaternion.Euler(0, yaw, 0) * towardHero * (profile.Range + .85f);
                        if (!NavMesh.SamplePosition(point, out var tile, .2f, NavMesh.AllAreas)
                            || NavMesh.Raycast(start, tile.position, out _, NavMesh.AllAreas)
                            || Physics.Linecast(start + Vector3.up * .9f, tile.position + Vector3.up * .9f, out _, ~0, QueryTriggerInteraction.Ignore)
                            || !encounter.GroupMove(tile.position)) continue;
                        yield return UxExperienceRoute.Arrive(hero);
                        foundLane = Vector3.Distance(hero.transform.position, tile.position) < .4f;
                        break;
                    }
                    Assert.IsTrue(foundLane, "reachable clear lane at the ruins");
                    var deadline = Time.realtimeSinceStartup + 20;
                    while ((!actions.Contains(CombatActionKind.Attack) || !arrow) && encounter.GroupActive && Time.realtimeSinceStartup < deadline)
                    {
                        if (!encounter.Group.Current.Hostile)
                        {
                            encounter.GroupGuard();
                            encounter.GroupEnd();
                        }
                        yield return null;
                    }
                }
                if (frame == "C06-Group-2")
                {
                    Assert.That(encounter.GroupUnit("enemy-0").name, Is.EqualTo("Guardián del Umbral 1"));
                    CheckRanged("Mago óseo", "Skeleton_Mage");
                    yield return DemoCapture.Save(output + "Skeleton-Mage-Combat.png", 1280, 720);
                    var deadline = Time.realtimeSinceStartup + 14;
                    while (!splash && encounter.GroupActive && Time.realtimeSinceStartup < deadline)
                    {
                        if (!encounter.Group.Current.Hostile) encounter.GroupEnd();
                        yield return null;
                    }
                }
            }

            void CheckRanged(string title, string prefab)
            {
                var unit = encounter.GroupUnit("enemy-1");
                Assert.That(unit.name, Is.EqualTo(title));
                Assert.IsTrue(unit.Agent.isOnNavMesh);
                var visual = unit.GetComponentInChildren<CharacterVisualModel>();
                Assert.That(visual.name, Does.StartWith(prefab));
                var driver = visual.GetComponent<HumanoidAnimationDriver>();
                Assert.IsTrue(driver.CanAnimate);
                Assert.That(driver.Profile.Attack.name, Is.EqualTo(prefab + "_Attack"));
                Assert.That(encounter.Group.Members.Single(a => a.Id == "enemy-1").Profile.Range, Is.EqualTo(dungeon.Party.Roles.Find("archer").Range));
            }

            var victories = 0;
            void ObserveOutcome(bool won)
            {
                Assert.IsTrue(won);
                AssertOutcome(AudioDirector.Instance, true);
                victories++;
            }
            encounter.GroupActionResolved += Observe;
            encounter.GroupResolved += ObserveOutcome;
            try { yield return FrontierCampaignRoute.ExploreRuins(flow, dungeon, CheckEncounter); }
            finally
            {
                encounter.GroupResolved -= ObserveOutcome;
                encounter.GroupActionResolved -= Observe;
            }
            Assert.That(victories, Is.EqualTo(2));
            File.WriteAllText(output + "P3-Skeleton.txt", "Guardian moved: " + moved + "; actions: " + string.Join(", ", actions)
                + "; arrow: " + arrow + "; bolt: " + bolt + "; splash: " + splash);
            Assert.IsTrue(arrow, "ranged skeleton fired an arrow in the real encounter");
            Assert.IsTrue(bolt, "arcane skeleton cast a bolt in the real encounter");
            Assert.IsTrue(moved, "the guardian navigated from its spawn");
            Assert.IsTrue(actions.Contains(CombatActionKind.Attack), "the guardian used its existing melee attack");
            Assert.IsTrue(PrototypeSaveStore.Load(flow.SlotPath, session.Rules, out var restored));
            Assert.That(restored.Facts, Does.Contain("umbral-battle-1").And.Contain("umbral-reward"));
            Assert.That(restored.Gold, Is.EqualTo(session.State.Gold));
        }

        [UnityTest, Timeout(240000)] public IEnumerator ConquestContinuesFromCampaignCheckpoint()
        {
            const string checkpoint = "Logs/PRODUCTION2/Integration/CampaignCheckpoint.json";
            if (!File.Exists(checkpoint)) Assert.Ignore("Local campaign checkpoint unavailable.");
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            yield return Initialize();
            File.Copy(checkpoint, flow.SlotPath);
            Assert.IsTrue(flow.Continue(), "restore isolated campaign checkpoint");
            yield return null;
            var territory = Object.FindAnyObjectByType<TerritoryCampaign>();
            var settlement = flow.GetComponent<DemoSettlementPanel>();
            foreach (var role in new[] { "swordsman", "archer" }) Assert.IsTrue(settlement.Recruit(role), role);
            foreach (var soldier in flow.Session.State.Army) Assert.IsTrue(territory.SelectSoldier(soldier.Id, true));
            var hero = flow.Director.Hero;
            var agent = hero.Agent;
            foreach (var id in new[] { "crossing", "outpost" })
            {
                Assert.IsTrue(territory.March(id), "complete initial path to " + id);
                File.AppendAllText(output + "march.txt", id + " pathLength=" + hero.LastPathLength + " start=" + hero.transform.position + " speed=" + agent.speed + " corners=" + string.Join(";", agent.path.corners.Select(c => c.ToString("F2"))) + "\n");
                var until = Time.realtimeSinceStartup + 40;
                var next = Time.realtimeSinceStartup;
                yield return null;
                while (hero.IsMoving && Time.realtimeSinceStartup < until)
                {
                    if (Time.realtimeSinceStartup >= next)
                    {
                        File.AppendAllText(output + "march.txt", $"{id} t={Time.realtimeSinceStartup:F1} position={hero.transform.position:F2} target={agent.destination:F2} remaining={agent.remainingDistance:F2} velocity={agent.velocity:F2} status={agent.pathStatus} frame={Time.frameCount}\n");
                        next = Time.realtimeSinceStartup + 1;
                    }
                    yield return null;
                }
                if (hero.IsMoving) yield return DemoCapture.Save(output + "March-stalled.png", 1280, 720);
                Assert.IsFalse(hero.IsMoving, id + " arrival; see " + output + "march.txt");
                var point = Object.FindObjectsByType<InteractionPoint>().Single(p => p.FactId == "territory-" + id);
                Assert.IsTrue(point.TryInteract(hero, flow.Session), "territory interaction " + id);
            }
            var battle = flow.Director.Rts;
            var outcomes = new System.Collections.Generic.List<bool>();
            battle.Resolved += outcomes.Add;
            yield return TacticalWarfareRoute.Fight(flow, CaptureStage);
            Assert.That(outcomes, Is.EqualTo(new[] { true }), "exactly one winning result");
            Assert.That(battle.Won && battle.LastResolvedVictory == true, Is.True, "result survives world transition");
            Assert.IsTrue(flow.Director.Save(flow.SlotPath));
            Assert.IsTrue(flow.ReturnToTitle() && flow.Continue());
            Assert.That(flow.Session.State.Territories.Single(t => t.Id == "outpost").Owner, Is.EqualTo(flow.Session.State.FactionId));
            Assert.That(combatAudioFailures, Is.Empty);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest, Timeout(600000)] public IEnumerator WarriorPlaysExistingRpgRtsConstructionAndSaveRoute()
        {
            EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            yield return new EnterPlayMode();
            var readyBy = Time.realtimeSinceStartup + 8;
            while (AudioDirector.Instance == null || AudioDirector.Instance.CurrentMusic == null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(readyBy), "wait for menu audio");
                yield return null;
            }
            yield return Initialize();
            yield return ExerciseUnifiedRoute();
        }

        private IEnumerator ExerciseUnifiedRoute()
        {
            var feedback = Object.FindAnyObjectByType<CombatFeedbackPresenter>(FindObjectsInactive.Include);
            Assert.NotNull(feedback);
            var damageLabels = 0;
            void ObserveDamage(CombatFeedback impact)
            {
                if (!impact.Result.Hit || impact.Result.Damage <= 0) return;
                var expected = "−" + impact.Result.Damage;
                var label = Object.FindObjectsByType<TextMeshPro>().FirstOrDefault(t => t.text.StartsWith(expected, StringComparison.Ordinal));
                Assert.NotNull(label, "damage creates an actual world TMP label");
                Assert.That(label.font, Is.SameAs(flow.Front.Typography.Strong));
                Assert.That(label.fontSharedMaterial, Is.SameAs(flow.Front.Typography.DamageMaterial));
                damageLabels++;
            }
            feedback.ImpactPresented += ObserveDamage;
            try { yield return WorldExplorationRoute.Run(flow, flow.SlotPath, "warrior", "human", CaptureStage, false); }
            finally { feedback.ImpactPresented -= ObserveDamage; }
            Assert.That(damageLabels, Is.GreaterThan(0));
            File.WriteAllText(output + "damage-labels.txt", "Real damage TMP labels verified: " + damageLabels);
            Assert.IsTrue(flow.Continue()); yield return null;
            Assert.That(flow.Session.State.ClassId, Is.EqualTo("warrior"));
            Assert.That(flow.Session.State.Buildings.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(flow.Director.Hero.GetComponent<CharacterVisualPresenter>().Model.name, Does.StartWith("WarriorHuman_Visual"));
            File.WriteAllText(output + "PASS.txt", "PASS existing UI route: RPG, RTS, construction, recruitment, save and Continue. Automated, not human approval.");
            Assert.That(combatAudioFailures, Is.Empty, "Gameplay completed; see combat-audio.txt for playback failures");
            LogAssert.NoUnexpectedReceived();
        }
        private IEnumerator CaptureStage(string name)
        {
            yield return null;
            var audio = AudioDirector.Instance; Assert.NotNull(audio);
            File.AppendAllText(output + "stages.txt", name + " audio=" + audio.State + " mode=" + flow.Session.Mode + "\n");
            if (new[] { "01-Menu", "04-SafeVillage", "11-FirstRpg", "18-Positioned", "19-Attack", "22-Camp", "T02-Deployment", "T07-Conquered" }.Contains(name))
                yield return DemoCapture.Save(output + name + ".png", 1280, 720);
            if (name == "11-FirstRpg") yield return AssertCombatTrack(audio, GameAudioState.RPGCombat, audio.Library.RpgCombat);
            if (name == "19-Attack" || name == "T05-AttackMove") yield return AssertCombatTrack(audio, GameAudioState.RTSCombat, audio.Library.RtsCombat);
            if (name == "13-ExploreAgain" || name == "T07-Conquered") AssertOutcome(audio, true);
            if (name == "01-Menu")
            {
                Assert.IsFalse(flow.Front.GetComponent<Canvas>().pixelPerfect);
                yield return AssertCombatTrack(audio, GameAudioState.MainMenu, audio.Library.MainMenu);
                yield return CaptureTypography("Menu");
            }
            if (name == "02-Creation") yield return CaptureTypography("Seleccion");
            if (name == "08-Dialogue") yield return CaptureTypography("Dialogo");
            if (name == "04-SafeVillage")
            {
                flow.ExistingHud.SelectPage(ExplorationPage.Inventory);
                yield return null;
                yield return CaptureTypography("Inventario");
                flow.ExistingHud.ClosePanels();
            }
            if (name == "11-FirstRpg") yield return CaptureTypography("RPG");
            if (name == "19-Attack") yield return CaptureTypography("RTS");
            if (name == "T05-AttackMove") yield return CaptureTypography("RTS-Conquista");
        }
        private IEnumerator AssertCombatTrack(AudioDirector audio, GameAudioState state, AudioClip clip)
        {
            bool Playing() => audio.GetComponentsInChildren<AudioSource>().Any(a => a.clip == clip && a.isPlaying && a.loop && a.outputAudioMixerGroup == audio.Library.MusicGroup);
            var startDsp = AudioSettings.dspTime;
            var until = Time.realtimeSinceStartup + 2;
            while (!Playing() && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(audio.State, Is.EqualTo(state));
            Assert.That(audio.CurrentMusic, Is.SameAs(clip));
            var voices = audio.GetComponentsInChildren<AudioSource>().Where(a => a.clip == clip);
            File.AppendAllText(output + "combat-audio.txt", state + " dspAdvance=" + (AudioSettings.dspTime - startDsp).ToString("F3") + " " + string.Join(";", voices.Select(a => $"{a.name} playing={a.isPlaying} loop={a.loop} group={a.outputAudioMixerGroup?.name} load={a.clip.loadState} mode={a.clip.loadType} samples={a.timeSamples} active={a.isActiveAndEnabled} volume={a.volume:F3}")) + "\n");
            if (!Playing()) combatAudioFailures.Add(state + ": assigned loop did not play; " + output + "combat-audio.txt");
        }

        [UnityTearDown] public IEnumerator Cleanup()
        {
            if (!EditorApplication.isPlaying) yield break;
            if (flow != null && output != null && flow.Director.Hero.IsMoving)
            {
                var hero = flow.Director.Hero;
                var agent = hero.Agent;
                File.WriteAllText(output + "movement-at-exit.txt", $"hero={hero.transform.position:F2} destination={agent.destination:F2} remaining={agent.remainingDistance:F2} velocity={agent.velocity:F2} status={agent.pathStatus} stale={agent.isPathStale} scale={Time.timeScale} paused={flow.Session.Paused}");
            }
            yield return new ExitPlayMode();
        }
    }
}
