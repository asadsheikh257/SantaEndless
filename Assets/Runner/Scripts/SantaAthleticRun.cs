using UnityEngine;

namespace SantaEndlessRunner
{
    // Retain the authored speed blend. Never force the knees, ankles or toes to
    // reach a world-space anchor; the retargeted run clip owns their rotations.
    [DefaultExecutionOrder(50)]
    public sealed class SantaAthleticRun : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("SantaRunSpeed");
        public float leftAnkleHeight=.095f,rightAnkleHeight=.095f;
        [Tooltip("Small sole envelopes fitted from the dressed boots, in each named bone's local space.")]
        public Vector3[] leftHeelSole,rightHeelSole,leftToeSole,rightToeSole;
        D3Controller controller;
        Animator animator;
        Transform leftFoot,rightFoot,leftToe,rightToe;
        bool supportsSpeed;
        void Awake()
        {
            controller=GetComponent<D3Controller>();
            var manager=GetComponent<D3AnimationManager>(); animator=manager?manager.m_Animator:null;
            if (!animator) return;
            foreach(var parameter in animator.parameters)
                if(parameter.nameHash==Speed && parameter.type==AnimatorControllerParameterType.Float) supportsSpeed=true;
            if (!animator.isHuman) return;
            leftFoot=animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot=animator.GetBoneTransform(HumanBodyBones.RightFoot);
            leftToe=animator.GetBoneTransform(HumanBodyBones.LeftToes);
            rightToe=animator.GetBoneTransform(HumanBodyBones.RightToes);
        }
        void Update()
        {
            var a=D3GameAttribute.gameAttribute;
            if(supportsSpeed && animator && controller && D3Controller.instace==controller && a && a.isPlaying && !a.pause)
                animator.SetFloat(Speed,controller.speedMove,.12f,Time.deltaTime);
        }
        static float Lowest(Transform bone,Vector3[] points,float low)
        {
            if(bone && points!=null) foreach(var point in points) low=Mathf.Min(low,bone.TransformPoint(point).y);
            return low;
        }
        // Small whole-visual correction only; does not affect the controller,
        // root motion, joint angles, collider, camera, or equipment.
        public float SoleLift()
        {
            if(!leftFoot || !rightFoot) return 0;
            float low=Lowest(leftFoot,leftHeelSole,float.PositiveInfinity);
            low=Lowest(rightFoot,rightHeelSole,low);
            low=Lowest(leftToe,leftToeSole,low);
            low=Lowest(rightToe,rightToeSole,low);
            if(float.IsInfinity(low) || float.IsNaN(low)) return 0;
            return Mathf.Clamp(transform.position.y-.022f-low,0,.035f);
        }
    }
}
