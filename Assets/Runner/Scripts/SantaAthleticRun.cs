using UnityEngine;

namespace SantaEndlessRunner
{
    // Santa's normal Rum branch only. No root motion, controller movement or action timers.
    [DefaultExecutionOrder(50)]
    public sealed class SantaAthleticRun : MonoBehaviour
    {
        static readonly int Speed=Animator.StringToHash("SantaRunSpeed"),Run=Animator.StringToHash("Rum");
        public float leftAnkleHeight=.095f,rightAnkleHeight=.095f;
        [Tooltip("Small sole envelopes fitted from the approved dressed boots, in each named bone's local space.")]
        public Vector3[] leftHeelSole,rightHeelSole,leftToeSole,rightToeSole;
        D3Controller controller;
        Animator animator;
        Leg left,right;
        int lastFrame=-10;
        sealed class Leg
        {
            public Transform hip,knee,ankle,toe;
            public bool planted;
            public Vector3 anchor;
            public Quaternion rotation;
            readonly Vector3[] heelPoints,toePoints;
            public Leg(Animator a,bool l,Vector3[] heel,Vector3[] tip){hip=a.GetBoneTransform(l?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);knee=a.GetBoneTransform(l?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);ankle=a.GetBoneTransform(l?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);toe=a.GetBoneTransform(l?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);heelPoints=heel;toePoints=tip;}
            float Lowest(){float low=float.PositiveInfinity;if(heelPoints!=null)foreach(var point in heelPoints)low=Mathf.Min(low,ankle.TransformPoint(point).y);if(toe&&toePoints!=null)foreach(var point in toePoints)low=Mathf.Min(low,toe.TransformPoint(point).y);return low;}
            void Goal(Vector3 target,Vector3 forward){
                Vector3 h=hip.position,k=knee.position,f=ankle.position,delta=target-h;float upper=(k-h).magnitude,lower=(f-k).magnitude,distance=delta.magnitude;
                if(distance<Mathf.Abs(upper-lower)+.001f)return;
                // At toe-off the ankle follows the reachable arc instead of
                // snapping back to the uncorrected pose or stretching a bone.
                float limit=(upper+lower)*.992f;if(distance>limit){distance=limit;delta=delta.normalized*distance;}
                Vector3 axis=delta/distance,bend=Vector3.ProjectOnPlane(k-h,axis);if(bend.sqrMagnitude<.000001f)bend=Vector3.ProjectOnPlane(forward,axis);
                float along=(upper*upper-lower*lower+distance*distance)/(2*distance);Vector3 joint=axis*along+bend.normalized*Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));var orientation=ankle.rotation;
                hip.rotation=Quaternion.FromToRotation(k-h,joint)*hip.rotation;knee.rotation=Quaternion.FromToRotation(ankle.position-knee.position,delta-joint)*knee.rotation;ankle.rotation=orientation;
            }
            public void Solve(float phase,float height,Vector3 root,Vector3 forward)
            {
                // Brief sprint support, with free heel recovery and flight between contacts.
                const float half=.067f;
                float floor=root.y-.03f+.008f,low=Lowest();
                if(Mathf.Abs(phase)>=half){planted=false;if(low<floor)Goal(ankle.position+Vector3.up*Mathf.Min(.12f,floor-low),forward);return;}
                if(!planted){
                    anchor=ankle.position;anchor.y=float.IsInfinity(low)?root.y+height:ankle.position.y+floor-low;rotation=ankle.rotation;
                    float maximumReach=(hip.position-knee.position).magnitude+(knee.position-ankle.position).magnitude-.003f;
                    float vertical=anchor.y-hip.position.y;Vector3 lateral=Vector3.ProjectOnPlane(anchor-hip.position,forward);lateral.y=0;
                    float front=Mathf.Sqrt(Mathf.Max(0,maximumReach*maximumReach-vertical*vertical-lateral.sqrMagnitude))*.88f;
                    anchor=hip.position+lateral+forward*front;anchor.y=float.IsInfinity(low)?root.y+height:ankle.position.y+floor-low;
                    planted=true;
                }
                Vector3 h=hip.position,k=knee.position,f=ankle.position;
                float upper=(k-h).magnitude,lower=(f-k).magnitude;
                float weight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.045f,half,Mathf.Abs(phase)));
                Vector3 target=Vector3.Lerp(f,anchor,weight);Goal(target,forward);
                ankle.rotation=Quaternion.Slerp(ankle.rotation,rotation,weight);
                low=Lowest();if(low<floor)Goal(ankle.position+Vector3.up*Mathf.Min(.12f,floor-low),forward);
            }
        }
        void Awake(){controller=GetComponent<D3Controller>();var manager=GetComponent<D3AnimationManager>();animator=manager?manager.m_Animator:null;if(animator&&animator.isHuman){left=new Leg(animator,true,leftHeelSole,leftToeSole);right=new Leg(animator,false,rightHeelSole,rightToeSole);}}
        void Update(){if(animator&&controller&&D3Controller.instace==controller&&D3GameAttribute.gameAttribute&&D3GameAttribute.gameAttribute.isPlaying)animator.SetFloat(Speed,controller.speedMove,.1f,Time.deltaTime);}
        void LateUpdate()
        {
            var a=D3GameAttribute.gameAttribute;
            if(!animator||!controller||D3Controller.instace!=controller||left==null||!a||a.pause||!a.isPlaying||!controller.characterController||!controller.characterController.isGrounded||controller.IsHoverboard||controller.IsSpecial||controller.isSprint||controller.timeMagnet>0||animator.IsInTransition(0)||animator.GetCurrentAnimatorStateInfo(0).shortNameHash!=Run){Clear();return;}
            if(lastFrame!=Time.frameCount-1)Clear();lastFrame=Time.frameCount;
            float phase=Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime,1);
            left.Solve(Mathf.Repeat(phase-.33f+.5f,1)-.5f,leftAnkleHeight,transform.position,transform.forward);
            right.Solve(Mathf.Repeat(phase-.83f+.5f,1)-.5f,rightAnkleHeight,transform.position,transform.forward);
        }
        void Clear(){if(left!=null)left.planted=false;if(right!=null)right.planted=false;lastFrame=-10;}
        void OnDisable(){Clear();}
    }
}
