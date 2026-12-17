using UnityEngine;

namespace SantaEndless.Gifts
{
    [RequireComponent(typeof(Animator))]
    public sealed class GiftActor : MonoBehaviour
    {
        [Tooltip("In front of the actor root, independent of both IK chains.")]
        public Transform carry;
        public Transform gaze;
        public GameObject alternate;
        public bool faceTarget = true;
        [Range(0,1)] public float wristRotation = 1f;
        Animator anim;
        Transform left, right;
        float leftWeight, rightWeight;
        Vector3 offset;
        public Animator Rig => anim ? anim : (anim = GetComponent<Animator>());

        public void Initialize()
        {
            Rig.applyRootMotion = false;
            Rig.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Rig.updateMode = GiftTiming.Recording ? AnimatorUpdateMode.Normal : AnimatorUpdateMode.UnscaledTime;
        }
        public void Speed(float value) { Rig.speed = value; }
        public void Play(string state, float fade = .17f)
        {
            Rig.CrossFadeInFixedTime(Animator.StringToHash("Base Layer." + state), fade, 0, 0f);
        }
        public void Pose(Transform l, float lw, Transform r, float rw, Vector3 rightOffset)
        {
            left = l; leftWeight = lw; right = r; rightWeight = rw; offset = rightOffset;
        }

        void OnAnimatorIK(int layer)
        {
            if (layer != 0) return; // Enable IK Pass on the base layer of each delivery Animator.
            Set(AvatarIKGoal.LeftHand, left, leftWeight, Vector3.zero);
            Set(AvatarIKGoal.RightHand, right, rightWeight, offset);
            Rig.SetLookAtWeight(faceTarget && gaze ? .64f : 0f, .15f, .75f, .5f, .55f);
            if (faceTarget && gaze) Rig.SetLookAtPosition(gaze.position);
        }
        void Set(AvatarIKGoal side, Transform target, float weight, Vector3 shift)
        {
            float w = target ? Mathf.Clamp01(weight) : 0f;
            Rig.SetIKPositionWeight(side, w);
            Rig.SetIKRotationWeight(side, w * wristRotation);
            if (w <= 0f) return;
            Rig.SetIKPosition(side, target.position + shift);
            Rig.SetIKRotation(side, target.rotation);
        }
    }
}
