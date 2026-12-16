using UnityEngine;

public class D3AnimationManager : MonoBehaviour {

	public Animator m_Animator;
	private D3Controller controller;
    public const string NormalRunCadenceParameter = "NormalRunCadence";
    static readonly int NormalRunCadenceId = Animator.StringToHash(NormalRunCadenceParameter);
    bool supportsRunCadence;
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
    static readonly int RunId = Animator.StringToHash("Rum");
    bool supportsGrounded, grounded, pausedAction;
    int pausedState;
    float pausedTime, groundY;
    int actionStartedFrame = -10;
	[HideInInspector] public float timesliding = 1f;
	[HideInInspector] public bool IsSliding = false;

	void Start() {
        controller = GetComponent<D3Controller>();
        if (controller)
        {
            santaVisual = transform.Find("SantaVisual");
            if (santaVisual) restPosition = santaVisual.localPosition;
        }
        capsule = GetComponent<CharacterController>(); groundY=transform.position.y;
        if (m_Animator)
            foreach (var parameter in m_Animator.parameters)
            {
                if (parameter.nameHash == NormalRunCadenceId && parameter.type == AnimatorControllerParameterType.Float)
                    supportsRunCadence = true;
                if(parameter.nameHash==GroundedId) supportsGrounded=true;
                if(parameter.nameHash==StrideId) m_Animator.SetFloat(StrideId,normalRunStrideScale);
            }
        if(normalJumpMotion && D3GUIManager.instance && !D3GUIManager.instance.AutoRun)
        { m_Animator.SetBool("IsPause",true); m_Animator.Play("Idle",0,0); }
        UpdateRunCadence();
	}

	private void Update()
	{
        UpdateRunCadence();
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
        FitJump(normalJumpMotion,1f);
		m_Animator.CrossFadeInFixedTime("Jump",.035f);
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.Jump();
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

    static bool IsNormalAction(int state) => state==JumpStateId || state==SecondStateId || state==SlideStateId;
    // Native humanoid evaluation writes the visual transform each frame.
    // Use the measured boot contact intervals after IK, leaving flight and
    // equipment poses untouched. The other foot already clears the road.
    void LateUpdate()
    {
        if (!santaVisual || !controller || !grounded || !m_Animator.isActiveAndEnabled ||
            controller.IsHoverboard || controller.isSprint || controller.IsSpecial) return;

        var state = m_Animator.GetCurrentAnimatorStateInfo(0);
        float lift;
        if (state.shortNameHash == RunId)
        {
            float phase = Mathf.Repeat(state.normalizedTime, 1f);
            lift = .022f * Contact(phase, .245f, .31f, .51f, .56f);
        }
        else if (state.shortNameHash == SlideStateId)
        {
            // The slide has a shallow initial contact and a deeper second dip.
            float t = state.normalizedTime;
            lift = .015f * Contact(t, .09f, .15f, .27f, .36f)
                 + .005f * Contact(t, .26f, .32f, .45f, .5f)
                 + .027f * Contact(t, .43f, .56f, .59f, .65f);
        }
        else return;
        santaVisual.localPosition = restPosition + Vector3.up * lift;
    }

    static float Contact(float t, float start, float planted, float release, float end)
    {
        float weight = Mathf.Min(Mathf.InverseLerp(start, planted, t), Mathf.InverseLerp(end, release, t));
        return weight * weight * (3f - 2f * weight);
    }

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
		m_Animator.PlayInFixedTime("HoverLeft");
	}

	//Turn Right State
	public void HoverRight()
	{
		m_Animator.PlayInFixedTime("HoverRight");
	}


	public void HoverBoarLeft()
	{
		m_Animator.PlayInFixedTime("HoverBoardLeft");
	}

	//Turn Right State
	public void HoverBoarRight()
	{
		m_Animator.PlayInFixedTime("HoverBoardRight");
	}

	public void HoverBoarJump()
	{
		m_Animator.PlayInFixedTime("HoverBoardJump");

	}
	public void HoverBoarRoll()
	{
		m_Animator.PlayInFixedTime("HoverBoardScroll");
		IsSliding = true;
		controller.isRoll = true;
	}

	//Turn Left State
	public void TurnLeft() {
		m_Animator.CrossFadeInFixedTime("Left", .055f, 0, 0f);
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.TurnLeft();
		}
	}

	//Turn Right State
	public void TurnRight() {
		m_Animator.CrossFadeInFixedTime("Right", .055f, 0, 0f);
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.TurnRight();
		}
	}

	//Roll State
	public void Roll() {
        // Repeated down input retains the authoritative timer and its visual phase.
        if(!IsSliding || (m_Animator.GetCurrentAnimatorStateInfo(0).shortNameHash!=SlideStateId && m_Animator.GetNextAnimatorStateInfo(0).shortNameHash!=SlideStateId))
        {
            MarkNormalAction();
		    m_Animator.CrossFadeInFixedTime("Sliding",.035f);
        }
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.Roll();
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

            m_Animator.PlayInFixedTime("Dead");

            m_Animator.SetBool("IsDead", true);
        }
		if (D3EnemyController.instance)
		{ 
        D3EnemyController.instance.IsSArrest();
        }
	}

	public void isRum()
	{
		m_Animator.SetBool("IsHoverBoard", false);
		m_Animator.SetBool("IsDead", false);
		m_Animator.PlayInFixedTime("Rum");
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.isRum();
		}
	}

	public void Floating()
	{
		m_Animator.PlayInFixedTime("Floating");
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
        bool aerial=pausedState==JumpStateId||pausedState==SecondStateId;
        bool slide=pausedState==SlideStateId;
        if(pausedAction && ((aerial&&capsule&&!capsule.isGrounded)||(slide&&controller&&controller.isRoll)))
            m_Animator.CrossFade(pausedState,.04f,0,slide?Mathf.Clamp01(1f-timesliding):pausedTime);
        else if(pausedAction && controller && (controller.IsHoverboard||controller.IsSpecial||controller.isSprint))
            m_Animator.Play(pausedState,0,pausedTime);
        else m_Animator.CrossFadeInFixedTime("Rum",.06f);
        pausedAction=false;
	}


    public void IsSpecialLeft()
    {
        m_Animator.PlayInFixedTime("IsSpecialLeft");
    }

    //Turn Right State
    public void IsSpecialRight()
    {
        m_Animator.PlayInFixedTime("IsSpecialRight");
    }

    public void IsSpecialJump()
    {
        m_Animator.PlayInFixedTime("IsSpecialJump");

    }
    public void IsSpecialRoll()
    {
        m_Animator.PlayInFixedTime("IsSpecialScroll");
        IsSliding = true;
        controller.isRoll = true;
    }

    public void IsSArrest()
    {
        m_Animator.SetBool("IsCatch", true);
        m_Animator.PlayInFixedTime("IsCatch");
    }

}
