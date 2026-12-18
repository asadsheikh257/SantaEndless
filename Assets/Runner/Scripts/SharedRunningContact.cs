using System;
using UnityEngine;

namespace SantaEndlessRunner
{
    // The Humanoid clip owns the swing, hips, arms and cadence. Calibration
    // corrects foot roll/twist and briefly matches planted-foot travel to the
    // moving CharacterController. All corrections are visual bone transforms.
    [Serializable]
    public sealed class SharedRunningContact
    {
        [Serializable]
        public sealed class Leg
        {
            internal struct Target
            {
                public Vector3 position;
                public Quaternion footRotation,toeRotation;
                public float support;
                public float upperLength,lowerLength;
            }
            public float phase, lane, contactCenter, reach;
            public Quaternion upperAlignment, lowerAlignment, footRest, toeRest;
            public Vector3[] heelEnvelope, toeEnvelope;
            [NonSerialized] public Transform hip, knee, foot, toe;
            [NonSerialized] bool introAnchorActive;
            [NonSerialized] Vector3 introAnchor;
            [NonSerialized] bool runAnchorActive;
            [NonSerialized] int runAnchorCycle;
            [NonSerialized] Vector3 runAnchor;

            internal bool Bind(Animator animator, bool left)
            {
                hip=animator.GetBoneTransform(left?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
                knee=animator.GetBoneTransform(left?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
                foot=animator.GetBoneTransform(left?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
                toe=animator.GetBoneTransform(left?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);
                return hip && knee && foot && toe && heelEnvelope!=null && heelEnvelope.Length>0 &&
                       toeEnvelope!=null && toeEnvelope.Length>0 && reach>0;
            }

            internal float Sole(Quaternion footRotation,Quaternion toeRotation)
            {
                Vector3 toeOffset=Quaternion.Inverse(foot.rotation)*(toe.position-foot.position);
                Vector3 translatedToe=footRotation*toeOffset;
                float bottom=float.PositiveInfinity;
                foreach(var point in heelEnvelope) bottom=Mathf.Min(bottom,(footRotation*point).y);
                foreach(var point in toeEnvelope) bottom=Mathf.Min(bottom,(translatedToe+toeRotation*point).y);
                return bottom;
            }

            // The sole point supporting the rolled boot keeps the same planar
            // location it has in the flat footprint. This accounts for heel
            // strike and toe-off instead of rotating around the moving ankle.
            float RolledSole(Quaternion footRotation, Quaternion toeRotation,
                Quaternion flatFoot, Quaternion flatToe, out Vector3 planarCorrection)
            {
                Vector3 localToe=Quaternion.Inverse(foot.rotation)*(toe.position-foot.position);
                Vector3 rotatedToe=footRotation*localToe;
                Vector3 lowest=Vector3.zero;
                Vector3 neutral=Vector3.zero;
                float bottom=float.PositiveInfinity;
                foreach(var point in heelEnvelope)
                {
                    Vector3 offset=footRotation*point;
                    if(offset.y>=bottom) continue;
                    bottom=offset.y;
                    lowest=offset;
                    neutral=flatFoot*point;
                }
                foreach(var point in toeEnvelope)
                {
                    Vector3 offset=rotatedToe+toeRotation*point;
                    if(offset.y>=bottom) continue;
                    bottom=offset.y;
                    lowest=offset;
                    neutral=flatFoot*localToe+flatToe*point;
                }
                planarCorrection=neutral-lowest;
                planarCorrection.y=0;
                return bottom;
            }

            internal void ResetRunAnchor()=>runAnchorActive=false;

            void Fit(Vector3 target, Quaternion footRotation, Quaternion toeRotation,
                Vector3 forward, Vector3 right, float weight, bool preserveFootprint=false,
                float upperLength=0,float lowerLength=0)
            {
                Vector3 h=hip.position;
                float a=upperLength,b=lowerLength;
                if(a<=0||b<=0)
                {
                    Vector3 k=knee.position;
                    a=Vector3.Distance(h,k);
                    b=Vector3.Distance(k,foot.position);
                }
                if(a<.01f || b<.01f) return;
                float maximum=(a+b)*.994f;
                float minimum=Mathf.Max(Mathf.Abs(a-b)+.002f,(a+b)*.43f);
                Vector3 delta=target-h;
                // Keep support height first. Shorten horizontal reach before
                // clamping the segment length; a stretched knee is never used.
                float vertical=Vector3.Dot(delta,Vector3.up);
                float lateral=Vector3.Dot(delta,right);
                float longitudinal=Vector3.Dot(delta,forward);
                if(preserveFootprint && vertical<0)
                {
                    // When the root has passed beyond the available leg
                    // reach, end support by lifting the already anchored
                    // boot. Pulling a flat boot toward the hip would skate.
                    float verticalRoom=maximum*maximum-lateral*lateral-longitudinal*longitudinal;
                    if(verticalRoom>0)
                        vertical=Mathf.Max(vertical,-Mathf.Sqrt(verticalRoom)+.001f);
                    delta=vertical*Vector3.up+lateral*right+longitudinal*forward;
                }
                float room=maximum*maximum-vertical*vertical-lateral*lateral;
                if(room>0)
                {
                    longitudinal=Mathf.Clamp(longitudinal,-Mathf.Sqrt(room),Mathf.Sqrt(room));
                    delta=vertical*Vector3.up+lateral*right+longitudinal*forward;
                }
                if(delta.sqrMagnitude<.000001f) return;
                float length=Mathf.Clamp(delta.magnitude,minimum,maximum);
                Vector3 axis=delta.normalized;
                Vector3 bend=Vector3.ProjectOnPlane(forward,axis);
                if(bend.sqrMagnitude<.0001f) bend=Vector3.ProjectOnPlane(knee.position-h,axis);
                if(bend.sqrMagnitude<.0001f) return;
                bend.Normalize();
                float along=(a*a-b*b+length*length)/(2*length);
                Vector3 joint=h+axis*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
                Vector3 end=h+axis*length;
                Quaternion upper=SegmentBasis(joint-h,right)*upperAlignment;
                Quaternion lower=SegmentBasis(end-joint,right)*lowerAlignment;
                if(weight>=1f)
                {
                    hip.rotation=upper;
                    knee.rotation=lower;
                    foot.rotation=footRotation;
                    toe.rotation=toeRotation;
                }
                else
                {
                    Quaternion rawUpper=hip.rotation,rawLower=knee.rotation,rawFoot=foot.rotation,rawToe=toe.rotation;
                    hip.rotation=Quaternion.Slerp(rawUpper,upper,weight);
                    knee.rotation=Quaternion.Slerp(rawLower,lower,weight);
                    foot.rotation=Quaternion.Slerp(rawFoot,footRotation,weight);
                    toe.rotation=Quaternion.Slerp(rawToe,toeRotation,weight);
                }
            }

            internal Target RunTarget(Transform root,float normalizedTime,float travel,float floor)
            {
                float relativePhase=normalizedTime-phase;
                int cycle=Mathf.FloorToInt(relativePhase+.5f);
                float phaseOffset=relativePhase-cycle;
                float half=Mathf.Clamp(reach/travel,.035f,.11f);
                float distance=Mathf.Abs(phaseOffset);
                float over=Mathf.Max(0,distance-half);
                float swingBlend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.105f,over));
                float planted=1-swingBlend;
                // The brief flat-load window is surrounded by heel strike and
                // toe-off. Outside it, the authored swing trajectory survives.
                float pitch;
                if(distance<=half)
                {
                    float u=Mathf.InverseLerp(-half,half,phaseOffset);
                    pitch=-9*(1-Mathf.SmoothStep(0,1,u*5))+
                          19*Mathf.SmoothStep(0,1,(u-.82f)/.18f);
                }
                else
                {
                    float swing=Mathf.InverseLerp(half,1-half,phaseOffset<0?phaseOffset+1:phaseOffset);
                    pitch=Mathf.Lerp(19,-9,Mathf.SmoothStep(0,1,swing))+24*Mathf.Sin(2*Mathf.PI*swing);
                }
                Quaternion flatFacing=root.rotation;
                Quaternion facing=flatFacing*Quaternion.AngleAxis(pitch,Vector3.right);
                Quaternion qFoot=facing*footRest, qToe=facing*toeRest;
                float sole=RolledSole(qFoot,qToe,flatFacing*footRest,flatFacing*toeRest,out var correction);
                Vector3 raw=root.InverseTransformPoint(foot.position);
                raw.x=Mathf.Clamp(raw.x,lane-.042f,lane+.042f);
                Vector3 target=root.TransformPoint(raw);
                if(planted>0)
                {
                    if(!runAnchorActive || runAnchorCycle!=cycle)
                    {
                        runAnchor=root.TransformPoint(new Vector3(lane,0,contactCenter-phaseOffset*travel));
                        runAnchorCycle=cycle;
                        runAnchorActive=true;
                    }
                    Vector3 rolledAnchor=runAnchor+correction;
                    target.x=Mathf.Lerp(rolledAnchor.x,target.x,swingBlend);
                    target.z=Mathf.Lerp(rolledAnchor.z,target.z,swingBlend);
                }
                else runAnchorActive=false;
                float support=floor+.005f-sole;
                // Move into the authored swing at the end of the physical
                // footprint. The clearance ramp is continuous, and the
                // support anchor remains in the world through the roll.
                float clearance=.075f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.085f,over));
                target.y=Mathf.Max(support+clearance,Mathf.Lerp(support+clearance,target.y,swingBlend));
                Vector3 k=knee.position;
                return new Target {position=target,footRotation=qFoot,toeRotation=qToe,support=planted,
                    upperLength=Vector3.Distance(hip.position,k),lowerLength=Vector3.Distance(k,foot.position)};
            }

            internal float RequiredDrop(Target target)
            {
                if(target.support<=0) return 0;
                Vector3 delta=target.position-hip.position;
                if(delta.y>=0) return 0;
                float reach=target.upperLength+target.lowerLength;
                if(reach<=0)
                {
                    Vector3 k=knee.position;
                    reach=Vector3.Distance(hip.position,k)+Vector3.Distance(k,foot.position);
                }
                reach*=.994f;
                float limit=Mathf.Sqrt(Mathf.Max(0,reach*reach-delta.x*delta.x-delta.z*delta.z));
                return Mathf.Max(0,-delta.y-limit+.002f)*target.support;
            }

            internal void Apply(Target target,Vector3 forward,Vector3 right,float weight,bool running=false)
                =>Fit(target.position,target.footRotation,target.toeRotation,forward,right,weight,
                    running&&target.support>.65f,target.upperLength,target.lowerLength);

            internal float RawSole()=>foot.position.y+Sole(foot.rotation,toe.rotation);

            internal void Landing(Vector3 forward,Vector3 right,float floor)
            {
                float correction=floor+.006f-RawSole();
                if(correction<=0 || correction>.09f) return;
                // Retain the action clip's ankle and toe orientation. Only the
                // small surface deficit is removed, with the existing leg reach.
                Fit(foot.position+Vector3.up*correction,foot.rotation,toe.rotation,forward,right,1);
            }

            internal Target LandingTarget(Transform root,float floor,float contact)
            {
                Quaternion qFoot=Quaternion.Slerp(foot.rotation,root.rotation*footRest,contact);
                Quaternion qToe=Quaternion.Slerp(toe.rotation,root.rotation*toeRest,contact);
                Vector3 target=foot.position;
                float minimum=floor+.008f-Sole(qFoot,qToe);
                target.y=Mathf.Max(minimum,Mathf.Lerp(target.y,minimum,contact));
                return new Target {position=target,footRotation=qFoot,toeRotation=qToe,support=contact};
            }

            internal Target IntroTarget(Vector3 forward,Quaternion heading,float floor,bool support,bool heldStance)
            {
                Vector3 direction=toe.position-foot.position;
                float pitch=-Mathf.Atan2(Vector3.Dot(direction,Vector3.up),
                    Mathf.Max(.001f,Vector3.Dot(direction,forward)))*Mathf.Rad2Deg;
                pitch=support?0:Mathf.Clamp(pitch,-18,44);
                Quaternion facing=heading*Quaternion.AngleAxis(pitch,Vector3.right);
                Quaternion qFoot=facing*footRest, qToe=facing*toeRest;
                Vector3 target=foot.position;
                float minimum=floor+.005f-Sole(qFoot,qToe);
                if(support)
                {
                    if(!introAnchorActive) {introAnchor=target;introAnchorActive=true;}
                    Vector3 drift=Vector3.ProjectOnPlane(target-introAnchor,Vector3.up);
                    float step=heldStance?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.075f,.14f,drift.magnitude));
                    target.x=Mathf.Lerp(introAnchor.x,target.x,step);
                    target.z=Mathf.Lerp(introAnchor.z,target.z,step);
                    target.y=minimum+.025f*4*step*(1-step);
                    if(step>=.99f) introAnchor=foot.position;
                }
                else
                {
                    introAnchorActive=false;
                    target.y=Mathf.Max(target.y,minimum+.015f);
                }
                return new Target {position=target,footRotation=qFoot,toeRotation=qToe,support=support?1:0};
            }
        }

        public Leg left=new Leg(),right=new Leg();
        [Tooltip("Cadence correction derived from the relative length of the player's two dressed legs.")]
        public float cadenceScale=1f;
        Transform root, hips, head, leftShoulder, rightShoulder;
        float previousPhase, previousZ, travel, strength;
        int previousFrame=-2;
        int introSupport=-1;
        public bool Valid {get;private set;}

        public static Quaternion SegmentBasis(Vector3 direction,Vector3 right)
        {
            Vector3 axis=direction.normalized;
            return Quaternion.LookRotation(axis,Vector3.Cross(axis,right).normalized);
        }

        public void Bind(Animator animator,Transform player)
        {
            if(!animator || !animator.isHuman) return;
            root=player;
            hips=animator.GetBoneTransform(HumanBodyBones.Hips);
            head=animator.GetBoneTransform(HumanBodyBones.Head);
            leftShoulder=animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightShoulder=animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            Valid=left!=null&&right!=null&&left.Bind(animator,true)&&right.Bind(animator,false);
        }

        public void Resume(AnimatorStateInfo state)
        {
            previousPhase=state.normalizedTime;
            previousZ=root.position.z;
            previousFrame=Time.frameCount-1;
        }

        public void PrimeRun(AnimatorStateInfo state)
        {
            previousPhase=state.normalizedTime;
            previousZ=root.position.z;
            previousFrame=Time.frameCount;
            strength=1;
            left.ResetRunAnchor();
            right.ResetRunAnchor();
        }

        public void Run(AnimatorStateInfo state,float speed,float cadence,float floor,float weight)
        {
            if(!Valid||weight<=0) return;
            float phase=state.normalizedTime, z=root.position.z;
            float cycles=phase-previousPhase, distance=z-previousZ;
            if(previousFrame!=Time.frameCount-1 || cycles<=.0001f || cycles>.35f || distance<=0)
            {
                travel=Mathf.Max(1,speed*.633333f/(1.50f*Mathf.Max(.1f,cadence)));
                if(previousFrame!=Time.frameCount-1 || cycles<-.0001f || cycles>.35f)
                {
                    strength=0;
                    left.ResetRunAnchor();
                    right.ResetRunAnchor();
                }
            }
            else travel=Mathf.Clamp(distance/cycles,1f,7f);
            previousPhase=phase;previousZ=z;previousFrame=Time.frameCount;
            strength=Mathf.MoveTowards(strength,1,Time.deltaTime/.075f);
            float applied=strength*weight;
            var leftTarget=left.RunTarget(root,phase,travel,floor);
            var rightTarget=right.RunTarget(root,phase,travel,floor);
            FitPair(leftTarget,rightTarget,root.forward,root.right,applied,true);
        }

        void FitPair(Leg.Target leftTarget,Leg.Target rightTarget,Vector3 forward,Vector3 lateral,float weight,bool running=false)
        {
            // A tall source pose can make a flat shoe unreachable. Lower only
            // the animated pelvis by the needed amount, up to 85 mm, so both
            // legs retain their original lengths and the player root stays put.
            float drop=Mathf.Min(.085f,Mathf.Max(left.RequiredDrop(leftTarget),right.RequiredDrop(rightTarget)));
            if(hips&&drop>0) hips.position-=Vector3.up*(drop*weight);
            left.Apply(leftTarget,forward,lateral,weight,running);
            right.Apply(rightTarget,forward,lateral,weight,running);
        }

        public void Intro(float sourcePhase,float floor)
        {
            if(!Valid||!hips||!head||!leftShoulder||!rightShoulder) return;
            Vector3 horizontal=Vector3.ProjectOnPlane(Vector3.Cross(rightShoulder.position-leftShoulder.position,
                head.position-hips.position),Vector3.up);
            if(horizontal.sqrMagnitude<.0001f) horizontal=root.forward;
            Vector3 forward=horizontal.normalized, lateral=Vector3.Cross(Vector3.up,forward);
            Quaternion heading=Quaternion.LookRotation(forward,Vector3.up);
            float l=left.RawSole(),r=right.RawSole();
            // During the held lead-in both shoe contacts stay in place. Once
            // the turn begins, transfer the support to the lower actual shoe
            // with a small hysteresis so the other animated foot can step.
            bool both=sourcePhase<.27f;
            if(both) introSupport=-1;
            else if(introSupport<0) introSupport=l<=r?0:1;
            else if(introSupport==0&&r+.028f<l) introSupport=1;
            else if(introSupport==1&&l+.028f<r) introSupport=0;
            FitPair(left.IntroTarget(forward,heading,floor,both||introSupport==0,both),
                right.IntroTarget(forward,heading,floor,both||introSupport==1,both),forward,lateral,1);
        }

        public void Landing(float floor)
        {
            if(!Valid||!hips||!head||Vector3.Dot((head.position-hips.position).normalized,Vector3.up)<.65f) return;
            left.Landing(root.forward,root.right,floor);
            right.Landing(root.forward,root.right,floor);
        }

        public void LandingPose(float floor,float weight)
        {
            if(!Valid||!hips||!head||Vector3.Dot((head.position-hips.position).normalized,Vector3.up)<.65f) return;
            float l=left.RawSole(),r=right.RawSole(),lowest=Mathf.Min(l,r);
            float leftWeight=weight*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.075f,l-lowest)));
            float rightWeight=weight*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.075f,r-lowest)));
            // The lower shoe takes the first support. Fade the authored ankle
            // orientation toward its flat surface as the physics landing
            // approaches, and keep both rendered soles above the contact plane
            // for the complete grounded blend into Rum.
            FitPair(left.LandingTarget(root,floor,leftWeight),right.LandingTarget(root,floor,rightWeight),
                root.forward,root.right,1);
        }
    }
}
