using UnityEngine;
using System.Collections.Generic;

public class D3AnimationManager : MonoBehaviour {

	public Animator m_Animator;
	private D3Controller controller;
    public const string NormalRunCadenceParameter = "NormalRunCadence";
    static readonly int NormalRunCadenceId = Animator.StringToHash(NormalRunCadenceParameter);
    bool supportsRunCadence, supportsMagnet;
    float appliedRunCadence = float.NaN;
    [Tooltip("Measured source-stride calibration, used only by Rum's normal locomotion branch.")]
    public float normalRunStrideScale = 1f;
    public AnimationClip normalJumpMotion, secondJumpMotion;
    static readonly int StrideId=Animator.StringToHash("GroundedRunStride");
    static readonly int GroundedId=Animator.StringToHash("AnimationGrounded");
    static readonly int JumpRateId=Animator.StringToHash("JumpSpeed");
    static readonly int ActionId=Animator.StringToHash("NormalActionActive");
    static readonly int JumpStateId=Animator.StringToHash("Jump");
    static readonly int SecondStateId=Animator.StringToHash("JumpSecond");
    static readonly int SlideStateId=Animator.StringToHash("Sliding");
    CharacterController capsule;
    bool normalAction;
    Transform santaVisual;
    Vector3 restPosition;
    SantaEndlessRunner.SantaAthleticRun athleticRun;
    [SerializeField] public SantaEndlessRunner.SharedRunningContact sharedContact;
    static readonly int RunId = Animator.StringToHash("Rum");
    static readonly int DeadId = Animator.StringToHash("Dead");
    [SerializeField] AnimationCurve deathGroundCorrection;
    Transform deathHips;
    float deathAirborneHeight;
    bool deathPresentation;
    AnimatorCullingMode deathOriginalCulling;
    bool supportsGrounded, grounded, pausedAction, menuPaused;
    float menuAnimatorSpeed;
    struct FrozenBone
    {
        public Transform bone;
        public Vector3 position;
        public Quaternion rotation;
    }
    FrozenBone[] menuBones;
    static readonly int IntroId=Animator.StringToHash("SantaRunIntro");
    static readonly int FlipId = Animator.StringToHash("SantaRunningFlip");
    AnimationClip turnClip, flipClip;
    bool sharedRunInstalled, useFlipNext;
    float introOriginalSpeed=1f, introElapsed;
    AnimatorCullingMode introOriginalCulling;
    bool introActive;
    public bool PrepareRunningIntro()
    {
        if (!sharedRunInstalled || !turnClip || !m_Animator || !m_Animator.HasState(0, IntroId)) return false;
        introOriginalSpeed=m_Animator.speed;
        introOriginalCulling=m_Animator.cullingMode;
        introElapsed=0;
        introActive=true;
        m_Animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        m_Animator.SetBool("IsPause",false);
        // Evaluate the first authored sideways pose while the loader still
        // covers the world. The exact zero-time evaluation can retain bind pose.
        m_Animator.Play(IntroId,0,.02f);
        m_Animator.Update(.001f);
        return true;
    }
    public void HoldPreparedIntro()
    {
        if(introActive && m_Animator) m_Animator.speed=0;
    }
    public void PauseRunningIntro(bool paused)
    {
        if(introActive && m_Animator) m_Animator.speed=paused?0:introOriginalSpeed;
    }
    // Only the real route's HUD calls this while the game is visible. Zero
    // distance and no movement are permitted until this visual state finishes.
    public bool AdvanceRunningIntro()
    {
        if(!introActive || !m_Animator) return true;
        PauseRunningIntro(false);
        introElapsed+=Time.deltaTime;
        var state=m_Animator.GetCurrentAnimatorStateInfo(0);
        return (state.shortNameHash==IntroId && state.normalizedTime>=.98f)
             || introElapsed>=turnClip.length+0.5f;
    }
    public void FinishRunningIntro()
    {
        if(!introActive) return;
        introActive=false;
        if(m_Animator)
        {
            m_Animator.speed=introOriginalSpeed;
            m_Animator.cullingMode=introOriginalCulling;
        }
    }
    int pausedState;
    float pausedTime, groundY;
    float magnetTarget;
    bool visualAdjusted;
    static readonly int MagnetId=Animator.StringToHash("IsMagnet");
    public void MagnetPose(bool active, bool immediate=false)
    {
        magnetTarget=active?1f:0f;
        if(immediate && m_Animator && supportsMagnet) m_Animator.SetFloat(MagnetId,magnetTarget);
    }
    int actionStartedFrame = -10;
	[HideInInspector] public float timesliding = 1f;
	[HideInInspector] public bool IsSliding = false;

	void Start() {
        controller = GetComponent<D3Controller>();
        athleticRun=GetComponent<SantaEndlessRunner.SantaAthleticRun>();
        if (controller)
        {
            santaVisual = transform.Find("SantaVisual");
            if (m_Animator && m_Animator.isHuman)
                deathHips = m_Animator.GetBoneTransform(HumanBodyBones.Hips);
            if (!athleticRun && m_Animator && m_Animator.isHuman)
            {
                leftLeg = new Leg(m_Animator, true);
                rightLeg = new Leg(m_Animator, false);
            }
            if (santaVisual) restPosition = santaVisual.localPosition;
        }
        capsule = GetComponent<CharacterController>(); groundY=transform.position.y;
        if (m_Animator)
            foreach (var parameter in m_Animator.parameters)
            {
                if (parameter.nameHash == NormalRunCadenceId && parameter.type == AnimatorControllerParameterType.Float)
                    supportsRunCadence = true;
                if(parameter.nameHash==MagnetId && parameter.type==AnimatorControllerParameterType.Float) supportsMagnet=true;
                if(parameter.nameHash==GroundedId) supportsGrounded=true;
                if(parameter.nameHash==StrideId) m_Animator.SetFloat(StrideId,normalRunStrideScale);
            }
        if(m_Animator && m_Animator.runtimeAnimatorController)
        {
            sharedRunInstalled=m_Animator.HasState(0,IntroId);
            if(sharedRunInstalled)
                foreach(var clip in m_Animator.runtimeAnimatorController.animationClips)
                {
                    if(clip.name=="Shared_TurnToRun") turnClip=clip;
                    else if(clip.name=="Shared_ForwardFlip") flipClip=clip;
                }
        }
        if(sharedRunInstalled && sharedContact!=null) sharedContact.Bind(m_Animator,transform);
        if(normalJumpMotion && D3GUIManager.instance && !D3GUIManager.instance.AutoRun)
        { m_Animator.SetBool("IsPause",true); m_Animator.Play("Idle",0,0); }
        UpdateRunCadence();
	}

	private void Update()
	{
        if(menuPaused) return;
        UpdateRunCadence();
        if(supportsMagnet && m_Animator && controller && !controller.PowerPresentationPaused)
        {
            float value=m_Animator.GetFloat(MagnetId);
            if(Mathf.Abs(value-magnetTarget)<.001f)
            { if(value!=magnetTarget) m_Animator.SetFloat(MagnetId,magnetTarget); }
            else m_Animator.SetFloat(MagnetId,magnetTarget,.10f,Time.deltaTime);
        }
        if(supportsGrounded && capsule && !(D3GameAttribute.gameAttribute && D3GameAttribute.gameAttribute.pause))
        {
            bool value=capsule.isGrounded;
            if(Time.frameCount<=actionStartedFrame+1) value=false;
            if(value) groundY=transform.position.y;
            if(value!=grounded){grounded=value;m_Animator.SetBool(GroundedId,value);}
            var state=m_Animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
            bool action = Time.frameCount <= actionStartedFrame + 1 || IsNormalAction(state)
                || (m_Animator.IsInTransition(0) && IsNormalAction(m_Animator.GetNextAnimatorStateInfo(0).shortNameHash));
            SetNormalAction(action);
        }
		if (IsSliding)
		{
			if (timesliding > 0)
			{
				timesliding -= Time.deltaTime;
				if (timesliding <= 0)
				{
					IsSliding = false;
					controller.isRoll = false;
					timesliding = 1f;
				}
			}


		}
	}


	//Run State
	public void Run() {
        m_Animator.SetBool("IsPause", false);
        m_Animator.CrossFadeInFixedTime("Rum",.06f);
        UpdateRunCadence();

	}

    // Only the controller's normal Rum state consumes this parameter. Shared clips in
    // equipment/results states keep their original timing, as does Animator.speed.
    void UpdateRunCadence()
    {
        if (!supportsRunCadence || !m_Animator) return;
        var attributes = D3GameAttribute.gameAttribute;
        var game = D3GameController.instace;
        float cadence = controller && attributes && game
            ? EvaluateNormalRunCadence(attributes.speed, attributes.starterSpeed, game.speedMax)
            : 1f;
        if(sharedRunInstalled && sharedContact!=null && sharedContact.Valid)
            cadence*=Mathf.Lerp(sharedContact.cadenceScale,1f,supportsMagnet?m_Animator.GetFloat(MagnetId):0f);
        if (Mathf.Approximately(appliedRunCadence, cadence)) return;
        m_Animator.SetFloat(NormalRunCadenceId, cadence);
        appliedRunCadence = cadence;
    }

    public static float EvaluateNormalRunCadence(float speed, float referenceSpeed, float normalCap)
    {
        if (float.IsNaN(speed) || float.IsInfinity(speed) ||
            float.IsNaN(referenceSpeed) || float.IsInfinity(referenceSpeed) || referenceSpeed <= 0f ||
            float.IsNaN(normalCap) || float.IsInfinity(normalCap) || normalCap <= referenceSpeed)
            return 1f;
        // Bounded stylized stride: 1 at the start, 1.4 halfway, 1.8 at the normal cap.
        // World movement, jump/slide timers and equipment speeds remain authoritative.
        return Mathf.Lerp(1f, 1.8f, Mathf.InverseLerp(referenceSpeed, normalCap, speed));
    }

	//Jump State
	public void Jump() {
        // Keep the original jump as the first and default action. Alternate
        // only when the optional flip asset/state is available.
        if(sharedRunInstalled && useFlipNext && controller && controller.timeMagnet<=0 && flipClip && m_Animator.HasState(0,FlipId))
        {
            useFlipNext=false;
            FitJump(flipClip,1f);
            m_Animator.CrossFadeInFixedTime(FlipId,.065f,0,0f);
        }
        else
        {
            if(controller && controller.timeMagnet<=0) useFlipNext=sharedRunInstalled;
            FitJump(normalJumpMotion,1f);
            m_Animator.CrossFadeInFixedTime("Jump",.035f);
        }

	}

	//Double Jump State
	public void JumpSecond() {
        FitJump(secondJumpMotion,1.6f);
		m_Animator.CrossFadeInFixedTime("JumpSecond",.035f);
	}

    void FitJump(AnimationClip motion,float impulse)
    {
        if(!motion || !controller || controller.gravity<=0) return;
        float velocity=controller.AnimationVerticalVelocity+controller.jumpValue*impulse;
        float height=Mathf.Max(0,transform.position.y-groundY);
        float duration=(velocity+Mathf.Sqrt(velocity*velocity+2*controller.gravity*height))/controller.gravity;
        m_Animator.SetFloat(JumpRateId,motion.length/Mathf.Clamp(duration,.15f,3f));
        MarkNormalAction();
        if(supportsGrounded){grounded=false;m_Animator.SetBool(GroundedId,false);}
    }

    static readonly int FloatingStateId=Animator.StringToHash("Floating");
    static readonly int HoverLeftId=Animator.StringToHash("HoverLeft"), HoverRightId=Animator.StringToHash("HoverRight");
    static bool IsNormalAction(int state) => state==JumpStateId || state==SecondStateId || state==SlideStateId ||
        state==FloatingStateId || state==HoverLeftId || state==HoverRightId || state==FlipId;
    // The run clip travels less than the controller at sprint speed. Solve one
    // supporting leg in world space after humanoid retargeting. Never move the
    // controller, pelvis or collision root to make up the stride difference.
    struct Leg
    {
        readonly Transform hip, knee, ankle, toe;

        public Leg(Animator animator, bool left)
        {
            hip = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
            knee = animator.GetBoneTransform(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
            ankle = animator.GetBoneTransform(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
            toe = animator.GetBoneTransform(left ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
        }

        public void Plant(Vector3 root, float phase, float travel, float weight, float center)
        {
            if (!toe || !hip || !knee || !ankle) return;
            float t = Mathf.Abs(phase);
            if (t >= .19f) return;

            Vector3 h = hip.position, k = knee.position, foot = ankle.position;
            Vector3 upper = k - h, lower = foot - k;
            float a = upper.magnitude, b = lower.magnitude;
            if (a < .01f || b < .01f) return;

            // Equal and opposite travel through stance. Round off the ends
            // of the support interval before blending back to free swing.
            float over = Mathf.Max(0f, t - .045f);
            float step = Mathf.Min(t, .045f) + over / (1f + 60f * over);
            float z = center - Mathf.Sign(phase) * step * travel;
            float blend = weight * (1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.065f, .19f, t)));
            Vector3 target = foot;
            target.z += (z - (toe.position.z - root.z)) * blend;
            target.y += .043f * blend * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.038f, .098f, t));

            // Keep the ankle within reach without stretching the skeleton.
            Vector3 delta = target - h;
            float reach = (a + b) * .998f;
            float vertical = reach * reach - delta.x * delta.x - delta.z * delta.z;
            if (vertical <= 0) return;
            delta.y = Mathf.Max(delta.y, -Mathf.Sqrt(vertical));
            float distance = delta.magnitude;
            if (distance <= Mathf.Abs(a - b) + .001f) return;
            Vector3 axis = delta / distance;
            Vector3 bend = Vector3.ProjectOnPlane(upper, foot - h);
            bend = Vector3.ProjectOnPlane(bend, axis);
            if (bend.sqrMagnitude < .000001f) return;
            float along = (a * a - b * b + distance * distance) / (2f * distance);
            Vector3 joint = axis * along + bend.normalized * Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
            var orientation = ankle.rotation;
            hip.rotation = Quaternion.FromToRotation(upper, joint) * hip.rotation;
            knee.rotation = Quaternion.FromToRotation(ankle.position - knee.position, delta - joint) * knee.rotation;
            ankle.rotation = orientation;
        }
    }

    Leg leftLeg, rightLeg;
    float lastPhase, lastZ;
    int lastRunFrame = -2;
    int resumedRunFrame = -10;

    void AlignStride(AnimatorStateInfo state)
    {
        Vector3 root = transform.position;
        float phase = state.normalizedTime;
        float cycles = phase - lastPhase;
        float distance = root.z - lastZ;
        bool continuous = lastRunFrame == Time.frameCount - 1 || Time.frameCount-resumedRunFrame<=1;
        lastPhase = phase;
        lastZ = root.z;
        lastRunFrame = Time.frameCount;
        if (!continuous || cycles <= .001f || cycles > .4f || distance <= 0f) return;
        float travel = distance / cycles;
        float weight = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7f, 12.5f, controller.speedMove));
        if (weight <= 0 || travel > 7f) return;
        float offset = Mathf.Repeat(phase + .1f, 1f) - .5f;
        if (Mathf.Abs(offset) < .25f) leftLeg.Plant(root, offset, travel, weight, .032f);
        else rightLeg.Plant(root, offset - Mathf.Sign(offset) * .5f, travel, weight, .092f);
    }

    // Native humanoid evaluation writes the visual transform each frame.
    // Use the measured boot contact intervals after IK, leaving flight and
    // equipment poses untouched. The other foot already clears the road.
    void LateUpdate()
    {
        if (!controller || !m_Animator || !m_Animator.isActiveAndEnabled) return;
        if(menuPaused)
        {
            // Animator.speed=0 retains its phase, but Humanoid evaluation can
            // still replace the final presentation bones with the raw clip.
            // Keep the exact last rendered pose for the duration of the menu.
            foreach(var sample in menuBones)
                if(sample.bone) sample.bone.SetLocalPositionAndRotation(sample.position,sample.rotation);
            return;
        }
        if (visualAdjusted && santaVisual) santaVisual.localPosition=restPosition;
        visualAdjusted=false;
        var state=m_Animator.GetCurrentAnimatorStateInfo(0);
        if(introActive && sharedContact!=null && sharedContact.Valid && state.shortNameHash==IntroId)
        {
            sharedContact.Intro(state.normalizedTime*turnClip.length/1.70f,groundY);
            return;
        }
        bool transition=m_Animator.IsInTransition(0);
        var next=transition?m_Animator.GetNextAnimatorStateInfo(0):state;
        if (state.shortNameHash == DeadId || next.shortNameHash == DeadId)
        {
            // The retargeted clip drives the whole falling body. Keep normal
            // running/jump foot solvers out of this impact and its blends.
            if (deathHips && deathGroundCorrection != null && deathGroundCorrection.length > 0)
            {
                bool entering = next.shortNameHash == DeadId;
                float phase = Mathf.Clamp01((entering ? next : state).normalizedTime);
                float weight = 1f;
                if (transition)
                {
                    float blend = Mathf.Clamp01(m_Animator.GetAnimatorTransitionInfo(0).normalizedTime);
                    weight = entering ? blend : 1f - blend;
                }
                float drop = deathAirborneHeight * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, .45f, phase));
                Vector3 correction = Vector3.up * ((deathGroundCorrection.Evaluate(phase) - drop) * weight);
                if (santaVisual)
                {
                    // Santa has coat vertices bound to Bip001 as well as the
                    // Pelvis hierarchy. Shift the complete dressed visual so
                    // airborne settling cannot stretch those vertices.
                    santaVisual.position += correction;
                    visualAdjusted = true;
                }
                else deathHips.position += correction;
            }
            return;
        }
        if(sharedRunInstalled && sharedContact!=null && sharedContact.Valid &&
            (IsAerialMotion(state.shortNameHash)||IsAerialMotion(next.shortNameHash)) &&
            !controller.IsHoverboard && !controller.isSprint && !controller.IsSpecial &&
            !controller.IsPowerMounting && !controller.PowerPresentationPaused)
        {
            float height=Mathf.Max(0,transform.position.y-groundY);
            bool landed=capsule && capsule.isGrounded && Time.frameCount>actionStartedFrame+1;
            float flipPhase=state.shortNameHash==FlipId?state.normalizedTime:next.shortNameHash==FlipId?next.normalizedTime:0;
            bool approachingFlipLanding=flipPhase>.85f&&height<.30f&&controller.AnimationVerticalVelocity<=0;
            if(landed||approachingFlipLanding)
            {
                float landingWeight=landed?1:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,0,height));
                sharedContact.LandingPose(groundY-.03f+height,landingWeight);
                if(transition&&next.shortNameHash==RunId) sharedContact.PrimeRun(next);
                return;
            }
            sharedContact.Landing(groundY-.03f);
        }
        if (!grounded || controller.IsHoverboard || controller.isSprint || controller.IsSpecial ||
            controller.IsPowerMounting || controller.PowerPresentationPaused ||
            (D3GameAttribute.gameAttribute && D3GameAttribute.gameAttribute.pause))
        { return; }

        float lift=0;
        if(sharedRunInstalled && sharedContact!=null && sharedContact.Valid &&
            (state.shortNameHash==RunId || next.shortNameHash==RunId))
        {
            float blend=1;
            if(transition)
            {
                float progress=Mathf.Clamp01(m_Animator.GetAnimatorTransitionInfo(0).normalizedTime);
                blend=next.shortNameHash==RunId?progress:1-progress;
            }
            var run=next.shortNameHash==RunId?next:state;
            float magnet=supportsMagnet?m_Animator.GetFloat(MagnetId):0f;
            if(magnet<.65f)
                sharedContact.Run(run,controller.speedMove,appliedRunCadence,groundY-.03f,
                    blend*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.65f,magnet))));
            else if(athleticRun && athleticRun.enabled && !transition)
                athleticRun.FitGroundContact(state,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,1,magnet)));
        }
        else if (state.shortNameHash==RunId)
        {
            if (athleticRun && (!sharedRunInstalled || m_Animator.GetFloat(MagnetId) >= .95f))
            {
                if(athleticRun.enabled && !transition) athleticRun.FitGroundContact(state);
            }
            else if(!sharedRunInstalled)
            {
                float phase=Mathf.Repeat(state.normalizedTime,1f);
                lift=.022f*Contact(phase,.245f,.31f,.51f,.56f);
                if(!transition&&controller.timeMagnet<=0) AlignStride(state);
            }
        }
        else if (state.shortNameHash==SlideStateId)
        {
            float t=state.normalizedTime;
            lift=.015f*Contact(t,.09f,.15f,.27f,.36f)
                +.005f*Contact(t,.26f,.32f,.45f,.5f)
                +.027f*Contact(t,.43f,.56f,.59f,.65f);
        }
        else { return; }
        if(santaVisual && lift>0) { santaVisual.localPosition=restPosition+Vector3.up*lift; visualAdjusted=true; }
    }

    static float Contact(float t, float start, float planted, float release, float end)
    {
        float weight = Mathf.Min(Mathf.InverseLerp(start, planted, t), Mathf.InverseLerp(end, release, t));
        return weight * weight * (3f - 2f * weight);
    }

    static bool IsAerialMotion(int state)=>state==JumpStateId||state==SecondStateId||state==FlipId||state==FloatingStateId;

    void OnDisable()
    {
        if (santaVisual) santaVisual.localPosition = restPosition;
    }

    void SetNormalAction(bool active)
    {
        if (normalAction == active) return;
        normalAction = active;
        m_Animator.SetBool(ActionId, active);
    }

    void MarkNormalAction(){ if(supportsGrounded){actionStartedFrame=Time.frameCount;SetNormalAction(true);} }

	public void HoverLeft()
	{
		m_Animator.CrossFadeInFixedTime("HoverLeft",.08f,0,0f);
	}

	//Turn Right State
	public void HoverRight()
	{
		m_Animator.CrossFadeInFixedTime("HoverRight",.08f,0,0f);
	}


	public void HoverBoarLeft()
	{
		m_Animator.CrossFadeInFixedTime("HoverBoardLeft",.08f,0,0f);
	}

	//Turn Right State
	public void HoverBoarRight()
	{
		m_Animator.CrossFadeInFixedTime("HoverBoardRight",.08f,0,0f);
	}

	public void HoverBoarJump()
	{
		m_Animator.CrossFadeInFixedTime("HoverBoardJump",.07f,0,0f);

	}
	public void HoverBoarRoll()
	{
		m_Animator.CrossFadeInFixedTime("HoverBoardScroll",.07f,0,0f);
		IsSliding = true;
		controller.isRoll = true;
	}

	//Turn Left State
	public void TurnLeft() {
		m_Animator.CrossFadeInFixedTime("Left", .055f, 0, 0f);
	}

	//Turn Right State
	public void TurnRight() {
		m_Animator.CrossFadeInFixedTime("Right", .055f, 0, 0f);
	}

	//Roll State
	public void Roll() {
        // Repeated down input retains the authoritative timer and its visual phase.
        if(!IsSliding || (m_Animator.GetCurrentAnimatorStateInfo(0).shortNameHash!=SlideStateId && m_Animator.GetNextAnimatorStateInfo(0).shortNameHash!=SlideStateId))
        {
            MarkNormalAction();
		    m_Animator.CrossFadeInFixedTime("Sliding",.035f);
        }
		IsSliding = true;
		controller.isRoll = true;
	}

	//Dead State
	public void Dead()
	{
		if (D3Controller.instace.IsArrest)
		{
			IsSArrest();
		}
		else {
            // A real lethal obstacle hit uses the shared falling clip. The
            // controller still owns the capsule, setback and failure clock.
            deathAirborneHeight = Mathf.Max(0f, transform.position.y - groundY);
            if (!deathPresentation)
            {
                deathPresentation = true;
                deathOriginalCulling = m_Animator.cullingMode;
                m_Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            m_Animator.SetBool("IsDead", true);
            m_Animator.CrossFadeInFixedTime(DeadId, .05f, 0, 0f);
        }
	}

	public void isRum()
	{
		m_Animator.SetBool("IsHoverBoard", false);
		m_Animator.SetBool("IsDead", false);
		m_Animator.CrossFadeInFixedTime("Rum",.10f,0,0f);
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.isRum();
		}
	}

	public void Floating()
	{
		m_Animator.CrossFadeInFixedTime("Floating",.12f,0,0f);
	}

    public void RecoverFromEquipment()
    {
        if(!m_Animator || !controller) return;
        m_Animator.SetBool("IsPause",false);
        if(capsule && !capsule.isGrounded)
        {
            MarkNormalAction();
            grounded=false;
            if(supportsGrounded) m_Animator.SetBool(GroundedId,false);
            Floating();
        }
        else Run();
    }

    public void FreezeMenuPose()
    {
        if(menuPaused || !m_Animator) return;
        if(menuBones==null)
        {
            var all=new HashSet<Transform>();
            foreach(var renderer in GetComponentsInChildren<SkinnedMeshRenderer>(true))
                foreach(var bone in renderer.bones)
                    if(bone&&bone.IsChildOf(transform))
                        for(var current=bone;current&&current!=transform;current=current.parent) all.Add(current);
            if(santaVisual) all.Add(santaVisual);
            menuBones=new FrozenBone[all.Count];
            int index=0;
            foreach(var bone in all) menuBones[index++].bone=bone;
        }
        for(int i=0;i<menuBones.Length;i++)
        {
            var sample=menuBones[i];
            if(!sample.bone) continue;
            sample.position=sample.bone.localPosition;
            sample.rotation=sample.bone.localRotation;
            menuBones[i]=sample;
        }
        menuPaused=true;
        menuAnimatorSpeed=m_Animator.speed;
        m_Animator.speed=0;
    }

    public void ResumeMenuPose()
    {
        if(!menuPaused || !m_Animator) return;
        var state=m_Animator.GetCurrentAnimatorStateInfo(0);
        if(grounded && state.shortNameHash==RunId && !m_Animator.IsInTransition(0))
        {
            if(sharedRunInstalled && sharedContact!=null && sharedContact.Valid) sharedContact.Resume(state);
            if(athleticRun) athleticRun.ResumeGroundContact(state);
            else
            {
                lastPhase=state.normalizedTime;
                lastZ=transform.position.z;
                resumedRunFrame=Time.frameCount;
            }
        }
        m_Animator.speed=menuAnimatorSpeed;
        menuPaused=false;
    }

    public void ResetAction()
    {
        if(menuPaused && m_Animator) m_Animator.speed=menuAnimatorSpeed;
        if (deathPresentation)
        {
            if (m_Animator) m_Animator.cullingMode = deathOriginalCulling;
            deathPresentation = false;
            deathAirborneHeight = 0f;
        }
        menuPaused=false;
        IsSliding=false;
        timesliding=1;
        pausedAction=false;
        if(supportsGrounded) SetNormalAction(false);
    }

	public void PauseOn()
	{
        var state=m_Animator.IsInTransition(0)?m_Animator.GetNextAnimatorStateInfo(0):m_Animator.GetCurrentAnimatorStateInfo(0);
        pausedState=state.shortNameHash;pausedTime=state.normalizedTime;pausedAction=true;
		m_Animator.SetBool("IsPause", true);
		m_Animator.CrossFadeInFixedTime("Idle",.06f);
	}

	public void PauseOff()
	{
		m_Animator.SetBool("IsPause", false);
        bool aerial=pausedState==JumpStateId||pausedState==SecondStateId||pausedState==FlipId;
        bool slide=pausedState==SlideStateId;
        if(pausedAction && ((aerial&&capsule&&!capsule.isGrounded)||(slide&&controller&&controller.isRoll)))
            m_Animator.CrossFade(pausedState,.04f,0,slide?Mathf.Clamp01(1f-timesliding):pausedTime);
        else if(pausedAction && controller && (controller.IsHoverboard||controller.IsSpecial||controller.isSprint||controller.IsPowerMounting))
            m_Animator.CrossFade(pausedState,.08f,0,pausedTime);
        else if(controller && (controller.IsPowerMounting || controller.isSprint || controller.IsSpecial || controller.IsHoverboard)) { /* equipment state machine owns the ride */ }
        else m_Animator.CrossFadeInFixedTime("Rum",.10f);
        pausedAction=false;
	}


    public void IsSpecialLeft()
    {
        m_Animator.CrossFadeInFixedTime("IsSpecialLeft",.08f,0,0f);
    }

    //Turn Right State
    public void IsSpecialRight()
    {
        m_Animator.CrossFadeInFixedTime("IsSpecialRight",.08f,0,0f);
    }

    public void IsSpecialJump()
    {
        m_Animator.CrossFadeInFixedTime("IsSpecialJump",.07f,0,0f);

    }
    public void IsSpecialRoll()
    {
        m_Animator.CrossFadeInFixedTime("IsSpecialScroll",.07f,0,0f);
        IsSliding = true;
        controller.isRoll = true;
    }

    public void IsSArrest()
    {
        m_Animator.SetBool("IsCatch", true);
        m_Animator.PlayInFixedTime("IsCatch");
    }

}
