using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;
using P = Aethernia.Editor.Characters.AuthorPose;

namespace Aethernia.Editor.Characters
{
    // PRODUCTION 2.0: clips Humanoid originales (musculos) para el Guerrero. Autoria procedimental con IK; no son captura de movimiento.
    public static class WarriorAnimationAuthor
    {
        public const string Root = "Assets/23_Production2/Characters";
        public const string Animations = Root + "/Animation";
        public const string ControllerPath = Animations + "/WarriorHumanoid.controller";
        public const string ProfilePath = Animations + "/WarriorHumanoid.asset";
        public const float WalkSpeed = 1.2f, RunSpeed = 3.3f;
        private const float Tau = Mathf.PI * 2;
        private static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

        // ---------- Poses base ----------
        private static P Relaxed()
        { return new P().Set(P.HipsOff, 0, -.015f, 0).Set(P.RHand, .13f, -.50f, .07f).Set(P.RHandRot, 0, 0, 0).Set(P.Curl, .35f, 1, 0); }
        internal static P Guard()
        {
            return new P().Set(P.HipsOff, 0, -.07f, 0).Set(P.HipsRot, 4, 22, 0).Set(P.Spine, 3, -6, 0).Set(P.Chest, 2, -6, 0).Set(P.Neck, 0, -5, 0).Set(P.Head, -2, -6, 0)
                .Set(P.RHand, .10f, -.30f, .22f).Set(P.RPole, .6f, -.5f, -.6f).Set(P.LHand, -.05f, -.22f, .30f).Set(P.LPole, .8f, -.6f, -.2f)
                .Set(P.LFoot, -.03f, 0, .20f).Set(P.LFootRot, 0, 0, 0).Set(P.RFoot, .06f, 0, -.16f).Set(P.RFootRot, 0, 40, 0).Set(P.Curl, .8f, 1, 0).Set(P.Twist, 80, -80, 0).Set(P.RHandRot, 25, 0, 0);
        }

        // ---------- Clips ----------
        private static P Idle(float t)
        {
            var s = Mathf.Sin(Tau * t); var p = Relaxed();
            p.Add(P.HipsOff, .01f * Mathf.Sin(Tau * t + .8f), .004f * s, 0).Set(P.Chest, -1.2f * s, 0, 0).Set(P.UpperChest, -1f * s, 0, 0)
                .Set(P.Head, .6f * s, 2.5f * Mathf.Sin(Tau * t + 1), 0).Add(P.LHand, 0, .006f * s, 0).Add(P.RHand, 0, .006f * s, 0);
            return p;
        }
        private static P IdleCombat(float t)
        { var b = Mathf.Sin(2 * Tau * t); return Guard().Add(P.HipsOff, 0, .012f * b, 0).Add(P.RHand, 0, .01f * Mathf.Sin(2 * Tau * t + .6f), 0).Add(P.LHand, 0, .008f * Mathf.Sin(2 * Tau * t + 1.2f), 0).Set(P.Chest, 2 - 1.2f * b, -6, 0); }

        private static void WalkFoot(P p, int index, float phase)
        {
            phase -= Mathf.Floor(phase); const float front = .27f, back = -.45f, duty = .6f; float z, y, pitch;
            if (phase < duty) { var s = phase / duty; z = Mathf.Lerp(front, back, s); y = .12f * Smooth((s - .6f) / .4f); pitch = s < .15f ? -16 * (1 - s / .15f) : 42 * Smooth((s - .55f) / .45f); }
            else { var s = (phase - duty) / (1 - duty); z = Mathf.Lerp(back, front, Smooth(s)); y = Mathf.Lerp(.12f, 0, s) + .06f * Mathf.Sin(Mathf.PI * s); pitch = Mathf.Lerp(42, -16, Smooth(s * 1.15f)); }
            p.Set(index, 0, y, z).Set(index + 1, pitch, 5, 0);
        }
        private static P Walk(float t)
        {
            var p = new P(); var c = Mathf.Cos(Tau * t);
            WalkFoot(p, P.LFoot, t); WalkFoot(p, P.RFoot, t + .5f);
            p.Set(P.HipsOff, -.02f * Mathf.Sin(Tau * t + .2f), -.045f - .016f * Mathf.Cos(2 * Tau * t), 0).Set(P.HipsRot, 3, 6 * c, 2.2f * Mathf.Sin(Tau * t + .2f))
                .Set(P.Spine, 1, -4 * c, -1.2f * Mathf.Sin(Tau * t + .2f)).Set(P.Chest, 0, -4 * c, 0).Set(P.UpperChest, 0, -3 * c, 0).Set(P.Head, -2, 5 * c, 0);
            // Brazo contrario a la pierna; el derecho porta la espada y oscila menos.
            p.Set(P.LHand, .12f, -.51f + .03f * Mathf.Max(0, -c), -.17f * c).Set(P.RHand, .14f, -.49f + .02f * Mathf.Max(0, c), .05f + .08f * c).Set(P.Curl, .4f, 1, 0);
            return p;
        }
        private static void RunFoot(P p, int index, float phase)
        {
            phase -= Mathf.Floor(phase); const float front = .25f, back = -.56f, duty = .36f; float z, y, pitch;
            if (phase < duty) { var s = phase / duty; z = Mathf.Lerp(front, back, s); y = .20f * Smooth((s - .45f) / .55f); pitch = s < .12f ? -8 * (1 - s / .12f) : 58 * Smooth((s - .4f) / .6f); }
            else { var s = (phase - duty) / (1 - duty); z = Mathf.Lerp(back, front, Smooth(s)); y = Mathf.Lerp(.20f, 0, s) + .27f * Mathf.Sin(Mathf.PI * Mathf.Pow(s, .8f)); pitch = Mathf.Lerp(58, -8, Smooth(s * 1.1f)); }
            p.Set(index, 0, y, z).Set(index + 1, pitch, 3, 0);
        }
        private static P Run(float t)
        {
            var p = new P(); var c = Mathf.Cos(Tau * (t - .08f));
            RunFoot(p, P.LFoot, t); RunFoot(p, P.RFoot, t + .5f);
            p.Set(P.HipsOff, -.012f * Mathf.Sin(Tau * t), -.08f - .03f * Mathf.Cos(2 * Tau * (t - .18f)), .02f).Set(P.HipsRot, 10, 9 * c, 2 * Mathf.Sin(Tau * t))
                .Set(P.Spine, 4, -6 * c, 0).Set(P.Chest, 2, -6 * c, 0).Set(P.UpperChest, 0, -5 * c, 0).Set(P.Neck, -6, 0, 0).Set(P.Head, -6, 8 * c, 0);
            p.Set(P.LHand, .08f, -.26f - .05f * c, .06f - .22f * c).Set(P.LPole, .5f, -.3f, -1).Set(P.RHand, .11f, -.27f + .04f * c, .10f + .15f * c).Set(P.RPole, .5f, -.3f, -1).Set(P.Curl, .75f, 1, 0);
            return p;
        }
        private static P Turn(float t, float direction)
        {
            var p = Relaxed(); var arc = Mathf.Sin(Mathf.PI * t);
            p.Add(P.HipsRot, 0, 16 * direction * arc, 0).Set(P.Chest, 0, 6 * direction * arc, 0).Set(P.Head, 0, 22 * direction * arc, 0).Add(P.HipsOff, 0, -.02f * arc, 0);
            var first = direction < 0 ? P.LFoot : P.RFoot; var second = direction < 0 ? P.RFoot : P.LFoot;
            var a = Mathf.Sin(Mathf.PI * Mathf.Clamp01((t - .08f) / .38f)); var b = Mathf.Sin(Mathf.PI * Mathf.Clamp01((t - .5f) / .38f));
            p.Add(first, 0, .06f * a, .02f * a).Add(first + 1, 12 * a, 14 * a, 0).Add(second, 0, .05f * b, -.02f * b).Add(second + 1, 10 * b, -8 * b, 0);
            return p;
        }
        private static P Attack(float t)
        {
            var wind = Guard().Set(P.HipsRot, 2, 40, 0).Set(P.HipsOff, 0, -.08f, -.04f).Set(P.Spine, 0, 6, 0).Set(P.Chest, 0, 8, 0).Set(P.UpperChest, -3, 8, 0).Set(P.Neck, 0, -20, 0).Set(P.Head, 0, -25, 0)
                .Set(P.RHand, .22f, .12f, -.12f).Set(P.RHandRot, -45, 0, 0).Set(P.RPole, .9f, -.2f, -.4f).Set(P.LHand, -.02f, -.25f, .28f).Set(P.LFoot, -.03f, .03f, .24f);
            var strike = Guard().Set(P.HipsRot, 6, -5, 0).Set(P.HipsOff, 0, -.10f, .10f).Set(P.Spine, 4, -6, 0).Set(P.Chest, 3, -8, 0).Set(P.UpperChest, 2, -8, 0).Set(P.Neck, 0, 8, 0).Set(P.Head, 0, 6, 0)
                .Set(P.RHand, -.05f, -.10f, .50f).Set(P.RHandRot, 75, 0, 0).Set(P.LHand, .10f, -.30f, .10f).Set(P.LFoot, -.03f, 0, .34f);
            var follow = strike.Copy().Set(P.HipsRot, 8, -25, 0).Set(P.HipsOff, 0, -.12f, .12f).Set(P.Chest, 3, -12, 0).Set(P.UpperChest, 2, -12, 0).Set(P.Neck, 0, 15, 0).Set(P.Head, 0, 12, 0).Set(P.RHand, -.32f, -.38f, .28f).Set(P.RHandRot, 115, 0, 0);
            return P.Timeline(t, (0, Guard()), (.24f, wind), (.42f, strike), (.54f, follow), (.72f, P.Lerp(follow, Guard(), .5f)), (1, Guard()));
        }
        private static P BlockPose()
        { return Guard().Set(P.HipsOff, 0, -.12f, -.02f).Set(P.HipsRot, 6, 28, 0).Set(P.LHand, -.10f, -.08f, .34f).Set(P.LPole, .9f, -.5f, -.1f).Set(P.RHand, .18f, -.38f, .02f).Set(P.Head, 5, -8, 0); }
        private static P Block(float t)
        { var b = Mathf.Sin(Tau * t); return BlockPose().Add(P.HipsOff, 0, .006f * b, 0).Add(P.LHand, 0, .006f * Mathf.Sin(Tau * t + .7f), 0); }
        private static P Recoil()
        { return Guard().Set(P.HipsOff, 0, -.06f, -.10f).Set(P.HipsRot, -8, 10, 0).Set(P.Spine, -8, 0, 3).Set(P.Chest, -8, 0, 0).Set(P.Head, -12, 10, 0).Set(P.RHand, .25f, -.35f, .05f).Set(P.LHand, .15f, -.30f, .15f); }
        private static P Hit(float t) { return P.Timeline(t, (0, Guard()), (.22f, Recoil()), (.5f, P.Lerp(Recoil(), Guard(), .55f)), (1, Guard())); }
        private static P Defeat(float t, float hipsHeight)
        {
            var knees = Recoil().Set(P.HipsOff, 0, -.48f, -.12f).Set(P.HipsRot, -15, 10, 0).Set(P.Head, 12, 0, 0).Set(P.RHand, .2f, -.48f, 0).Set(P.LHand, .2f, -.48f, .05f).Set(P.Curl, .3f, .5f, 0);
            var down = new P().Set(P.HipsOff, 0, -(hipsHeight - .17f), -.40f).Set(P.HipsRot, -86, 0, 0).Set(P.Head, -4, 18, 0)
                .Set(P.RHand, .44f, -.08f, -.08f).Set(P.RPole, .5f, -1, 0).Set(P.LHand, .40f, -.08f, -.14f).Set(P.LPole, .5f, -1, 0)
                .Set(P.LFoot, -.06f, .02f, .40f).Set(P.LFootRot, -60, 20, 0).Set(P.LKnee, .5f, 1, .2f).Set(P.RFoot, .10f, .02f, .33f).Set(P.RFootRot, -60, 25, 0).Set(P.RKnee, .6f, 1, .2f).Set(P.Curl, .2f, .3f, 0);
            return P.Timeline(t, (0, Guard()), (.14f, Recoil()), (.42f, knees), (.8f, down), (1, down));
        }

        public static void Author()
        {
            if (!TripoWarriorPipeline.SourceAvailable) { Debug.Log("P2_ANIM skipped: reference skeleton is private and not present."); return; }
            Folder(Animations);
            var clips = new Dictionary<string, AnimationClip>();
            using (var rig = new HumanoidPoseRig(AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.FbxPath)))
            {
                Debug.Log("P2_ANIM_RIG hips=" + rig.HipsHeight.ToString("F3") + " leg=" + rig.LegLength.ToString("F3") + " arm=" + rig.ArmLength.ToString("F3") + " R=" + rig.R + " F=" + rig.F);
                var height = rig.HipsHeight; Debug.Log("P2_DIAG walk0 " + rig.Diagnose(Walk(0))); Debug.Log("P2_DIAG guard " + rig.Diagnose(Guard()));
                void Bake(string name, float duration, bool loop, Func<float, P> pose) { clips[name] = rig.Bake(Animations + "/Warrior_" + name + ".anim", duration, loop, pose); }
                Bake("Idle", 4f, true, Idle); Bake("IdleCombat", 2f, true, IdleCombat); Bake("Walk", 1f, true, Walk); Bake("Run", .68f, true, Run);
                Bake("TurnLeft", .7f, false, t => Turn(t, -1)); Bake("TurnRight", .7f, false, t => Turn(t, 1));
                Bake("Attack", 1f, false, Attack); Bake("Block", 2f, true, Block); Bake("Hit", .6f, false, Hit); Bake("Defeat", 1.8f, false, t => Defeat(t, height));
            }
            AssetDatabase.SaveAssets();
            var controller = BuildController(clips);
            var profile = AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>(ProfilePath);
            if (profile == null) { profile = ScriptableObject.CreateInstance<HumanoidAnimationProfile>(); AssetDatabase.CreateAsset(profile, ProfilePath); }
            profile.Controller = controller; profile.Idle = clips["Idle"]; profile.Walk = clips["Walk"]; profile.Run = clips["Run"]; profile.Attack = clips["Attack"];
            profile.Defend = clips["Block"]; profile.Hit = clips["Hit"]; profile.Defeat = clips["Defeat"];
            profile.RunSpeed = 2.4f; profile.AllowGenericClips = false; profile.UseGaitRate = false; profile.WalkReferenceSpeed = WalkSpeed; profile.RunReferenceSpeed = RunSpeed;
            EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
            Debug.Log("P2_ANIM clips=" + clips.Count + " human=" + clips.Values.Count(c => c.humanMotion) + " contract=" + Enum.GetValues(typeof(CharacterMotion)).Cast<CharacterMotion>().All(profile.HasClip));
        }

        private static AnimatorController BuildController(Dictionary<string, AnimationClip> clips)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float); controller.AddParameter("Locomotion", AnimatorControllerParameterType.Int);
            controller.AddParameter("GaitRate", AnimatorControllerParameterType.Float); controller.AddParameter("Combat", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Defending", AnimatorControllerParameterType.Bool); controller.AddParameter("Defeated", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger); controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            var machine = controller.layers[0].stateMachine;
            var locomotion = controller.CreateBlendTreeInController("Locomotion", out var tree);
            tree.blendType = BlendTreeType.Simple1D; tree.blendParameter = "Speed"; tree.useAutomaticThresholds = false;
            tree.AddChild(clips["Idle"], 0); tree.AddChild(clips["Walk"], WalkSpeed); tree.AddChild(clips["Run"], RunSpeed);
            machine.defaultState = locomotion;
            AnimatorState State(string name, string clip, int column, int row) { var s = machine.AddState(name, new Vector3(260 + column * 240, 60 + row * 110)); s.motion = clips[clip]; return s; }
            var combat = State("IdleCombat", "IdleCombat", 1, 0); var attack = State("Attack", "Attack", 0, 1); var hit = State("Hit", "Hit", 1, 1);
            var defend = State("Defend", "Block", 0, 2); var defeat = State("Defeat", "Defeat", 1, 2);
            // Turnos conservados para un futuro giro en sitio; el actor rota por codigo.
            State("TurnLeft", "TurnLeft", 2, 0); State("TurnRight", "TurnRight", 2, 1);
            var toCombat = locomotion.AddTransition(combat); toCombat.hasExitTime = false; toCombat.duration = .25f; toCombat.AddCondition(AnimatorConditionMode.If, 0, "Combat"); toCombat.AddCondition(AnimatorConditionMode.Less, .1f, "Speed");
            var leave = combat.AddTransition(locomotion); leave.hasExitTime = false; leave.duration = .25f; leave.AddCondition(AnimatorConditionMode.IfNot, 0, "Combat");
            var move = combat.AddTransition(locomotion); move.hasExitTime = false; move.duration = .15f; move.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
            foreach (var action in new[] { attack, hit })
            {
                var enter = machine.AddAnyStateTransition(action); enter.hasExitTime = false; enter.duration = .08f; enter.canTransitionToSelf = false;
                enter.AddCondition(AnimatorConditionMode.If, 0, action.name); enter.AddCondition(AnimatorConditionMode.IfNot, 0, "Defeated");
                var toGuard = action.AddTransition(combat); toGuard.hasExitTime = true; toGuard.exitTime = .9f; toGuard.duration = .1f; toGuard.AddCondition(AnimatorConditionMode.If, 0, "Combat");
                var toIdle = action.AddTransition(locomotion); toIdle.hasExitTime = true; toIdle.exitTime = .9f; toIdle.duration = .15f; toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "Combat");
            }
            var guardOn = machine.AddAnyStateTransition(defend); guardOn.hasExitTime = false; guardOn.duration = .12f; guardOn.canTransitionToSelf = false;
            guardOn.AddCondition(AnimatorConditionMode.If, 0, "Defending"); guardOn.AddCondition(AnimatorConditionMode.IfNot, 0, "Defeated");
            var guardOff = defend.AddTransition(combat); guardOff.hasExitTime = false; guardOff.duration = .15f; guardOff.AddCondition(AnimatorConditionMode.IfNot, 0, "Defending"); guardOff.AddCondition(AnimatorConditionMode.If, 0, "Combat");
            var guardIdle = defend.AddTransition(locomotion); guardIdle.hasExitTime = false; guardIdle.duration = .15f; guardIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "Defending"); guardIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "Combat");
            var fall = machine.AddAnyStateTransition(defeat); fall.hasExitTime = false; fall.duration = .1f; fall.canTransitionToSelf = false; fall.AddCondition(AnimatorConditionMode.If, 0, "Defeated");
            var rise = defeat.AddTransition(locomotion); rise.hasExitTime = false; rise.duration = .2f; rise.AddCondition(AnimatorConditionMode.IfNot, 0, "Defeated");
            EditorUtility.SetDirty(controller); AssetDatabase.SaveAssets(); return controller;
        }

        public static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/'); Folder(parent); AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        // Hojas de contacto: locomocion de perfil y combate en tres cuartos, muestreando los clips guardados sobre el prefab.
        public static void CaptureClips()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.PrefabPath);
            if (prefab == null) { Debug.Log("P2_CAPTURE skipped: warrior prefab not present."); return; }
            using (var studio = new P2Studio())
            {
                Object.DestroyImmediate(studio.Shot(Vector3.up, 0, 0, 3, 64, 64));
                var instance = Object.Instantiate(prefab); var animator = instance.GetComponentInChildren<Animator>(true); animator.enabled = true; AnimationMode.StartAnimationMode(); foreach (var skin in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { skin.forceMatrixRecalculationPerRender = true; skin.updateWhenOffscreen = true; }
                void Sheet(string name, float yaw, params string[] names)
                {
                    var tiles = new List<Texture2D>();
                    foreach (var item in names)
                    {
                        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Animations + "/Warrior_" + item + ".anim");
                        for (var i = 0; i < 8; i++)
                        {
                            AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(animator.gameObject, clip, clip.length * i / (clip.isLooping ? 8f : 7f)); AnimationMode.EndSampling();
                            tiles.Add(studio.Shot(new Vector3(0, .9f, 0), yaw, 8, 4.9f, 256, 352));
                        }
                    }
                    P2Studio.SaveSheet(name, tiles, 8);
                }
                Sheet("Warrior_Locomotion", 90, "Idle", "Walk", "Run"); Sheet("Warrior_Combat", 35, "IdleCombat", "Attack", "Block", "Hit", "Defeat"); Sheet("Warrior_Turns", 20, "TurnLeft", "TurnRight");
                AnimationMode.StopAnimationMode(); Object.DestroyImmediate(instance);
            }
        }
    }
}