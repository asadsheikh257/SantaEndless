using UnityEngine;

namespace SantaEndlessRunner
{
    // Phase-aligned native clips supply the body motion and action blends.
    // One bounded leg pass fits the dressed boots to actual distance per cycle.
    [DefaultExecutionOrder(50)]
    public sealed class SantaAthleticRun : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("SantaRunSpeed");
        public float leftAnkleHeight=.095f,rightAnkleHeight=.095f;
        [Tooltip("Small sole envelopes fitted from the dressed boots, in each named bone's local space.")]
        public Vector3[] leftHeelSole,rightHeelSole,leftToeSole,rightToeSole;
        [SerializeField] Quaternion leftFootRest, rightFootRest, leftToeRest, rightToeRest;
        [SerializeField] float leftLane = -.0996f, rightLane = .0996f;
        D3Controller controller;
        Animator animator;
        Transform leftFoot,rightFoot,leftToe,rightToe;
        Transform leftHip,rightHip,leftKnee,rightKnee;
        bool supportsSpeed;
        float previousPhase, previousZ, travel;
        int previousFrame = -2;
        int resumedFrame = -10;
        float runBlend;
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
            leftHip=animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            rightHip=animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftKnee=animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightKnee=animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
        }
        void Update()
        {
            var a=D3GameAttribute.gameAttribute;
            if(supportsSpeed && animator && controller && D3Controller.instace==controller && a && a.isPlaying && !a.pause)
                animator.SetFloat(Speed,controller.speedMove,.12f,Time.deltaTime);
        }
        static Quaternion Segment(Vector3 from, Vector3 to, Vector3 lateral)
        {
            Vector3 x=(from-to).normalized;
            Vector3 z=Vector3.ProjectOnPlane(lateral,x).normalized;
            return Quaternion.LookRotation(z,Vector3.Cross(z,x));
        }

        internal void ResumeGroundContact(AnimatorStateInfo state)
        {
            previousPhase=state.normalizedTime;
            previousZ=transform.position.z;
            resumedFrame=Time.frameCount;
        }

        internal void FitGroundContact(AnimatorStateInfo state,float weight=1f)
        {
            if (!leftFoot || !rightFoot || leftHeelSole == null || leftHeelSole.Length == 0) return;
            float phase=state.normalizedTime;
            float step=phase-previousPhase, distance=transform.position.z-previousZ;
            bool continuous=previousFrame==Time.frameCount-1 ||
                (travel>0 && Time.frameCount-resumedFrame<=1);
            previousPhase=phase; previousZ=transform.position.z; previousFrame=Time.frameCount;
            if (!continuous)
            {
                runBlend=0;
                travel=controller.speedMove/Mathf.Lerp(2.5f,4.2f,Mathf.InverseLerp(7,18,controller.speedMove));
            }
            else if(step>.001f && step<.35f && distance>0f)
                travel=Mathf.Lerp(travel,Mathf.Clamp(distance/step,1.5f,5.5f),.25f);
            runBlend=Mathf.MoveTowards(runBlend,1,Time.deltaTime/.10f);
            float reach=Mathf.Lerp(.235f,.26f,Mathf.InverseLerp(7f,18f,controller.speedMove));
            FitLeg(phase-.33f,reach,leftHip,leftKnee,leftFoot,leftToe,leftFootRest,leftToeRest,leftLane,leftHeelSole,leftToeSole,weight);
            FitLeg(phase-.83f,reach,rightHip,rightKnee,rightFoot,rightToe,rightFootRest,rightToeRest,rightLane,rightHeelSole,rightToeSole,weight);
        }

        void FitLeg(float phase,float reach,Transform hip,Transform knee,Transform foot,Transform toe,
            Quaternion footRest,Quaternion toeRest,float lane,Vector3[] heelPoints,Vector3[] toePoints,float weight)
        {
            float p=Mathf.Repeat(phase+.5f,1)-.5f;
            float half=reach/travel;
            float z,lift,pitch;
            if(Mathf.Abs(p)<=half)
            {
                float u=Mathf.InverseLerp(-half,half,p);
                z=-p*travel;lift=0;
                pitch=-8*(1-Mathf.SmoothStep(0,1,u*3))+20*Mathf.SmoothStep(0,1,(u-.64f)/.36f);
            }
            else
            {
                float t=Mathf.InverseLerp(half,1-half,p<0?p+1:p);
                // Match the stance velocity at both boundaries. The short
                // exponential easing keeps the swing within the boot's reach.
                float slope=travel*(1-2*half);
                z=Mathf.Lerp(-reach,reach,Mathf.SmoothStep(0,1,t))
                    +slope*((1-t)*Mathf.Exp(-(1-t)/.034f)-t*Mathf.Exp(-t/.034f));
                lift=Mathf.Lerp(.155f,.19f,Mathf.InverseLerp(7f,18f,controller.speedMove))*Mathf.Sin(Mathf.PI*t);
                pitch=Mathf.Lerp(20,-8,Mathf.SmoothStep(0,1,t))+17*Mathf.Sin(2*Mathf.PI*t);
            }
            Quaternion h0=hip.localRotation,k0=knee.localRotation,f0=foot.localRotation,t0=toe.localRotation;
            Quaternion turn=transform.rotation*Quaternion.AngleAxis(pitch,Vector3.right);
            Quaternion qFoot=turn*footRest,qToe=turn*toeRest;
            Vector3 localToe=foot.InverseTransformPoint(toe.position);
            float sole=float.PositiveInfinity;
            foreach(var point in heelPoints) sole=Mathf.Min(sole,(qFoot*point).y);
            foreach(var point in toePoints) sole=Mathf.Min(sole,(qFoot*localToe+qToe*point).y);
            Vector3 target=transform.TransformPoint(new Vector3(lane,-.026f-sole+lift,z));
            Vector3 h=hip.position, d=target-h;
            float a=Vector3.Distance(h,knee.position), b=Vector3.Distance(knee.position,foot.position);
            float maximum=(a+b)*.994f,minimum=(a+b)*.48f;
            // Keep the support height first if horizontal reach is limited.
            float horizontal=maximum*maximum-d.x*d.x-d.y*d.y;
            if(horizontal>0) d.z=Mathf.Clamp(d.z,-Mathf.Sqrt(horizontal),Mathf.Sqrt(horizontal));
            if(d.magnitude<minimum) d.y=-Mathf.Sqrt(Mathf.Max(.001f,minimum*minimum-d.x*d.x-d.z*d.z));
            float length=Mathf.Clamp(d.magnitude,minimum,maximum);
            if(length<.01f || d.sqrMagnitude<.000001f) return;
            Vector3 axis=d.normalized;
            Vector3 bend=Vector3.ProjectOnPlane(transform.forward+Mathf.Sign(lane)*.07f*transform.right,axis).normalized;
            float along=(a*a-b*b+length*length)/(2*length);
            Vector3 joint=h+axis*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            hip.rotation=Segment(h,joint,transform.right);
            knee.rotation=Segment(knee.position,h+axis*length,transform.right);
            foot.rotation=qFoot; toe.rotation=qToe;
            float blend=runBlend*weight;
            if(blend<1)
            {
                hip.localRotation=Quaternion.Slerp(h0,hip.localRotation,blend);
                knee.localRotation=Quaternion.Slerp(k0,knee.localRotation,blend);
                foot.localRotation=Quaternion.Slerp(f0,foot.localRotation,blend);
                toe.localRotation=Quaternion.Slerp(t0,toe.localRotation,blend);
            }
        }
    }
}
