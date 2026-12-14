using System;
using System.Linq;
using UnityEngine;
namespace Aethernia
{
    // Stores finger rotations only. Locomotion, root motion and weapon sockets keep their existing owners.
    [DefaultExecutionOrder(900)]
    public sealed class HumanoidEquipmentGrip : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private CharacterVisualModel model;
        [SerializeField] private Transform[] fingers=Array.Empty<Transform>();
        [SerializeField] private Quaternion[] closedRotations=Array.Empty<Quaternion>();
        public void Configure(Animator rig,CharacterVisualModel owner,bool shield)
        {
            animator=rig;model=owner;
            if(rig==null||!rig.isInitialized||rig.avatar==null||!rig.avatar.isHuman||!rig.avatar.isValid)return;
            var bones=rig.transform.GetComponentsInChildren<Transform>(true);
            var positions=bones.Select(t=>t.localPosition).ToArray();
            var rotations=bones.Select(t=>t.localRotation).ToArray();
            var chosen=Enumerable.Range((int)HumanBodyBones.LeftThumbProximal,
                (int)HumanBodyBones.RightLittleDistal-(int)HumanBodyBones.LeftThumbProximal+1)
                .Where(i=>shield||i>=(int)HumanBodyBones.RightThumbProximal)
                .Select(i=>rig.GetBoneTransform((HumanBodyBones)i)).Where(t=>t!=null).ToArray();
            using(var handler=new HumanPoseHandler(rig.avatar,rig.transform))
            {
                var pose=new HumanPose();handler.GetHumanPose(ref pose);
                for(int i=0;i<HumanTrait.MuscleName.Length;i++)
                {
                    var n=HumanTrait.MuscleName[i];
                    if(n.EndsWith("Stretched")&&(n.StartsWith("Right ")||shield&&n.StartsWith("Left ")))
                        pose.muscles[i]=n.Contains("Thumb")?-.25f:-.65f;
                }
                handler.SetHumanPose(ref pose);
                fingers=chosen;closedRotations=chosen.Select(t=>t.localRotation).ToArray();
            }
            // Humanoid roundtrips can alter native nonstandard rigs. Retain only the finger result.
            for(int i=0;i<bones.Length;i++){bones[i].localPosition=positions[i];bones[i].localRotation=rotations[i];}
        }
        public bool ApplyGrip()
        {
            if(model==null||!model.AnyWeaponVisible||animator==null||!animator.enabled||
                fingers.Length==0||fingers.Length!=closedRotations.Length)return false;
            for(int i=0;i<fingers.Length;i++)if(fingers[i]!=null)fingers[i].localRotation=closedRotations[i];
            return true;
        }
        private void LateUpdate()=>ApplyGrip();
    }
}
