using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Characters
{
    // Pose de autor en el espacio del personaje: x = derecha, y = arriba, z = frente. Angulos (cabeceo, giro, alabeo) en grados.
    // Brazos: x positivo = hacia fuera del cuerpo. Las manos y los pies se resuelven con IK de dos huesos.
    public sealed class AuthorPose
    {
        public const int HipsOff = 0, HipsRot = 1, Spine = 2, Chest = 3, UpperChest = 4, Neck = 5, Head = 6,
            LShoulder = 7, LHand = 8, LPole = 9, LHandRot = 10, RShoulder = 11, RHand = 12, RPole = 13, RHandRot = 14,
            LFoot = 15, LFootRot = 16, LKnee = 17, RFoot = 18, RFootRot = 19, RKnee = 20, Curl = 21, Twist = 22, Count = 23;
        public readonly Vector3[] V = new Vector3[Count];
        public AuthorPose()
        {
            V[LHand] = V[RHand] = new Vector3(.11f, -.53f, .02f); V[LPole] = V[RPole] = new Vector3(.35f, -.1f, -1f);
            V[LKnee] = V[RKnee] = new Vector3(.12f, 0, 1f); V[LFootRot] = V[RFootRot] = new Vector3(0, 7, 0); V[Curl] = new Vector3(.35f, .35f, 0);
        }
        public AuthorPose Set(int index, float x, float y, float z) { V[index] = new Vector3(x, y, z); return this; }
        public AuthorPose Add(int index, float x, float y, float z) { V[index] += new Vector3(x, y, z); return this; }
        public AuthorPose Copy() { var p = new AuthorPose(); Array.Copy(V, p.V, Count); return p; }
        public static AuthorPose Lerp(AuthorPose a, AuthorPose b, float t)
        { var p = new AuthorPose(); for (var i = 0; i < Count; i++) p.V[i] = Vector3.LerpUnclamped(a.V[i], b.V[i], t); return p; }
        // Linea de tiempo con suavizado entre claves (tiempo normalizado, pose).
        public static AuthorPose Timeline(float t, params (float time, AuthorPose pose)[] keys)
        {
            if (t <= keys[0].time) return keys[0].pose;
            for (var i = 1; i < keys.Length; i++)
                if (t <= keys[i].time) { var s = Mathf.InverseLerp(keys[i - 1].time, keys[i].time, t); return Lerp(keys[i - 1].pose, keys[i].pose, s * s * (3 - 2 * s)); }
            return keys[keys.Length - 1].pose;
        }
    }

    // Aplica poses de autor a un esqueleto Humanoid real y las convierte en musculos reutilizables por cualquier Avatar humano.
    public sealed class HumanoidPoseRig : IDisposable
    {
        public readonly GameObject Instance; public readonly Animator Animator;
        public Vector3 R, U, F; public float LegLength, ArmLength, HipsHeight; public float StanceHalfWidth = .095f;
        private readonly HumanPoseHandler handler; private HumanPose human;
        private readonly Dictionary<Transform, Quaternion> bindLocal = new Dictionary<Transform, Quaternion>(), bindWorld = new Dictionary<Transform, Quaternion>();
        private readonly Vector3 hipsBind, hipsBindLocal, leftAnkle, rightAnkle;
        private readonly Transform hips;
        public HumanoidPoseRig(GameObject model)
        {
            Instance = Object.Instantiate(model); Instance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            Animator = Instance.GetComponent<Animator>(); Animator.enabled = false;
            hips = Bone(HumanBodyBones.Hips);
            foreach (var t in Instance.GetComponentsInChildren<Transform>(true)) { bindLocal[t] = t.localRotation; bindWorld[t] = t.rotation; }
            hipsBind = hips.position; hipsBindLocal = hips.localPosition; HipsHeight = hipsBind.y;
            var side = Bone(HumanBodyBones.RightUpperLeg).position - Bone(HumanBodyBones.LeftUpperLeg).position; side.y = 0;
            R = side.normalized; U = Vector3.up; F = Vector3.Cross(R, U).normalized;
            leftAnkle = Bone(HumanBodyBones.LeftFoot).position; rightAnkle = Bone(HumanBodyBones.RightFoot).position;
            LegLength = Length(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot);
            ArmLength = Length(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand);
            handler = new HumanPoseHandler(Animator.avatar, Instance.transform);
        }
        public Transform Bone(HumanBodyBones bone) => Animator.GetBoneTransform(bone);
        private float Length(HumanBodyBones a, HumanBodyBones b, HumanBodyBones c) => (Bone(b).position - Bone(a).position).magnitude + (Bone(c).position - Bone(b).position).magnitude;
        public Vector3 World(Vector3 v, float side = 1) => R * (v.x * side) + U * v.y + F * v.z;
        public Quaternion Rot(Vector3 e, float side = 1) => Quaternion.AngleAxis(e.y * side, U) * Quaternion.AngleAxis(e.x, R) * Quaternion.AngleAxis(e.z * side, F);
        private Quaternion Fk(HumanBodyBones bone, Quaternion parentDelta, Vector3 euler, float side = 1)
        { var t = Bone(bone); var delta = parentDelta * Rot(euler, side); if (t != null) t.rotation = delta * bindWorld[t]; return delta; }

        public void Apply(AuthorPose p)
        {
            foreach (var pair in bindLocal) pair.Key.localRotation = pair.Value;
            hips.localPosition = hipsBindLocal; hips.position = hipsBind + World(p.V[AuthorPose.HipsOff]);
            var dHips = Fk(HumanBodyBones.Hips, Quaternion.identity, p.V[AuthorPose.HipsRot]);
            var dSpine = Fk(HumanBodyBones.Spine, dHips, p.V[AuthorPose.Spine]);
            var dChest = Fk(HumanBodyBones.Chest, dSpine, p.V[AuthorPose.Chest]);
            var dUpper = Fk(HumanBodyBones.UpperChest, dChest, p.V[AuthorPose.UpperChest]);
            var dNeck = Fk(HumanBodyBones.Neck, dUpper, p.V[AuthorPose.Neck]);
            Fk(HumanBodyBones.Head, dNeck, p.V[AuthorPose.Head]);
            Arm(dUpper, p, -1, HumanBodyBones.LeftShoulder, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, AuthorPose.LShoulder);
            Arm(dUpper, p, 1, HumanBodyBones.RightShoulder, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, AuthorPose.RShoulder);
            Leg(p, -1, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, leftAnkle, AuthorPose.LFoot);
            Leg(p, 1, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes, rightAnkle, AuthorPose.RFoot);
        }
        private void Arm(Quaternion chest, AuthorPose p, float side, HumanBodyBones shoulderBone, HumanBodyBones upperBone, HumanBodyBones lowerBone, HumanBodyBones handBone, int index)
        {
            Fk(shoulderBone, chest, p.V[index], side);
            Transform upper = Bone(upperBone), lower = Bone(lowerBone), hand = Bone(handBone);
            var target = upper.position + World(p.V[index + 1], side);
            TwoBone(upper, lower, hand, target, World(p.V[index + 2], side), F);
            // Pronacion/supinacion: x = antebrazo izquierdo, y = derecho; positivo lleva el pulgar hacia arriba con el antebrazo al frente.
            var twist = side < 0 ? p.V[AuthorPose.Twist].x : p.V[AuthorPose.Twist].y;
            lower.rotation = Quaternion.AngleAxis(twist * side, (hand.position - lower.position).normalized) * lower.rotation;
            var forearm = lower.rotation * Quaternion.Inverse(bindWorld[lower]);
            hand.rotation = forearm * Rot(p.V[index + 3], side) * bindWorld[hand];
        }
        private void Leg(AuthorPose p, float side, HumanBodyBones upperBone, HumanBodyBones lowerBone, HumanBodyBones footBone, HumanBodyBones toesBone, Vector3 ankle, int index)
        {
            Transform upper = Bone(upperBone), lower = Bone(lowerBone), foot = Bone(footBone), toes = Bone(toesBone);
            // La pose de enlace abre mucho las piernas: el apoyo neutro se lleva bajo la cadera.
            var neutral = ankle - R * Vector3.Dot(ankle - hipsBind, R) + R * (side * StanceHalfWidth);
            var offset = p.V[index]; var target = neutral + R * offset.x + U * offset.y + F * offset.z;
            TwoBone(upper, lower, foot, target, World(p.V[index + 2], side), -F);
            var euler = p.V[index + 1]; foot.rotation = Rot(euler, side) * bindWorld[foot];
            // Con el talon levantado los dedos permanecen apoyados.
            if (toes != null) toes.rotation = Rot(new Vector3(Mathf.Min(euler.x, 0) * .0f + (euler.x > 0 ? 0 : euler.x), euler.y, euler.z), side) * bindWorld[toes];
        }
        // Coloca la articulacion media hacia el polo y orienta el eje de bisagra anatomico: el antebrazo flexiona hacia el frente y la tibia hacia atras.
        private void TwoBone(Transform a, Transform b, Transform c, Vector3 target, Vector3 pole, Vector3 bindFlex)
        {
            a.rotation = bindWorld[a]; b.rotation = bindWorld[b];
            float l1 = (b.position - a.position).magnitude, l2 = (c.position - b.position).magnitude;
            var to = target - a.position; var d = Mathf.Clamp(to.magnitude, Mathf.Abs(l1 - l2) + .005f, (l1 + l2) * .995f); var dir = to.normalized;
            var cos = (l1 * l1 + d * d - l2 * l2) / (2 * l1 * d); var sin = Mathf.Sqrt(Mathf.Max(0, 1 - cos * cos));
            var perpendicular = pole - dir * Vector3.Dot(pole, dir); if (perpendicular.sqrMagnitude < 1e-6f) perpendicular = Vector3.Cross(dir, R); perpendicular.Normalize();
            var middle = a.position + dir * (l1 * cos) + perpendicular * (l1 * sin); var end = a.position + dir * d;
            var bindDirection = (b.position - a.position).normalized; var bindHinge = Vector3.Cross(bindDirection, bindFlex).normalized;
            var newDirection = (middle - a.position).normalized; var newHinge = Vector3.Cross(newDirection, end - middle).normalized;
            a.rotation = Quaternion.LookRotation(newDirection, newHinge) * Quaternion.Inverse(Quaternion.LookRotation(bindDirection, bindHinge)) * bindWorld[a];
            b.rotation = Quaternion.FromToRotation(c.position - b.position, end - b.position) * b.rotation;
        }
        private static readonly string[] Fingers = { "Thumb", "Index", "Middle", "Ring", "Little" };
        public HumanPose Read(Vector3 curl)
        {
            handler.GetHumanPose(ref human);
            for (var i = 0; i < HumanTrait.MuscleCount; i++)
            {
                var name = HumanTrait.MuscleName[i]; var amount = name.StartsWith("Left ") ? curl.x : curl.y;
                foreach (var finger in Fingers)
                    if (name.Contains(" " + finger + " "))
                        human.muscles[i] = name.EndsWith("Spread") ? Mathf.Lerp(.1f, -.3f, amount) : Mathf.Lerp(.55f, finger == "Thumb" ? -.35f : -.8f, amount);
            }
            return human;
        }
        public static string CurveName(string muscle)
        {
            foreach (var finger in Fingers)
            {
                var token = " " + finger + " "; var at = muscle.IndexOf(token, StringComparison.Ordinal);
                if (at > 0) return muscle.Substring(0, at) + "Hand." + finger + "." + muscle.Substring(at + token.Length);
            }
            return muscle;
        }
        public string Diagnose(AuthorPose p)
        {
            string Points() => "LF=" + Bone(HumanBodyBones.LeftFoot).position.ToString("F2") + " RF=" + Bone(HumanBodyBones.RightFoot).position.ToString("F2") + " LK=" + Bone(HumanBodyBones.LeftLowerLeg).position.ToString("F2") + " LH=" + Bone(HumanBodyBones.LeftHand).position.ToString("F2") + " LE=" + Bone(HumanBodyBones.LeftLowerArm).position.ToString("F2") + " hips=" + hips.position.ToString("F2");
            Apply(p); var authored = Points(); var h = Read(p.V[AuthorPose.Curl]);
            foreach (var pair in bindLocal) pair.Key.localRotation = pair.Value; hips.localPosition = hipsBindLocal;
            handler.SetHumanPose(ref h); return "authored " + authored + " || roundtrip " + Points();
        }        public void Dispose() { handler.Dispose(); Object.DestroyImmediate(Instance); }

        // Muestrea la funcion de pose a 30 fps y guarda curvas musculares + raiz. Sin movimiento de raiz: el agente desplaza al actor.
        public AnimationClip Bake(string path, float duration, bool loop, Func<float, AuthorPose> pose)
        {
            var frames = Mathf.Max(2, Mathf.RoundToInt(duration * 30)); var muscles = HumanTrait.MuscleCount;
            var keys = new Keyframe[muscles + 7][]; for (var i = 0; i < keys.Length; i++) keys[i] = new Keyframe[frames + 1];
            var last = Quaternion.identity;
            for (var f = 0; f <= frames; f++)
            {
                var t = f / (float)frames; var p = pose(loop && f == frames ? 0 : t); Apply(p); var h = Read(p.V[AuthorPose.Curl]); var time = t * duration;
                for (var m = 0; m < muscles; m++) keys[m][f] = new Keyframe(time, h.muscles[m]);
                var q = h.bodyRotation; if (f > 0 && Quaternion.Dot(q, last) < 0) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); last = q;
                var root = new[] { h.bodyPosition.x, h.bodyPosition.y, h.bodyPosition.z, q.x, q.y, q.z, q.w };
                for (var r = 0; r < 7; r++) keys[muscles + r][f] = new Keyframe(time, root[r]);
            }
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); } else clip.ClearCurves();
            clip.frameRate = 30;
            var rootNames = new[] { "RootT.x", "RootT.y", "RootT.z", "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };
            for (var i = 0; i < keys.Length; i++)
            {
                var curve = new AnimationCurve(keys[i]); for (var k = 0; k < curve.length; k++) curve.SmoothTangents(k, 0);
                var name = i < muscles ? CurveName(HumanTrait.MuscleName[i]) : rootNames[i - muscles];
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), name), curve);
            }
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop; settings.loopBlend = false; settings.stopTime = duration;
            settings.loopBlendOrientation = settings.loopBlendPositionY = settings.loopBlendPositionXZ = true;
            settings.keepOriginalOrientation = settings.keepOriginalPositionY = settings.keepOriginalPositionXZ = true; settings.heightFromFeet = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings); EditorUtility.SetDirty(clip); return clip;
        }
    }
}
