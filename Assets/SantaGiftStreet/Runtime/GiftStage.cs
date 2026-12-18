using System;
using UnityEngine;
using static SantaEndless.Gifts.GiftTiming;

namespace SantaEndless.Gifts
{
    // Resource root. No Player prefab, game globals, input, extra scene or persistent singletons.
    public sealed class GiftStage : MonoBehaviour
    {
        public string streetId = WishList.FirstStreet;
        public GiftDoor[] doors;
        public GiftActor santa;
        public GiftActor[] residents; // eight live, initially inactive children of the stage
        public GiftParcel[] packages; // one child per Present enum, in order
        [Tooltip("Enable after fitting each palm and parcel on the private street prefab.")]
        public bool fittedPalms;
        [Tooltip("Left palm shift in parcel-local metres during the three knocks.")]
        public Vector3 knockSupportShift = new Vector3(.034f, 0f, .054f);
        public Camera output;
        public AudioListener listener;
        public AudioSource effects, doorAudio;
        public AudioClip knock, doorSound, bells, flourish, footfall;
        public Transform sack, snowfall, waveHand;
        public float stride=1.56f;
        int lastStep;
        Quaternion rest;
        Vector3 wide;
        [Tooltip("Audio onset times measured from the trimmed three-knock recording, seconds")]
        public Vector3 contacts = new Vector3(.08f,.57f,1.05f);
        [Range(.8f,2f)] public float walkSpeed = 1.28f;
        public GameObject panorama, treeLighting, winterTree;
        [Tooltip("World-space finale dolly velocity; the original street keeps its existing vector.")]
        public Vector3 finaleDolly = new Vector3(-.6f,.31f,-.88f);
        public ParticleSystem finaleBurst;
        public int CurrentHouse { get; private set; }
        public bool Parade { get; private set; }
        public bool Complete { get; private set; }
        public float Elapsed => time;
        float time, rate = 1f, walking;
        GameObject view;
        GiftActor guest;
        GiftParcel parcel;
        Present present;
        GiftDoor door;
        GiftVisit visit;
        static readonly string[] Responses = { "Delight", "Nod", "Surprise", "Happy", "ThankYou" };

        public string Problem()
        {
            int street;
            try { street=WishList.StreetIndex(streetId); }
            catch (System.IO.InvalidDataException) { return "Unknown stable street ID"; }
            if (!output || !listener || !santa || !santa.carry || !effects || !doorAudio || !knock ||
                !doorSound || !bells || !flourish || !footfall || !sack || !waveHand || !snowfall || !panorama || !treeLighting || !winterTree || !finaleBurst) return "Stage bindings";
            if (!santa.Rig.avatar || !santa.Rig.avatar.isHuman || !santa.Rig.runtimeAnimatorController) return "Santa rig";
            if (doors==null || doors.Length!=WishList.Count || residents==null || residents.Length!=8 ||
                packages==null || packages.Length!=6) return "Expected 10 doors, 8 residents and 6 parcels";
            if (contacts.x<0 || contacts.x>=contacts.y || contacts.y>=contacts.z ||
                contacts.z>=knock.length || contacts.z+.3f>=Open-Knock) return "Measure the three knock onsets";
            for (int i=0;i<doors.Length;i++)
            {
                if (!doors[i] || !doors[i].Bound() || doors[i].index!=i || doors[i].houseId!=WishList.HouseId(streetId,i)) return "Door "+i;
                if (i>0)
                {
                    Transform[] prev=doors[i-1].path;
                    if (Vector3.Distance(prev[prev.Length-1].position,doors[i].path[0].position)>.025f)
                        return "Walking route gap at door "+i;
                }
            }
            foreach (var r in residents)
                if (!r || !r.carry || !r.Rig.avatar || !r.Rig.avatar.isHuman || !r.Rig.runtimeAnimatorController) return "Resident rig";
            foreach (var p in packages) if (!p || !p.Complete) return "Parcel grips";
            if (fittedPalms)
            {
                if (!PadsReady(santa)) return "Missing Santa palm calibration";
                if (!santa.rightStrikePad) return "Missing Santa knuckle calibration";
                foreach (var r in residents)
                    if (!PadsReady(r)) return "Missing resident palm calibration";
                foreach (var p in packages)
                    if (p.body.size.x <= 0 || p.body.size.y <= 0 || p.body.size.z <= 0) return "Missing parcel measurements";
            }
            return null;
        }

        static bool PadsReady(GiftActor a)
        {
            if (!a.leftPad || !a.rightPad) return false;
            return a.leftPad.parent == a.Rig.GetBoneTransform(HumanBodyBones.LeftHand)
                && a.rightPad.parent == a.Rig.GetBoneTransform(HumanBodyBones.RightHand);
        }

        public void Begin(GiftProgress progress)
        {
            Begin(new GiftVisit(GiftWallet.Book,progress.StreetId,0));
        }
        public void Begin(GiftVisit lease)
        {
            string issue = Problem();
            if (issue!=null) throw new InvalidOperationException(issue);
            if(lease==null || !lease.Active || lease.StreetId!=streetId) throw new InvalidOperationException("Mismatched or cancelled visit");
            visit=lease;
            StartVisit(visit.Progress);
        }

        void StartVisit(GiftProgress progress)
        {
            rest=sack.localRotation;
            foreach (var r in residents) r.gameObject.SetActive(false);
            foreach (var p in packages) p.gameObject.SetActive(false);
            foreach (var d in doors) d.Setup(d.index<progress.Delivered);
            panorama.SetActive(false);
            winterTree.SetActive(!progress.FinaleSeen);
            treeLighting.SetActive(progress.FinaleSeen);
            if (GiftTiming.Recording)
            {
                output.GetComponent<Unity.Cinemachine.CinemachineBrain>().IgnoreTimeScale=false;
                foreach(var particles in GetComponentsInChildren<ParticleSystem>(true))
                {
                    var main=particles.main;
                    main.useUnscaledTime=false;
                }
            }
            santa.Initialize();
            effects.volume = doorAudio.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume",1));
            output.enabled = true;
            listener.enabled = true;
            NextStop(progress);
        }

        public void SetRate(float value)
        {
            rate = value>=2 ? 2 : 1;
            santa.Speed(rate);
            if (guest) guest.Speed(rate);
            doorAudio.pitch = effects.pitch = rate;
        }
        public void FitPortrait(float aspect)
        {
            if (aspect>=.5625f) return;
            var shots=GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true);
            foreach(var s in shots)
            {
                var f=s.Lens.FieldOfView;
                s.Lens.FieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(.5f*f*Mathf.Deg2Rad)*.5625f/Mathf.Max(.40f,aspect));
            }
        }
        void View(GameObject shot)
        {
            if (view==shot) return;
            if (view) view.SetActive(false);
            view=shot;
            shot.SetActive(true);
        }

        void NextStop(GiftProgress progress)
        {
            if (guest) { guest.gameObject.SetActive(false); guest=null; }
            if (parcel) { parcel.gameObject.SetActive(false); parcel=null; }
            santa.Pose(null,0,null,0,Vector3.zero);
            santa.gaze=null;
            CurrentHouse = progress.Delivered;
            if (progress.Delivered>=progress.Purchased)
            {
                if (!progress.Pending) { Complete=true; return; }
                Parade=true;
                time=0;
                santa.gameObject.SetActive(false);
                View(panorama);
                winterTree.SetActive(false);
                treeLighting.SetActive(true);
                finaleBurst.Play();
                effects.PlayOneShot(flourish);
                return;
            }
            door = doors[CurrentHouse];
            present = WishList.At(WishList.StreetIndex(streetId),CurrentHouse);
            parcel = packages[(int)present];
            guest = residents[door.resident];
            guest.transform.SetPositionAndRotation(door.behindDoor.position,door.behindDoor.rotation);
            guest.gameObject.SetActive(true);
            if (guest.alternate) guest.alternate.SetActive(CurrentHouse>=8);
            guest.Initialize();
            guest.Play("Idle",0);
            guest.Pose(null,0,null,0,Vector3.zero);
            guest.gaze=santa.carry;
            santa.gameObject.SetActive(true);
            santa.Play("Walk",view ? .16f : 0);
            lastStep=-1;
            wide=door.views[4].transform.localPosition;
            walking = door.Length / Mathf.Max(.1f,walkSpeed);
            if (walking<.3f) throw new InvalidOperationException("Zero-length sidewalk at "+CurrentHouse);
            time = -walking;
            SetRate(rate);
            door.Place(santa.transform,0,0);
            parcel.transform.SetPositionAndRotation(santa.carry.position,santa.carry.rotation);
            parcel.gameObject.SetActive(true);
            View(door.views[0]);
            Move();
            if (fittedPalms)
            {
                santa.EvaluateInitialPose();
                guest.EvaluateInitialPose();
            }
        }

        public void Tick(float unscaledDelta)
        {
            if (Complete || visit==null || !visit.Active) return;
            float old = time;
            time += Mathf.Min(unscaledDelta,.1f) * rate;
            if (Parade)
            {
                panorama.transform.localPosition += finaleDolly*Mathf.Min(unscaledDelta,.1f)*rate;
                if (time >= FinaleSeconds)
                {
                    visit.FinishPaid();
                    Complete=true;
                }
                return;
            }
            View(door.views[Shot(time)]);
            if (Cross(old,time,0)) { santa.Play("Idle"); santa.gaze=door.knockWrist; }
            if (Cross(old,time,Knock-.28f)) santa.Play("Knock");
            if (Cross(old,time,Knock)) { doorAudio.clip=knock; doorAudio.Play(); }
            if (Cross(old,time,Open))
            {
                effects.PlayOneShot(doorSound);
                santa.Play("Idle");
                santa.gaze=guest.carry;
            }
            if (Cross(old,time,Step)) guest.Play("Step");
            if (Cross(old,time,Offer)) { santa.Play("Give"); guest.Play("Receive"); }
            if (Cross(old,time,Handoff)) santa.gaze=guest.Rig.GetBoneTransform(HumanBodyBones.Head);
            if (Cross(old,time,GiftTiming.Light))
            {
                if (!visit.Confirm(CurrentHouse)) throw new InvalidOperationException("Stale gift handoff");
                door.festive.SetActive(true);
                door.sparkles.Play();
                effects.PlayOneShot(bells);
            }
            if (Cross(old,time,Thanks)) { guest.gaze=santa.Rig.GetBoneTransform(HumanBodyBones.Head); guest.Play(Responses[door.reaction]); santa.Play("Idle"); }
            if (Cross(old,time,Wave)) santa.Play("Wave");
            if (Cross(old,time,Inside)) guest.Play("Back");
            if (Cross(old,time,Shut)) { santa.Play("Idle"); santa.gaze=null; }
            Move();
            if (time >= Next) NextStop(visit.Progress);
        }

        float Hit(float onset)
        {
            float d = Mathf.Abs(time - (Knock + onset));
            return 1f - Ease(d,.023f,.16f);
        }
        void Move()
        {
            door.Place(santa.transform, Mathf.Clamp01((time+walking)/walking)*door.Length, Ease(time,0,.48f));
            // Anticipate the next sidewalk tangent while the door closes.
            if (time > Shut && CurrentHouse+1 < doors.Length)
            {
                var path=doors[CurrentHouse+1].path;
                santa.transform.rotation=Quaternion.Slerp(door.faceDoor.rotation,
                    Quaternion.LookRotation(path[1].position-path[0].position), Ease(time,Shut+.1f,Next-.06f));
            }
            Vector3 pos=santa.transform.position;
            float phase=(time+walking)*walkSpeed/stride;
            float sway=Mathf.Sin(phase*2*Mathf.PI)*(1f-Ease(time,-.24f,0));
            sack.localRotation=rest*Quaternion.Euler(2*sway,0,4*sway);
            int step=Mathf.FloorToInt(phase*2f);
            if (time<0 && lastStep!=step) { lastStep=step; effects.PlayOneShot(footfall,.48f); }
            snowfall.position=pos+Vector3.up*4.8f;
            Transform follow=door.views[0].transform;
            follow.position=pos+door.transform.rotation*new Vector3(1.93f,1.47f,-2.64f);
            follow.LookAt(pos+door.transform.rotation*new Vector3(.14f,1.02f,.18f));
            door.views[4].transform.localPosition=wide+new Vector3(0,.19f,-1.04f)*Ease(time,Inside,Next);
            float open = Ease(time,Open,Step) - Ease(time,Shut,Next-.24f);
            door.Open(open);
            float enter = Ease(time,Step,Offer) - Ease(time,Inside,Shut);
            Blend(guest.transform,door.behindDoor,door.greet,enter);
            if (fittedPalms)
            {
                Carry(sway);
                return;
            }
            if (time < Handoff) Blend(parcel.transform,santa.carry,door.exchange,Ease(time,Offer,GiftTiming.Touch));
            else Blend(parcel.transform,door.exchange,guest.carry,Ease(time,Release,GiftTiming.Light));

            // The parcel is independent of wrist bones. Both rigs reach for opposite edges of one mesh.
            float give = Donor(time);
            float receive = Receiver(time);
            float punch = Ease(time,Knock-.32f,Knock) - Ease(time,Knock+contacts.z+.04f,Knock+contacts.z+.29f);
            float touch = Mathf.Max(Hit(contacts.x),Mathf.Max(Hit(contacts.y),Hit(contacts.z)));
            Vector3 under = fittedPalms
                ? parcel.transform.TransformVector(knockSupportShift * KnockSupport(time))
                : Vector3.zero;
            if(time < Knock-.35f)
                santa.Pose(parcel.santaLeft,1,parcel.santaRight,1-Ease(time,-.24f,Knock-.35f),Vector3.zero,fittedPalms,fittedPalms,under);
            else if (time < Open)
                santa.Pose(parcel.santaLeft,1,door.knockWrist,punch,-door.transform.forward*(.128f*(1f-touch)),fittedPalms,fittedPalms,under,fittedPalms);
            else if (time >= Wave)
            {
                float clock=time-Wave;
                float w=Ease(clock,0,.36f)-Ease(clock,1.56f,2.06f);
                waveHand.localPosition=new Vector3(.227f+.065f*Mathf.Sin(clock*10f),1.142f,.182f);
                santa.Pose(null,0,waveHand,w,Vector3.zero,false,fittedPalms);
            }
            else santa.Pose(parcel.santaLeft,give,parcel.santaRight,give*Ease(time,Open,Offer),Vector3.zero,fittedPalms,fittedPalms,under);
            guest.Pose(parcel.residentLeft,receive,parcel.residentRight,receive,Vector3.zero,fittedPalms,fittedPalms);
        }
        void Carry(float sway)
        {
            // Keep the underside at carrying height regardless of lid height.
            float depth = parcel.body.extents.y - parcel.body.center.y;
            var start = santa.carry.position;
            start.y = santa.transform.position.y + 1.215f + depth + .008f*sway;
            var shared = door.exchange.position;
            shared.y = santa.transform.position.y + 1.218f + depth;
            float forward = Ease(time,Offer,GiftTiming.Touch);
            float take = Ease(time,Release,GiftTiming.Light);
            float weight = Ease(time,GiftTiming.Touch,Release) - Ease(time,Release,Thanks);
            float thanks = Ease(time,Thanks,Thanks+.48f) - Ease(time,Thanks+.48f,Wave);
            var actor = guest.transform;
            float size = actor.lossyScale.y;
            actor.position += actor.rotation * new Vector3(.012f*thanks, 0, .012f*weight);
            var held = actor.position + actor.rotation * new Vector3(0,1.208f*size + .018f*thanks,.365f*size);
            held.y += depth;
            var offer = Vector3.Lerp(start,shared,forward);
            var direction = Quaternion.Slerp(santa.carry.rotation,door.exchange.rotation,forward);
            parcel.transform.SetPositionAndRotation(Vector3.Lerp(offer,held,take),
                Quaternion.Slerp(direction,guest.carry.rotation,take));
            float hit = Mathf.Max(Hit(contacts.x),Mathf.Max(Hit(contacts.y),Hit(contacts.z)));
            santa.Deliver(parcel,present,door.knockWrist,-door.transform.forward*(.112f*(1-hit)),contacts.z,time);
            guest.Deliver(parcel,present,null,Vector3.zero,0,time);
        }
        static void Blend(Transform target, Transform from, Transform to, float t)
        {
            target.SetPositionAndRotation(Vector3.Lerp(from.position,to.position,t),Quaternion.Slerp(from.rotation,to.rotation,t));
        }
    }
}
