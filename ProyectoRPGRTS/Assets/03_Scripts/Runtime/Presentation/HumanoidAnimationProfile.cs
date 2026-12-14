using UnityEngine;

namespace Aethernia
{
    public enum CharacterMotion { Idle, Walk, Run, Attack, Defend, Hit, Defeat }

    public enum CharacterContextMotion { Crouch, Interact, TurnLeft, TurnRight }

    [CreateAssetMenu(menuName = "Aethernia/Humanoid Animation Profile")]
    public sealed class HumanoidAnimationProfile : ScriptableObject
    {
        public RuntimeAnimatorController Controller;
        public AnimationClip Idle, Walk, Run, Attack, Defend, Hit, Defeat;
        // Optional presentation clips; existing seven-motion contracts remain compatible.
        public AnimationClip Crouch, Interact, TurnLeft, TurnRight;
        public AnimationClip ContextClip(CharacterContextMotion motion)
        {
            switch (motion)
            {
                case CharacterContextMotion.Crouch: return Crouch;
                case CharacterContextMotion.Interact: return Interact;
                case CharacterContextMotion.TurnLeft: return TurnLeft;
                case CharacterContextMotion.TurnRight: return TurnRight;
                default: return null;
            }
        }
        [Min(.1f)] public float RunSpeed = 3.8f;
        public bool AllowGenericClips;
        public bool UseGaitRate;
        public bool RetargetStride;
        [Min(.1f)] public float ReferenceHumanScale = 1f;
        [Min(.1f)] public float WalkReferenceSpeed = 1.4f, RunReferenceSpeed = 3.5f;
        public AnimationClip Clip(CharacterMotion motion)
        {
            switch (motion)
            {
                case CharacterMotion.Idle: return Idle;
                case CharacterMotion.Walk: return Walk;
                case CharacterMotion.Run: return Run;
                case CharacterMotion.Attack: return Attack;
                case CharacterMotion.Defend: return Defend;
                case CharacterMotion.Hit: return Hit;
                default: return Defeat;
            }
        }
        public bool HasClip(CharacterMotion motion)
        { var clip = Clip(motion); return clip != null && !clip.legacy && (clip.humanMotion || AllowGenericClips) && !clip.empty; }
    }
}
