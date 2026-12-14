using UnityEngine;
namespace Aethernia
{
    // Presentation-only: the hand controls position; the staff keeps a readable upright casting grip.
    [DefaultExecutionOrder(920)]
    public sealed class HumanoidStaffGrip:MonoBehaviour
    {
        [SerializeField]private Animator animator;
        [SerializeField]private CharacterVisualModel model;
        [SerializeField]private Transform socket;
        public Transform Socket=>socket;
        public void Configure(Animator rig,CharacterVisualModel owner,Transform anchor){animator=rig;model=owner;socket=anchor;}
        public bool ApplyGrip()
        {
            if(animator==null||model==null||socket==null||!animator.isInitialized||!model.AnyWeaponVisible)return false;
            var palm=animator.GetBoneTransform(HumanBodyBones.RightHand);var finger=animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
            if(palm==null)return false;socket.position=finger!=null?Vector3.Lerp(palm.position,finger.position,.60f):palm.position;
            // Existing cast clips rotate the wrist for empty-hand magic. Avoid inverting a 1.7m staff.
            socket.rotation=Quaternion.LookRotation(model.transform.forward,model.transform.up)*Quaternion.Euler(0,0,-6);
            return true;
        }
        private void LateUpdate()=>ApplyGrip();
    }
}
