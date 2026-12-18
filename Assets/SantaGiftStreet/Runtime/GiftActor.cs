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
        [Tooltip("Markers on the actual hand bones at the load-bearing skin surface. +Y is the palm normal, +Z follows the fingers.")]
        public Transform leftPad, rightPad;
        public Transform rightStrikePad;
        [Tooltip("Independent fitted free-palm targets keep the dressed cuffs outside the coat when a grip releases.")]
        public Transform restLeft, restRight;
        [Range(0f, 1f)] public float elbowWeight = .65f;
        [Tooltip("Right elbow pole relative to the upper arm in actor axes, in world metres. X mirrors for the left arm.")]
        public Vector3 elbowPole = new Vector3(.25f, -.31f, -.035f);
        [Tooltip("Out, down and back for the free approach. Values are positive distances in metres.")]
        public Vector3 clearance = new Vector3(.084f, .079f, .027f);
        [Tooltip("Additional palm-surface offsets for the walk pose, in metres. Fitted from the dressed hand vertices.")]
        public Vector2 walkPalmOffset;
        Transform leftArm, rightArm, leftBone, rightBone;
        bool palmLeft, palmRight;
        bool rightStrike;
        Vector3 leftOffset;
        Quaternion leftGoalFrame, rightGoalFrame;
        bool goalFramesReady;
        bool pendingGoalFrames;
        Quaternion pendingLeftGoal, pendingRightGoal;
        Animator anim;
        Transform left, right;
        GiftReach leftReach, rightReach;
        bool delivering;
        internal float LastKnock { get; private set; }
        Vector3 focus;
        float attention;
        float leftWeight, rightWeight;
        Vector3 offset;
        public Animator Rig => anim ? anim : (anim = GetComponent<Animator>());

        public void Initialize()
        {
            delivering = false;
            goalFramesReady = false;
            leftArm = Rig.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightArm = Rig.GetBoneTransform(HumanBodyBones.RightUpperArm);
            leftBone = Rig.GetBoneTransform(HumanBodyBones.LeftHand);
            rightBone = Rig.GetBoneTransform(HumanBodyBones.RightHand);
            Rig.applyRootMotion = false;
            Rig.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Rig.updateMode = GiftTiming.Recording ? AnimatorUpdateMode.Normal : AnimatorUpdateMode.UnscaledTime;
        }
        public void Speed(float value) { Rig.speed = value; }
        public void Play(string state, float fade = .17f)
        {
            Rig.CrossFadeInFixedTime(Animator.StringToHash("Base Layer." + state), fade, 0, 0f);
        }
        public void Pose(Transform l, float lw, Transform r, float rw, Vector3 rightOffset,
            bool fitLeft = false, bool fitRight = false, Vector3 supportShift = default, bool strike = false)
        {
            delivering = false;
            rightStrike = strike;
            palmLeft = fitLeft; palmRight = fitRight; leftOffset = supportShift;
            left = l; leftWeight = lw; right = r; rightWeight = rw; offset = rightOffset;
        }

        internal void Deliver(GiftParcel gift, Present kind, Transform strike, Vector3 retreat, float lastKnock, float time)
        {
            leftReach ??= new GiftReach(this, true);
            rightReach ??= new GiftReach(this, false);
            delivering = true;
            LastKnock = lastKnock;
            leftReach.Target(gift,kind,strike,retreat,time);
            rightReach.Target(gift,kind,strike,retreat,time);
            bool donor = rightStrikePad;
            float look = donor ? 0 : GiftTiming.Ease(time,4.52f,5.65f)-GiftTiming.Ease(time,8.36f,9.24f);
            focus = Vector3.Lerp(gaze ? gaze.position : gift.transform.position, gift.transform.position,look);
            attention = gaze && faceTarget ? (donor ? .64f : .73f) : 0;
        }

        void OnAnimatorIK(int layer)
        {
            if (layer != 0) return; // Enable IK Pass on the base layer of each delivery Animator.
            if (!goalFramesReady && leftPad && rightPad)
            {
                // Capture the goal and its matching evaluated bone in the same
                // frame. Transform reads in this callback can still hold the
                // previous solved pose on a newly enabled imported Avatar.
                pendingLeftGoal = Rig.GetIKRotation(AvatarIKGoal.LeftHand);
                pendingRightGoal = Rig.GetIKRotation(AvatarIKGoal.RightHand);
                Rig.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0);
                Rig.SetIKPositionWeight(AvatarIKGoal.RightHand, 0);
                Rig.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0);
                Rig.SetIKRotationWeight(AvatarIKGoal.RightHand, 0);
                pendingGoalFrames = true;
                return;
            }
            if (delivering)
            {
                leftReach.Guide(leftGoalFrame);
                rightReach.Guide(rightGoalFrame);
                Rig.SetLookAtWeight(attention,.14f,.78f,.45f,.55f);
                if (attention > 0) Rig.SetLookAtPosition(focus);
                return;
            }
            Set(AvatarIKGoal.LeftHand, left, leftWeight, leftOffset);
            Set(AvatarIKGoal.RightHand, right, rightWeight, offset);
            Rig.SetLookAtWeight(faceTarget && gaze ? .64f : 0f, .15f, .75f, .5f, .55f);
            if (faceTarget && gaze) Rig.SetLookAtPosition(gaze.position);
        }
        void LateUpdate()
        {
            if (!pendingGoalFrames)
            {
                if (delivering)
                {
                    leftReach.Finish();
                    rightReach.Finish();
                }
                return;
            }
            leftGoalFrame = Quaternion.Inverse(leftBone.rotation) * pendingLeftGoal;
            rightGoalFrame = Quaternion.Inverse(rightBone.rotation) * pendingRightGoal;
            goalFramesReady = true;
            pendingGoalFrames = false;
        }
        public void EvaluateInitialPose()
        {
            // A newly instantiated actor has not completed its first animation
            // loop yet. Resolve calibration and support before the cover opens.
            Rig.Update(0f);
            LateUpdate();
            Rig.Update(0f);
            LateUpdate();
        }
        void Set(AvatarIKGoal side, Transform target, float weight, Vector3 shift)
        {
            bool isLeft = side == AvatarIKGoal.LeftHand;
            AvatarIKHint hint = isLeft ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;
            float u = target ? Mathf.Clamp01(weight) : 0f;
            bool fit = isLeft ? palmLeft : palmRight;
            float w = fit ? GiftTiming.GripWeight(u) : u;
            Transform free=isLeft?restLeft:restRight;
            bool fallback=free&&leftPad&&rightPad&&goalFramesReady;
            Vector3 freePosition=Vector3.zero;Quaternion freeRotation=Quaternion.identity;
            if(fallback){
                var pad=isLeft?leftPad:rightPad;var wrist=isLeft?leftBone:rightBone;
                var bone=free.rotation*Quaternion.Inverse(pad.localRotation);
                freePosition=free.position-bone*Vector3.Scale(pad.localPosition,wrist.lossyScale);
                freeRotation=bone*(isLeft?leftGoalFrame:rightGoalFrame);
            }
            Rig.SetIKHintPositionWeight(hint, fallback?elbowWeight:fit?w*elbowWeight:0f);
            if (w <= 0f && !fallback)
            {
                Rig.SetIKPositionWeight(side, 0f);
                Rig.SetIKRotationWeight(side, 0f);
                return;
            }

            Vector3 p = target?target.position + shift:freePosition;
            Quaternion q = target?target.rotation:freeRotation;
            if (fit)
            {
                bool striking = !isLeft && rightStrike;
                Transform pad = isLeft ? leftPad : striking ? rightStrikePad : rightPad;
                Transform wrist = isLeft ? leftBone : rightBone;
                Transform upper = isLeft ? leftArm : rightArm;
                float sign = isLeft ? -1f : 1f;
                // The goal-to-bone frame is calibrated once before IK. Reusing
                // a previously solved wrist here would feed IK back into itself.
                Quaternion boneRotation = q * Quaternion.Inverse(pad.localRotation);
                p -= boneRotation * Vector3.Scale(pad.localPosition, wrist.lossyScale);
                q = boneRotation * (isLeft ? leftGoalFrame : rightGoalFrame);
                float walking = Rig.GetCurrentAnimatorStateInfo(0).shortNameHash == Animator.StringToHash("Walk") ? 1f : 0f;
                if (Rig.IsInTransition(0))
                {
                    float next = Rig.GetNextAnimatorStateInfo(0).shortNameHash == Animator.StringToHash("Walk") ? 1f : 0f;
                    walking = Mathf.Lerp(walking, next, Mathf.Clamp01(Rig.GetAnimatorTransitionInfo(0).normalizedTime));
                }
                if (!striking) p -= target.up * (walking * (isLeft ? walkPalmOffset.x : walkPalmOffset.y));
                float exit = GiftTiming.GripExit(u);
                // Lower the palm before pulling it sideways past the edge.
                Vector3 arc = new Vector3(sign * clearance.x * exit * exit,
                    -clearance.y * (2f - exit) * exit, -clearance.z * exit);
                if (!striking) p += transform.rotation * arc;
                Vector3 pole = new Vector3(sign * elbowPole.x, elbowPole.y, elbowPole.z);
                Rig.SetIKHintPosition(hint, upper.position + transform.rotation * pole);
            }
            if(fallback){p=Vector3.Lerp(freePosition,p,w);q=Quaternion.Slerp(freeRotation,q,w);var upper=isLeft?leftArm:rightArm;var pole=new Vector3(isLeft?-elbowPole.x:elbowPole.x,elbowPole.y,elbowPole.z);Rig.SetIKHintPosition(hint,upper.position+transform.rotation*pole);}
            Rig.SetIKPositionWeight(side, fallback?1:w);
            Rig.SetIKRotationWeight(side, fallback?1:fit?w:w*wristRotation);
            Rig.SetIKPosition(side, p);
            Rig.SetIKRotation(side, q);
        }
    }
}
