using UnityEngine;
using static SantaEndless.Gifts.GiftTiming;

namespace SantaEndless.Gifts
{
    // A delivery hand has two jobs. Mecanim distributes twist and blends into
    // the authored clip. The final two-bone correction removes the few mm of
    // goal error on a loaded hand. Neither step changes bone lengths or scale.
    internal sealed class GiftReach
    {
        readonly GiftActor actor;
        readonly Transform root, upper, elbow, wrist, pad;
        readonly Transform[] fingers = new Transform[15];
        readonly AvatarIKGoal goal;
        readonly AvatarIKHint hint;
        readonly float side, scale, forearm;
        readonly bool donor, broad;
        Vector3 position, pole;
        Quaternion rotation;
        float positionWeight, rotationWeight, guideWeight, precision, cradle;

        public GiftReach(GiftActor owner, bool left)
        {
            actor = owner;
            root = owner.transform;
            donor = owner.rightStrikePad;
            side = left ? -1 : 1;
            goal = left ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
            hint = left ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;
            pad = left ? owner.leftPad : owner.rightPad;
            wrist = pad.parent;
            upper = owner.Rig.GetBoneTransform(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
            elbow = owner.Rig.GetBoneTransform(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
            scale = donor ? 1f : root.lossyScale.y;
            forearm = Vector3.Distance(elbow.position, wrist.position);
            broad = !donor && Mathf.Abs(pad.localPosition.x) > .09f;
            int start = (int)(left ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal);
            for (int i = 0; i < fingers.Length; ++i)
                fingers[i] = owner.Rig.GetBoneTransform((HumanBodyBones)(start + i));
        }

        // Rest is a transition waypoint. The clip owns the hand once the
        // position, palm orientation and elbow guide have faded away.
        void Relax(float weight)
        {
            positionWeight = Ease(weight, 0, .92f);
            rotationWeight = Ease(weight, .12f, 1);
            guideWeight = Ease(weight, .05f, .94f);
            precision = cradle = 0;
            pole = new Vector3(side * .39f, -.44f, -.14f);
            position = root.position + root.rotation * (new Vector3(side * .351f, 1.025f, .163f) * scale);
            rotation = root.rotation * Quaternion.LookRotation(new Vector3(-side * .16f,-.72f,.69f),
                new Vector3(-side, .15f,.18f)) * Quaternion.Inverse(pad.localRotation);
        }

        // Corrections measured at the glove/palm and proximal fingers, in
        // millimetres from the nominal grip. Box bevels, ribbon clearance
        // and the two different hand topologies matter at this scale.
        readonly struct Grip
        {
            public readonly float x, z, drop, yaw, pitch, roll;
            public Grip(float x, float z, float drop, float yaw, float pitch, float roll)
            {
                this.x = x * .001f;
                this.z = z * .001f;
                this.drop = (drop + .2f) * .001f;
                this.yaw = yaw;
                this.pitch = pitch;
                this.roll = roll;
            }
        }

        Grip Fit(Present kind)
        {
            if (donor)
            {
                if (side > 0)
                {
                    if (kind == Present.Teddy) return new Grip(-2,-6,16.8f,49,1,-1.5f);
                    return new Grip(2,2,kind == Present.Chocolates ? 13.5f : 15.3f,50,.5f,-2);
                }
                switch (kind)
                {
                    case Present.Chocolates: return new Grip(2,2,12,50,.5f,-2);
                    case Present.Teddy: return new Grip(0,0,10.9f,51,-.5f,-3);
                    case Present.ToyCar: return new Grip(2,0,10.1f,51,-1,-3);
                    case Present.ToyTrain: return new Grip(0,0,8.5f,51,-2,-4);
                    case Present.Bicycle: return new Grip(0,2,12.9f,49,0,-3.5f);
                    default: return new Grip(2,2,13.9f,50,.5f,-2);
                }
            }
            if (broad)
            {
                switch (kind)
                {
                    case Present.Chocolates: return scale > 1.02f ? new Grip(4,0,11.5f,52,-3.5f,-4.5f) : new Grip(8,2,16.2f,52,-1,-2.5f);
                    case Present.Teddy: return new Grip(-2,0,14.75f*scale,54,-1.5f,-1);
                    case Present.ToyCar: return scale > 1.02f ? new Grip(4,0,14.9f,53,-2,.5f) : new Grip(2,0,17.3f,51,-1,0);
                    case Present.ToyTrain: return scale > .98f ? new Grip(0,4,19.3f,55,-1.5f,4.5f) : new Grip(4,2,18.4f,57,-1.5f,4);
                    default: return scale > 1.02f ? new Grip(2,0,18.1f,51,-1,0) : new Grip(2,-4,20,51,0,-1);
                }
            }
            switch (kind)
            {
                case Present.Chocolates: return scale > 1 ? new Grip(0,0,11.4f,52,-3.5f,-2) : new Grip(0,2,10.5f,56,-4.5f,2.5f);
                case Present.Teddy: return scale > 1 ? new Grip(-8,-16,6.8f,46,-6,-1) : new Grip(-6,-10,8.5f,54,-5,-2);
                case Present.ToyCar: return new Grip(-6,0,7.6f,54,-5.5f,-3);
                case Present.Bicycle: return scale > 1 ? new Grip(0,0,13.1f,57,-2.5f,-4.5f) : new Grip(0,0,12.8f,54,-3.5f,0);
                default: return new Grip(0,0,13.7f,54,-3.5f,0);
            }
        }

        public void Target(GiftParcel parcel, Present kind, Transform strike, Vector3 retreat, float t)
        {
            if (donor && side > 0 && t >= Wave - .61f)
            {
                // Lead the wave with a flexing elbow. Blending the goal
                // weight alone swings a straight arm out of the shot.
                float wave = Ease(t, Wave - .33f, Wave + .36f) - Ease(t, Wave + 1.40f, Wave + 2.37f);
                Relax(Ease(t, Wave - .61f, Wave - .25f) - Ease(t, Shut, Shut + .32f));
                float beat = Mathf.Sin((t - Wave) * 7.5f);
                Vector3 end = root.position + root.rotation * new Vector3(.543f + .018f*beat,1.553f,.234f);
                position = Vector3.Lerp(position,end,wave) + root.forward*(.072f*Mathf.Sin(Mathf.PI*wave));
                var open = root.rotation * Quaternion.LookRotation(new Vector3(.10f+.20f*beat,1,.05f), Vector3.forward)
                    * Quaternion.Inverse(pad.localRotation);
                rotation = Quaternion.Slerp(rotation,open,wave);
                pole = Vector3.Lerp(pole,new Vector3(.34f,-.52f,.04f),wave);
                return;
            }
            if (!donor && t < Offer - .4f) { Relax(0); return; }
            if (donor && t >= Release + .72f) { Relax(0); return; }

            bool knocking = donor && side > 0;
            float withdraw = donor ? Ease(t, Handoff, Release) : 1 - Ease(t, Offer + .24f, GiftTiming.Touch);
            float load = donor ? 1 - Ease(t, Release - .09f, Release + .72f) : Ease(t, Offer - .4f, Offer + .36f);
            if (knocking) withdraw = Mathf.Max(withdraw, Ease(t, -.43f,.02f) - Ease(t, Open + .26f, Open + 1.26f));
            Relax(load);
            if (load <= 0) return;
            Vector3 restPosition = position;
            Quaternion restRotation = rotation;
            var box = parcel.transform;
            Quaternion basis = box.rotation * (donor ? Quaternion.identity : Quaternion.Euler(0,180,0));
            float width = Mathf.Max(parcel.body.extents.x + (donor ? .027f : .023f),
                donor ? .183f : (broad ? .202f : .186f) * scale);
            float depth = donor ? .161f : (broad ? .176f : .155f) * scale;
            var fit = Fit(kind);
            float lower = Ease(withdraw,0,.53f);
            float slide = Ease(withdraw,.16f,1);
            Vector3 anchor = box.position + box.up * (parcel.body.center.y - parcel.body.extents.y);
            Vector3 grip = anchor + basis * new Vector3(side * (width + fit.x + slide*.126f),
                -fit.drop - .072f*lower, -depth - fit.z - .116f*slide);
            Quaternion holding = basis * Quaternion.Euler(-fit.pitch, -side * fit.yaw, side * fit.roll) * Quaternion.Inverse(pad.localRotation);
            float relax = Ease(withdraw,.54f,1);
            position = Vector3.Lerp(grip,restPosition,relax * .54f);
            rotation = Quaternion.Slerp(holding,restRotation,relax * .75f);
            var loadedPole = donor ? new Vector3(side * .56f,-.28f,.12f) : new Vector3(side * .50f,-.33f,.075f);
            pole = Vector3.Lerp(loadedPole,pole,relax);
            cradle = 1 - Ease(withdraw,.26f,.93f);
            precision = 1 - Ease(withdraw,.35f,.86f);
            if (!knocking) return;

            // Go around the right edge, then fold the wrist towards the door.
            float arc = Ease(t,-.18f,.21f) - Ease(t,Open+.04f,Open+.65f);
            float knock = Ease(t,.08f,Knock) - Ease(t,Knock+actor.LastKnock+.05f,Knock+actor.LastKnock+.56f);
            if (arc > 0)
            {
                position = Vector3.Lerp(position, root.position+root.rotation*new Vector3(.36f,1.22f,.25f),arc);
                rotation = Quaternion.Slerp(rotation,root.rotation*Quaternion.LookRotation(
                    new Vector3(-.15f,.58f,.81f),Vector3.left)*Quaternion.Inverse(pad.localRotation),arc);
            }
            if (knock <= 0) return;
            var knuckle = actor.rightStrikePad;
            // Turn the knuckles inward around the strike normal, while
            // preserving the calibrated point and audio contact times.
            Quaternion fist = Quaternion.AngleAxis(68f,root.forward) * strike.rotation * Quaternion.Inverse(knuckle.localRotation);
            Vector3 hit = strike.position + retreat - fist*Vector3.Scale(knuckle.localPosition,wrist.lossyScale);
            position = Vector3.Lerp(position,hit,knock);
            rotation = Quaternion.Slerp(rotation,fist,knock);
            precision = Mathf.Max(precision,knock);
        }

        public void Guide(Quaternion goalFrame)
        {
            var rig = actor.Rig;
            rig.SetIKPositionWeight(goal,positionWeight);
            rig.SetIKRotationWeight(goal,rotationWeight);
            rig.SetIKHintPositionWeight(hint,guideWeight);
            if (positionWeight == 0) return;
            rig.SetIKHintPosition(hint,upper.position+root.rotation*pole);
            rig.SetIKPosition(goal,position);
            rig.SetIKRotation(goal,rotation*goalFrame);
        }

        public void Finish()
        {
            if (precision > 0)
            {
                var d = position - upper.position;
                float a = Vector3.Distance(upper.position,elbow.position);
                float b = forearm;
                float reach = Mathf.Clamp(d.magnitude,Mathf.Abs(a-b)+.0001f,a+b-.0001f);
                Vector3 axis = d.normalized;
                float along = (a*a-b*b+reach*reach)/(2*reach);
                var bend = Vector3.ProjectOnPlane(elbow.position-upper.position,axis);
                if (bend.sqrMagnitude < .0001f) bend = Vector3.ProjectOnPlane(root.rotation*pole,axis);
                var joint = axis*along + bend.normalized*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
                Quaternion orient = Quaternion.Slerp(wrist.rotation,rotation,precision);
                Turn(upper,elbow.position-upper.position,joint,precision);
                Turn(elbow,wrist.position-elbow.position,position-elbow.position,precision);
                wrist.rotation = orient;
            }
            if (precision < 1)
            {
                // Imported free-arm clips can graze the thicker coat. Open
                // only the shoulder, retaining the animated elbow and wrist.
                var inv = Quaternion.Inverse(root.rotation);
                Vector3 u = inv * (upper.position-root.position);
                Vector3 e = inv * (elbow.position-root.position);
                Vector3 w = inv * (wrist.position-root.position);
                float clear = Mathf.Max((.31f*scale-e.x*side)/Mathf.Max(.14f,u.y-e.y),
                    (.36f*scale-w.x*side)/Mathf.Max(.26f,u.y-w.y));
                clear = Mathf.Max(clear, (.114f*scale-(e.x-u.x)*side)/Mathf.Max(.14f,u.y-e.y));
                float guard = (1-precision) * (1-Ease(w.y/scale,1.12f,1.34f));
                upper.rotation = Quaternion.AngleAxis(side*guard*Mathf.Clamp(clear*60f,0,42),root.forward)*upper.rotation;
                if (donor)
                {
                    float soften = 1 - Ease(Vector3.Angle(e-u,w-e),5,27);
                    elbow.rotation = Quaternion.AngleAxis(-13*guard*soften,root.right)*elbow.rotation;
                }
            }
            if (cradle <= 0) return;
            // Keep the base of each finger broad under the box, curl the end
            // joints slightly and cup the thumb around the outside edge.
            Quaternion frame = wrist.rotation * pad.localRotation;
            for(int i=0;i<5;i++)
            {
                int k=i*3;
                if(!fingers[k] || !fingers[k+1] || !fingers[k+2]) continue;
                var a=fingers[k];var b=fingers[k+1];var c=fingers[k+2];
                float splay = side*(2.4f-i)*.065f;
                Vector3 first = i==0 ? new Vector3(side,.24f,.12f) : new Vector3(splay,.115f,1);
                Vector3 second = i==0 ? new Vector3(side,.46f,.43f) : new Vector3(splay,.038f,1);
                Turn(a,b.position-a.position,frame*first,cradle);
                Turn(b,c.position-b.position,frame*second,cradle);
                if(c.childCount>0)Turn(c,c.GetChild(0).position-c.position,
                    frame*(i==0 ? new Vector3(side,.63f,.76f) : new Vector3(splay,.05f,1)),cradle);
            }
        }

        static void Turn(Transform bone,Vector3 from,Vector3 to,float influence)
        {
            bone.rotation = Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(from,to),influence)*bone.rotation;
        }
    }
}
