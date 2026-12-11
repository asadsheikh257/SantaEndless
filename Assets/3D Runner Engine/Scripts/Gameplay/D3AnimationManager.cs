using UnityEngine;

public class D3AnimationManager : MonoBehaviour {

	public Animator m_Animator;
	private D3Controller controller;
    public const string NormalRunCadenceParameter = "NormalRunCadence";
    static readonly int NormalRunCadenceId = Animator.StringToHash(NormalRunCadenceParameter);
    bool supportsRunCadence;
    float appliedRunCadence = float.NaN;
	[HideInInspector] public float timesliding = 1f;
	[HideInInspector] public bool IsSliding = false;

	void Start() {
        controller = GetComponent<D3Controller>();
        if (m_Animator)
            foreach (var parameter in m_Animator.parameters)
                if (parameter.nameHash == NormalRunCadenceId && parameter.type == AnimatorControllerParameterType.Float)
                    supportsRunCadence = true;
        UpdateRunCadence();
	}

	private void Update()
	{
        UpdateRunCadence();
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
        m_Animator.PlayInFixedTime("Rum");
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
		m_Animator.PlayInFixedTime("Jump");
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.Jump();
		}

	}

	//Double Jump State
	public void JumpSecond() {
		m_Animator.PlayInFixedTime("JumpSecond");
	}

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
		m_Animator.PlayInFixedTime("Left");
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.TurnLeft();
		}
	}

	//Turn Right State
	public void TurnRight() {
		m_Animator.PlayInFixedTime("Right");
		if (D3EnemyController.instance)
		{
			D3EnemyController.instance.TurnRight();
		}
	}

	//Roll State
	public void Roll() {
		m_Animator.PlayInFixedTime("Sliding");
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
		m_Animator.SetBool("IsPause", true);
		m_Animator.PlayInFixedTime("Idle");
	}

	public void PauseOff()
	{
		m_Animator.SetBool("IsPause", false);
		m_Animator.PlayInFixedTime("Rum");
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
