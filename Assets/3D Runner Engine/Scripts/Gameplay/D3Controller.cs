using UnityEngine;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(D3AnimationManager))]
public class D3Controller : MonoBehaviour {


    private Vector3 oldPointBefore = Vector3.zero;
    public Vector3 GetOldPoint()
    {
        return oldPointBefore;
    }

    public enum DirectionInput {
		Null, Left, Right, Up, Down
	}

	public enum Position {
		Middle, Left, Right
	}

	[HideInInspector] public int TimeToShowTheWindowDeath = 0;

	public string Name = "Player";
	public D3CoinRotation coinRotate;
	public GameObject magnetCollider;
	public float speedMove = 5;
	public float gravity = 20;
	public float jumpValue = 8;
	public bool useImmortalityOnInit = true;
    public float ImmortalityTimeWhenRevived = 2;
	public GameObject ImmortalityEffect;
	public GameObject HoverBike;
    public GameObject SpecialItem;
    public GameObject HoverBoardPositionList;
	public List<GameObject> HoverBoardList;

	//stats
	public float AddSprintTime =  0;
    public float CurrentAddSprintTime = 0;
    public float AddSprintTimeMax = 10;
    public int InitialPriceSprintTime;
    public int CurrentPriceSprintTime;

    public float AddSpecialTime = 0;
    public float CurrentAddSpecialTime = 0;
    public float AddSpecialTimeMax = 10;
    public int InitialPriceSpecialTime;
    public int CurrentPriceSpecialTime;

    public float AddMultiplyTime = 0;
    public float CurrentAddMultiplyTime = 0;
    public float AddMultiplyTimeMax = 10;
    public int InitialPriceMultiplyTime;
    public int CurrentPriceMultiplyTime;

    public float AddMagnetTime = 0;
    public float CurrentAddMagnetTime = 0;
    public float AddMagnetTimeMax = 10;
    public int InitialPriceMagnetTime;
    public int CurrentPriceMagnetTime;

    public float AddShieldTime = 0;
    public float CurrentAddShieldTime = 0;
    public float AddShieldTimeMax = 10;
    public int InitialPriceShieldTime;
    public int CurrentPriceShieldTime;


    [HideInInspector]
	public int selectHoverBoardr;
	[HideInInspector]
	public bool IsHoverboard;

	public ParticleSystem EffectHover;


	[HideInInspector]
	public bool isRoll;
	[HideInInspector]
	public bool isDoubleJump;
	[HideInInspector]
	public bool isMultiply;
	[HideInInspector]
	public bool isSprint;
	[HideInInspector]
	public bool IsSpecial = false;
	[HideInInspector]
	public CharacterController characterController;

	[HideInInspector]
	public float timeSprint;
	[HideInInspector]
	public float timeMagnet;
	[HideInInspector]
	public float _ImmortalityTime;
	[HideInInspector]
	public bool IsImmortality = false;
	[HideInInspector]
	public bool IsImmortalityAnimation = false;
	[HideInInspector]
	public float timeMultiply;
	[HideInInspector]
	public float timeJump;
	[HideInInspector]
	public bool EnableControl = true;
	[HideInInspector]
	public float timeSpecial;

	public bool activeInput;
	private bool jumpSecond;

	private Vector3 moveDir;
    // Read-only presentation input; translation and impulses remain authoritative here.
    internal float AnimationVerticalVelocity => moveDir.y;
	private Vector2 currentPos;

	private Position positionStand;
	public DirectionInput directInput;
	private D3AnimationManager animationManager;

	private Vector3 direction;
	private Vector3 currectPosCharacter;

	public static D3Controller instace;

	bool AniHoverBike = false;

	float gravitysave;


	bool ForRocket = false;
	bool AnimationForRocket = false;

    bool ForSpecial = false;
    bool AnimationForSpecial = false;
    bool AnimationSpecial = false;
    float runningSpeedBeforeRide;
    int speedStepsBeforeRide;
    SantaEndlessRunner.SantaEquipmentVisuals equipmentVisuals;
    Coroutine magnetTimer,jumpTimer,multiplyTimer,rideTimer;
    public bool IsPowerMounting => ForRocket || ForSpecial;
    public bool IsRocketMounting => ForRocket;
    // Internal pauseInSpecial keeps the HUD active during mounting. A genuine
    // menu pause or router suspension is different and must freeze effects.
    public bool PowerPresentationPaused => D3GUIManager.instance && D3GUIManager.instance.santaUI &&
        (SantaEndless.UI.SantaFlow.Busy || D3GUIManager.instance.santaUI.CurrentPanel!="GameplayHUD");
	[HideInInspector]
	public bool ControlSpecial = false;
    [HideInInspector]
    public bool ColActivate = false;
    [HideInInspector]
    public bool IsArrest = true;
    int FirstLaunchData = 0;

	bool StopPlayer = false;

    //Check item collider

    public void LoadData()
	{
        CurrentAddSprintTime = 0;
        CurrentAddSpecialTime = 0;
        CurrentAddMultiplyTime = 0;
        CurrentAddMagnetTime = 0;
        CurrentAddShieldTime = 0;

        CurrentPriceSprintTime = 0;
        CurrentPriceSpecialTime = 0;
        CurrentPriceMultiplyTime = 0;
        CurrentPriceMagnetTime = 0;
        CurrentPriceShieldTime = 0;
        FirstLaunchData = PlayerPrefs.GetInt(gameObject.name + "FirstLaunchData");
        if (FirstLaunchData == 0)
        {
			CurrentAddSprintTime = AddSprintTime;
            CurrentAddSpecialTime = AddSpecialTime;
            CurrentAddMultiplyTime = AddMultiplyTime;
            CurrentAddMagnetTime = AddMagnetTime;
            CurrentAddShieldTime = AddShieldTime;

			CurrentPriceSprintTime = InitialPriceSprintTime;
            CurrentPriceSpecialTime = InitialPriceSpecialTime;
            CurrentPriceMultiplyTime = InitialPriceMultiplyTime;
            CurrentPriceMagnetTime = InitialPriceMagnetTime;
            CurrentPriceShieldTime = InitialPriceShieldTime;

            PlayerPrefs.SetFloat(gameObject.name + "SprintTime", CurrentAddSprintTime);
            PlayerPrefs.SetFloat(gameObject.name + "SpecialTime", CurrentAddSpecialTime);
            PlayerPrefs.SetFloat(gameObject.name + "MultiplyTime", CurrentAddMultiplyTime);
            PlayerPrefs.SetFloat(gameObject.name + "MagnetTime", CurrentAddMagnetTime);
            PlayerPrefs.SetFloat(gameObject.name + "ShieldTime", CurrentAddShieldTime);

            PlayerPrefs.SetInt(gameObject.name + "CurrentPriceSprintTime", CurrentPriceSprintTime);
            PlayerPrefs.SetInt(gameObject.name + "CurrentPriceSpecialTime", CurrentPriceSpecialTime);
            PlayerPrefs.SetInt(gameObject.name + "CurrentPriceMultiplyTime", CurrentPriceMultiplyTime);
            PlayerPrefs.SetInt(gameObject.name + "CurrentPriceMagnetTime", CurrentPriceMagnetTime);
            PlayerPrefs.SetInt(gameObject.name + "CurrentPriceShieldTime", CurrentPriceShieldTime);
#if UNITY_EDITOR
            // Runtime preference initialization must not save every dirty owner asset.
            // The configured defaults and PlayerPrefs keys above remain authoritative.
            if (!Application.isPlaying) { PrefabUtility.RecordPrefabInstancePropertyModifications(gameObject); AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); }
#endif

			PlayerPrefs.SetInt(gameObject.name + "FirstLaunchData", 1);
        }
        if (FirstLaunchData == 1)
        {
            CurrentAddSprintTime = PlayerPrefs.GetFloat(gameObject.name + "SprintTime");
            CurrentAddSpecialTime = PlayerPrefs.GetFloat(gameObject.name + "SpecialTime"); 
            CurrentAddMultiplyTime = PlayerPrefs.GetFloat(gameObject.name + "MultiplyTime"); 
            CurrentAddMagnetTime = PlayerPrefs.GetFloat(gameObject.name + "MagnetTime"); 
            CurrentAddShieldTime = PlayerPrefs.GetFloat(gameObject.name + "ShieldTime"); 

            CurrentPriceSprintTime = PlayerPrefs.GetInt(gameObject.name + "CurrentPriceSprintTime"); 
            CurrentPriceSpecialTime = PlayerPrefs.GetInt(gameObject.name + "CurrentPriceSpecialTime");
            CurrentPriceMultiplyTime = PlayerPrefs.GetInt(gameObject.name + "CurrentPriceMultiplyTime");
            CurrentPriceMagnetTime = PlayerPrefs.GetInt(gameObject.name + "CurrentPriceMagnetTime");
            CurrentPriceShieldTime = PlayerPrefs.GetInt(gameObject.name + "CurrentPriceShieldTime");

        }

	}

    public void SaveData()
    {
        PlayerPrefs.SetInt(gameObject.name + "CurrentPriceSprintTime", CurrentPriceSprintTime);
        PlayerPrefs.SetInt(gameObject.name + "CurrentPriceSpecialTime", CurrentPriceSpecialTime);
        PlayerPrefs.SetInt(gameObject.name + "CurrentPriceMultiplyTime", CurrentPriceMultiplyTime);
        PlayerPrefs.SetInt(gameObject.name + "CurrentPriceMagnetTime", CurrentPriceMagnetTime);
        PlayerPrefs.SetInt(gameObject.name + "CurrentPriceShieldTime", CurrentPriceShieldTime);

        PlayerPrefs.SetFloat(gameObject.name + "SprintTime", CurrentAddSprintTime);
        PlayerPrefs.SetFloat(gameObject.name + "SpecialTime", CurrentAddSpecialTime);
        PlayerPrefs.SetFloat(gameObject.name + "MultiplyTime", CurrentAddMultiplyTime);
        PlayerPrefs.SetFloat(gameObject.name + "MagnetTime", CurrentAddMagnetTime);
        PlayerPrefs.SetFloat(gameObject.name + "ShieldTime", CurrentAddShieldTime);

    }

    public void AddSprintTimeVoid(int multiply)
	{
		LoadData();

        float sum = CurrentAddSprintTime += 2;
		CurrentPriceSprintTime = CurrentPriceSprintTime * multiply;

        if (sum < AddSprintTimeMax)
		{
            CurrentAddSprintTime += 2;
		}
		else {
            CurrentAddSprintTime = AddSprintTimeMax;
        }
        SaveData();

    }
    public void AddSpecialTimeVoid(int multiply)
    {
        LoadData();
        float sum = CurrentAddSpecialTime += 2;
        CurrentPriceSpecialTime = CurrentPriceSpecialTime * multiply;
        if (sum < AddSpecialTimeMax)
        {
            CurrentAddSpecialTime += 2;
        }
        else
        {
            CurrentAddSpecialTime = AddSpecialTimeMax;
        }
        SaveData();
    }
    public void AddMultiplyTimeVoid(int multiply)
    {
        LoadData();
        float sum = CurrentAddMultiplyTime += 2;
        CurrentPriceMultiplyTime = CurrentPriceMultiplyTime * multiply;
        if (sum < AddMultiplyTimeMax)
        {
            CurrentAddMultiplyTime += 2;
        }
        else
        {
            CurrentAddMultiplyTime = AddMultiplyTimeMax;
        }
        SaveData();
    }
    public void AddMagnetTimeVoid(int multiply)
    {
        LoadData();
        float sum = CurrentAddMagnetTime += 2;
        CurrentPriceMagnetTime = CurrentPriceMagnetTime * multiply;
		Debug.Log(CurrentPriceMagnetTime);
        if (sum < AddMagnetTimeMax)
        {
            CurrentAddMagnetTime += 2;
        }
        else
        {
            CurrentAddMagnetTime = AddMagnetTimeMax;
        }
        SaveData();
    }
    public void AddShieldTimeVoid(int multiply)
    {
        LoadData();
        float sum = CurrentAddShieldTime += 2;
        CurrentPriceShieldTime = CurrentPriceShieldTime * multiply;
        if (sum < AddShieldTimeMax)
        {
            CurrentAddShieldTime += 2;
        }
        else
        {
            CurrentAddShieldTime = AddShieldTimeMax;
        }
        SaveData();
    }

    void OnTriggerEnter(Collider col) {
		if (ColActivate)
		{
			if (col.tag == "Item")
			{
                if (col.GetComponent<D3Item>())
                {

                    if (col.GetComponent<D3Item>().useAbsorb)
                    {
                        col.GetComponent<D3Item>().useAbsorb = false;
                        col.GetComponent<D3Item>().StopAllCoroutines();
                    }


                    var item = col.GetComponent<D3Item>();
                    bool board = IsHoverboard;
                    float health = D3GameAttribute.gameAttribute.life;
                    item.ItemGet(CurrentAddSprintTime, CurrentAddSpecialTime, CurrentAddMultiplyTime, CurrentAddMagnetTime, CurrentAddShieldTime);
                    bool lostBoard = board && !IsHoverboard;
                    if (D3EnemyController.instance && (lostBoard || D3GameAttribute.gameAttribute.life < health))
                        D3EnemyController.instance.Mistake(lostBoard ? 2 : 3);
                }
                if (col.TryGetComponent<D3EnemyController>(out var officer))
                    officer.TryCatch();
            }
        }
	}

    void Start() {
        //Set state character
        instace = this;

        LoadData();

        IsArrest = false;
        ColActivate = true;
        if (HoverBike != null)
        {
            HoverBike.SetActive(false);
        }
        if (SpecialItem != null)
        {
            SpecialItem.SetActive(false);
        }

        for (int i = 0; HoverBoardList.Count > i; i++)
        {
            if (HoverBoardList[i] != null)
            {
                HoverBoardList[i].SetActive(false);
            }

        }
        if (magnetCollider.GetComponent<D3Magnet>() != null)
        {
            if (magnetCollider.GetComponent<D3Magnet>().ObjectMagnet != null)
            {
                magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.SetActive(false);
            }

        }

        if (ImmortalityEffect != null)
        {
            ImmortalityEffect.SetActive(false);
        }

        selectHoverBoardr = PlayerPrefs.GetInt("selectHoverBoardr");
        characterController = this.GetComponent<CharacterController>();
        animationManager = this.GetComponent<D3AnimationManager>();
        speedMove = D3GameAttribute.gameAttribute.speed;
        TimeToShowTheWindowDeath = D3GameAttribute.gameAttribute.TimeToShowTheWindowDeath;
        jumpSecond = false;
        if (magnetCollider.GetComponent<D3Magnet>() != null)
        {
            magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.gameObject.SetActive(false);

            magnetCollider.SetActive(false);
        }
        equipmentVisuals=gameObject.AddComponent<SantaEndlessRunner.SantaEquipmentVisuals>();
        equipmentVisuals.Initialize(this);
        Invoke("WaitStart", 0.2f);
    }

	//Reset state,variable when character die
	public void Reset() {
        ColActivate = false;
		if (D3PanelBestScore.instance)
		{
			D3PanelBestScore.instance.ResetPanel();

        }
        ClearPowerEffects();
        animationManager.m_Animator.SetBool("IsCatch", false);
        positionStand = Position.Middle;
        EnableControl = true;
        IsArrest = false;
        jumpSecond = false;
        moveDir=Vector3.zero;
        direction=Vector3.zero;
        directInput=DirectionInput.Null;

        if (IsHoverboard)
        {
            animationManager.m_Animator.SetBool("IsHoverBoard", true);
        }
        else
        {
            animationManager.isRum();
        }

        if (D3GameController.instace != null)
        {
            transform.position = D3GameController.instace.posStart;
        }
		LoadData();
        StopAllCoroutines();
        StartCoroutine(UpdateAction());
    }

    // Used when the run actually ends and when a new life is initialized.
    // The gameplay root, result distance and gift receipt stay with the run.
    void ClearPowerEffects()
    {
        if(magnetTimer!=null) StopCoroutine(magnetTimer);
        if(jumpTimer!=null) StopCoroutine(jumpTimer);
        if(multiplyTimer!=null) StopCoroutine(multiplyTimer);
        if(rideTimer!=null) StopCoroutine(rideTimer);
        magnetTimer=jumpTimer=multiplyTimer=rideTimer=null;
        if((isSprint||ForRocket)&&EffectHover) EffectHover.Play();
        if(gravity<=0&&gravitysave>0) gravity=gravitysave;
        isSprint=IsSpecial=ControlSpecial=ForRocket=ForSpecial=false;
        AniHoverBike=AnimationForRocket=AnimationForSpecial=AnimationSpecial=false;
        isRoll=isDoubleJump=isMultiply=IsImmortality=IsImmortalityAnimation=false;
        timeSprint=timeSpecial=timeJump=timeMagnet=timeMultiply=_ImmortalityTime=0;
        jumpSecond=false;
        animationManager.MagnetPose(false,true);
        animationManager.ResetAction();
        animationManager.m_Animator.SetBool("isSprint",false);
        animationManager.m_Animator.SetBool("ForRocket",false);
        animationManager.m_Animator.SetBool("IsSpecial",false);
        animationManager.m_Animator.SetBool("GetItemSpecial",false);
        var magnet=magnetCollider.GetComponent<D3Magnet>();
        if(magnet&&magnet.ObjectMagnet) magnet.ObjectMagnet.SetActive(false);
        magnetCollider.SetActive(false);
        if(HoverBike) HoverBike.SetActive(false);
        if(SpecialItem) SpecialItem.SetActive(false);
        if(ImmortalityEffect) ImmortalityEffect.SetActive(false);
        if(equipmentVisuals) equipmentVisuals.Clear();
    }

	void WaitStart() {
		StartCoroutine(UpdateAction());
	}

    private void FixedUpdate()
    {
        if (transform.position.y < 0f)
        {
            transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
        }
    }
    private void Update()
	{
        if (StopPlayer && D3GUIManager.instance && (!D3GUIManager.instance.santaUI ||
            (D3GUIManager.instance.santaUI.Ready && !SantaEndless.UI.SantaFlow.Busy &&
             D3GUIManager.instance.santaUI.CurrentPanel == "GameplayHUD" && !D3GameAttribute.gameAttribute.pause)))
        {
            if (EnableControl)
            {
                if (!D3GUIManager.instance.AutoRun)
                {
                    if (D3GUIManager.instance.KeyInputContinueRun)
                    {
                        if (D3InputSystem.StartRunIsPressed)
                        {
							InitRunFirstTime();
                        }
                    }
                    if (D3GUIManager.instance.TouchInputContinueRun)
                    {
                        if (D3InputSystem.PointerPressedThisFrame)
                        {
							InitRunFirstTime();
                        }
                    }
                }
            }
        }
        if (PowerPresentationPaused) return;
        if (isSprint)
        {
            if (transform.position.y != D3PatternSystem.instance.PositionYItemRocket)
            {
                transform.position = new Vector3(transform.position.x, D3PatternSystem.instance.PositionYItemRocket, transform.position.z);
            }

            if (timeSprint > 0)
            {
                if (!AniHoverBike)
                {
                    AniHoverBike = true;
                    if (!IsSpecial)
                    {
                        animationManager.m_Animator.SetBool("isSprint", true);
                        if (HoverBike != null)
                        {
                            if (EffectHover != null)
                            {
                                EffectHover.Play();
                            }
                            HoverBike.SetActive(true);
                        }
                        if (D3EnemyController.instance)
                        {
                            D3EnemyController.instance.statusPlay = false;

                        }
                    }

                }

            }
        }

        if (ForRocket)
        {
            if (!AnimationForRocket)
            {
                if (IsSpecial)
                {
                    animationManager.m_Animator.SetBool("GetItemSpecial", true);
                    animationManager.m_Animator.CrossFadeInFixedTime("GetItemSpecial",.12f,0,0f);
                }
                else
                {
                    animationManager.m_Animator.SetBool("ForRocket", true);
                    animationManager.m_Animator.CrossFadeInFixedTime("TransitionForRocket",.12f,0,0f);

                }
                AnimationForRocket = true;

            }
        }
        else
        {
            if (IsSpecial)
            {
                animationManager.m_Animator.SetBool("GetItemSpecial", false);
            }
            else
            {
                animationManager.m_Animator.SetBool("ForRocket", false);
            }
            AnimationForRocket = false;
        }


        if (IsSpecial)
        {
            if (timeSpecial > 0)
            {
                if (!AnimationSpecial)
                {
                    AnimationSpecial = true;
                    animationManager.m_Animator.SetBool("IsSpecial", true);

                    if (SpecialItem != null)
                    {
                        SpecialItem.SetActive(true);
                    }
                }
                timeSpecial = Mathf.Max(0,timeSpecial-Time.deltaTime);
                if (D3EnemyController.instance)
                {
                    D3EnemyController.instance.statusPlay = false;

                }

            }
            if (timeSpecial <= 0)
            {
                IsSpecial = false;
                AnimationSpecial = false;
                animationManager.m_Animator.SetBool("IsSpecial", false);
                if (SpecialItem != null)
                {
                    SpecialItem.SetActive(false);

                }
                RestoreRunningSpeed();
                animationManager.RecoverFromEquipment();
                if (D3EnemyController.instance)
                {
                    if (!D3EnemyController.instance.statusPlay)
                    {
                        D3EnemyController.instance.UpdateResetTime();
                    }
                }

            }
        }

        if (ForSpecial)
        {
            if (!AnimationForSpecial)
            {
                animationManager.m_Animator.SetBool("GetItemSpecial", true);
                animationManager.m_Animator.CrossFadeInFixedTime("GetItemSpecial",.12f,0,0f);
                AnimationForSpecial = true;
            }
        }
        else
        {
            animationManager.m_Animator.SetBool("GetItemSpecial", false);
            AnimationForSpecial = false;
        }

        if (IsImmortality)
        {
            if (_ImmortalityTime > 0)
            {
                _ImmortalityTime -= Time.deltaTime;

            }

            if (_ImmortalityTime <= 0)
            {
                IsImmortality = false;
                if (IsImmortalityAnimation)
                {
                    if (ImmortalityEffect != null)
                    {
                        ImmortalityEffect.SetActive(false);
                    }
                    IsImmortalityAnimation = false;
                }
            }
        }
    }

    // No extra movement impulse on the intro's final frame. The existing
    // movement coroutine resumes on the next normal gameplay tick.
    public void BeginRunningAfterIntro()
    {
        if(!D3GUIManager.instance || !D3GameAttribute.gameAttribute || D3GUIManager.instance.AutoRun) return;
        StopPlayer=false;
        animationManager.Run();
        D3GUIManager.instance.BeginRunning();
        D3GameAttribute.gameAttribute.isPlaying=true;
        D3GameAttribute.gameAttribute.pause=false;
        if(D3GameController.instace) D3GameController.instace.InstantiateEnemy();
    }

	void InitRunFirstTime()
	{
		D3GUIManager.instance.BeginRunning();
        moveDir += this.transform.TransformDirection(Vector3.forward * speedMove);
        moveDir.y -= gravity * Time.deltaTime;
        CheckSideCollision();
        characterController.Move((moveDir + direction) * Time.deltaTime);
        if (D3GameAttribute.gameAttribute)
        {
            D3GameAttribute.gameAttribute.Pause(false);
        }
        animationManager.PauseOff();
		if (D3GameController.instace)
		{
            if (D3GameController.instace.UseEnemyFollower)
            {
				D3GameController.instace.InstantiateEnemy();
            }
        }
        StopPlayer = false;
    }

	//Update Loop
	IEnumerator UpdateAction() {

		while (D3GameAttribute.gameAttribute.life > 0) {

			if (D3GameAttribute.gameAttribute.pause == false && D3GameAttribute.gameAttribute.isPlaying && D3PatternSystem.instance.loadingComplete && D3GUIManager.instance) {

				if (D3GUIManager.instance.KeyInput)
				{
					KeyInput();
				}

				if (D3GUIManager.instance.TouchInput) {
					DirectionAngleInput();
				}
				CheckLane();
				MoveForward();
			}
			yield return null;
		}

        ClearPowerEffects();
		StartCoroutine(MoveBack());

		Dead();


        DisebleHoverboard(false);
		yield return new WaitForSeconds(TimeToShowTheWindowDeath);

		D3GameController.instace.StartCoroutine(D3GameController.instace.ResetGame());

	}

	void Dead() {
        animationManager.Dead();
	}

	IEnumerator MoveBack() {
		float z = transform.position.z - 0.5f;
		bool complete = false;
		while (complete == false) {
			transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x, transform.position.y, z), 2 * Time.deltaTime);
			if ((transform.position.z - z) < 0.05f) {
				complete = true;
			}
			yield return 0;
		}

		yield return 0;
	}

	public void PauseOn()
	{
        animationManager.PauseOn();
	}

	public void PauseOff()
	{
        animationManager.PauseOff();
	}

	private void MoveForward() {
		speedMove = D3GameAttribute.gameAttribute.speed;

		if (characterController.isGrounded) {
			moveDir = Vector3.zero;
			if (directInput == DirectionInput.Up) {
				Jump();
				if (isDoubleJump) {
					jumpSecond = true;
				}
			}
		} else {
			if (directInput == DirectionInput.Down) {
				QuickGround();
			}
			if (directInput == DirectionInput.Up) {
				if (jumpSecond) {
					JumpSeccond();
					jumpSecond = false;
				}
			}

		}
		moveDir.z = 0;
		if (D3GUIManager.instance)
		{
			if (!D3GUIManager.instance.AutoRun)
			{
                if (D3GameAttribute.gameAttribute)
                {
                    D3GameAttribute.gameAttribute.Pause(true);
                }
                animationManager.PauseOn();
                StopPlayer = true;
				if (D3GUIManager.instance.ImgInfoToRun != null)
				{
                    D3GUIManager.instance.ImgInfoToRun.SetActive(true);
                }
            }
			else {
                moveDir += this.transform.TransformDirection(Vector3.forward * speedMove);
            }
		}
        moveDir.y -= gravity * Time.deltaTime;
        CheckSideCollision();
		characterController.Move((moveDir + direction) * Time.deltaTime);
	}

	private bool checkSideCollision;
	private float countDeleyInput;

	private void CheckSideCollision() {
        bool blocked = checkSideCollision;
		if (positionStand == Position.Right) {
			if ((int)characterController.collisionFlags == 5 || characterController.collisionFlags == CollisionFlags.Sides) {
				if (transform.position.x < 1.75f && checkSideCollision == false) {
					D3CameraFollow.instace.ActiveShake();
					positionStand = Position.Middle;
					checkSideCollision = true;
				}
			}
		}

		if (positionStand == Position.Left) {
			if ((int)characterController.collisionFlags == 5 || characterController.collisionFlags == CollisionFlags.Sides) {
				if (transform.position.x > -1.75f && checkSideCollision == false) {
					D3CameraFollow.instace.ActiveShake();
					positionStand = Position.Middle;
					checkSideCollision = true;
				}
			}
		}

		if (positionStand == Position.Middle) {
			if ((int)characterController.collisionFlags == 5 || characterController.collisionFlags == CollisionFlags.Sides) {
				if (transform.position.x < -0.05f && checkSideCollision == false) {
					D3CameraFollow.instace.ActiveShake();
					positionStand = Position.Left;

					checkSideCollision = true;
				} else if (transform.position.x > 0.05f && checkSideCollision == false) {
					D3CameraFollow.instace.ActiveShake();
					positionStand = Position.Right;
					checkSideCollision = true;
				}
			}
		}

		if (!blocked && checkSideCollision && D3EnemyController.instance)
            D3EnemyController.instance.Mistake(1);

        if (checkSideCollision == true) {
			countDeleyInput += Time.deltaTime;
			if (countDeleyInput >= 1f) {
				checkSideCollision = false;
				countDeleyInput = 0;
			}
		}
	}

	private void QuickGround() {
		if (!isSprint)
		{
			moveDir.y -= jumpValue * 3;
		}
	}

	public void Revive()
	{
        Reset();
        ActivateImmortality();
	}
	//Jump State
	private void Jump() {
		if (!isSprint)
		{

			D3SoundManager.instance.PlayingSound("Jump");
			if (IsHoverboard && !IsSpecial)
			{
				animationManager.HoverBoarJump();
			}
            if (IsSpecial)
            {
                animationManager.IsSpecialJump();
            }
            if (!IsHoverboard && !IsSpecial)
            {
				animationManager.Jump();
			}
			moveDir.y += jumpValue;
        }
	}

	private void JumpSeccond() {
		if (!isSprint)
		{
			if (IsHoverboard)
			{
				animationManager.HoverBoarJump();
			}
            if (IsSpecial)
            {
                animationManager.IsSpecialJump();
            }
            if (!IsHoverboard && !IsSpecial)
            {
				animationManager.JumpSecond();
			}
			moveDir.y += jumpValue * 1.6f;
		}
	}

	public void ActivateHoverboard()
	{
		if (!IsHoverboard && !IsPowerMounting && !isSprint && !IsSpecial)
		{
			for (int i = 0; HoverBoardList.Count > i; i++)
			{
				if (HoverBoardList[i] != null && i == selectHoverBoardr)
				{
					if (EffectHover != null)
					{
						EffectHover.Play();
					}
					HoverBoardList[i].SetActive(true);
					IsHoverboard = true;
					animationManager.m_Animator.SetBool("IsHoverBoard", true);
                    animationManager.m_Animator.CrossFadeInFixedTime(
                        characterController.isGrounded?"HoverBoardRum":"HoverBoardJump",.14f,0,0f);
				}

			}
		}

	}
    public void DisebleHoverboard() => DisebleHoverboard(true);
	void DisebleHoverboard(bool recoverPose)
	{
        if(!IsHoverboard) return;
		IsHoverboard = false;
		for (int i = 0; HoverBoardList.Count > i; i++)
		{
			if (HoverBoardList[i] != null && i == selectHoverBoardr)
			{
				if (EffectHover != null)
				{
					EffectHover.Play();
				}
				HoverBoardList[i].SetActive(false);
			}

		}
		animationManager.m_Animator.SetBool("IsHoverBoard", false);
        if(recoverPose) animationManager.RecoverFromEquipment();
	}

	private void CheckLane() {
		if (positionStand == Position.Middle) {
			if (directInput == DirectionInput.Right) {
                if (characterController.isGrounded && timeSprint <= 0 && timeSpecial <= 0) {

					if (IsHoverboard)
					{
						animationManager.HoverBoarRight();
					}
					else
					{
						animationManager.TurnRight();
					}
				}
				if (timeSprint > 0 && !IsSpecial)
				{
					animationManager.HoverRight();
				}
                if (timeSpecial > 0)
                {
                    animationManager.IsSpecialRight();
                }
                positionStand = Position.Right;
				//Play sfx when step
				D3SoundManager.instance.PlayingSound("Step");
			} else if (directInput == DirectionInput.Left) {
                if (characterController.isGrounded && timeSprint <= 0 && timeSpecial <= 0)
				{
					if (IsHoverboard)
					{
						animationManager.HoverBoarLeft();
					}
					else
					{
						animationManager.TurnLeft();
					}

				}
				if (timeSprint > 0 && !IsSpecial)
				{
					animationManager.HoverLeft();
				}
                if (timeSpecial > 0)
                {
                    animationManager.IsSpecialLeft();
                }
                positionStand = Position.Left;
				//Play sfx when step
				D3SoundManager.instance.PlayingSound("Step");
			}

			//transform.position = Vector3.Lerp(transform.position, new Vector3(0,transform.position.y,transform.position.z), 6 * Time.deltaTime);
			if (transform.position.x > 0.1f) {
				direction = Vector3.Lerp(direction, Vector3.left * 6, Time.deltaTime * 500);
			} else if (transform.position.x < -0.1f) {
				direction = Vector3.Lerp(direction, Vector3.right * 6, Time.deltaTime * 500);
			} else {
				direction = Vector3.zero;
				checkSideCollision = false;
				transform.position = Vector3.Lerp(transform.position, new Vector3(0, transform.position.y, transform.position.z), 6 * Time.deltaTime);
			}
		} else if (positionStand == Position.Left) {
			if (directInput == DirectionInput.Right) {
                if (characterController.isGrounded && timeSprint <= 0 && timeSpecial <= 0)
				{
					if (IsHoverboard)
					{
						animationManager.HoverBoarRight();
					}
					else
					{
						animationManager.TurnRight();
					}

				}
				if (timeSprint > 0 && !IsSpecial)
				{

					animationManager.HoverRight();
				}
                if (timeSpecial > 0)
                {

                    animationManager.IsSpecialRight();
                }
                positionStand = Position.Middle;
				//Play sfx when step
				D3SoundManager.instance.PlayingSound("Step");
			}
			//transform.position = Vector3.Lerp(transform.position, new Vector3(-1.8f,transform.position.y,transform.position.z), 6 * Time.deltaTime);
			if (transform.position.x > -1.8f) {
				direction = Vector3.Lerp(direction, Vector3.left * 6, Time.deltaTime * 500);
			} else {
				direction = Vector3.zero;
				checkSideCollision = false;
				transform.position = Vector3.Lerp(transform.position, new Vector3(-1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
			}
		} else if (positionStand == Position.Right) {
			if (directInput == DirectionInput.Left) {
                if (characterController.isGrounded && timeSprint <= 0 && timeSpecial <= 0)
				{
					if (IsHoverboard)
					{
						animationManager.HoverBoarLeft();
					}
					else
					{
						animationManager.TurnLeft();
					}

				}
				if (timeSprint > 0 && !IsSpecial)
				{
					animationManager.HoverLeft();
				}
                if (timeSpecial > 0)
                {
                    animationManager.IsSpecialLeft();
                }
                positionStand = Position.Middle;
				//Play sfx when step
				D3SoundManager.instance.PlayingSound("Step");
			}
			//transform.position = Vector3.Lerp(transform.position, new Vector3(1.8f,transform.position.y,transform.position.z), 6 * Time.deltaTime);
			if (transform.position.x < 1.8f) {
				direction = Vector3.Lerp(direction, Vector3.right * 6, Time.deltaTime * 500);
			} else {
				direction = Vector3.zero;
				checkSideCollision = false;
				transform.position = Vector3.Lerp(transform.position, new Vector3(1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
			}
		}
        else
        {
            direction = Vector3.zero;
            checkSideCollision = false;
            transform.position = Vector3.Lerp(transform.position, new Vector3(1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
        }

        if (directInput == DirectionInput.Down && timeSprint <= 0 && timeSpecial <=0)
		{
            if (IsHoverboard)
			{
				animationManager.HoverBoarRoll();
			}
			else
			{
				animationManager.Roll();
			}
			//Play sfx when roll
			D3SoundManager.instance.PlayingSound("Roll");
		}
        if (directInput == DirectionInput.Down && timeSprint <= 0 && timeSpecial > 0)
        {
            animationManager.IsSpecialRoll();
            
            //Play sfx when roll
            D3SoundManager.instance.PlayingSound("Roll");
        }

    }

	//Key input method

	private void KeyInput()
	{
		if (EnableControl)
		{
			if (D3InputSystem.AnyKeyPressedThisFrame())
			{
				activeInput = true;
			}

			if (activeInput && checkSideCollision == false)
			{
				if (D3InputSystem.LeftPressedThisFrame)
				{
					directInput = DirectionInput.Left;
					activeInput = false;
				}
				else

				if (D3InputSystem.RightPressedThisFrame)
				{
					directInput = DirectionInput.Right;
					activeInput = false;
				}
				else

				if (D3InputSystem.JumpPressedThisFrame)
				{
					directInput = DirectionInput.Up;
					activeInput = false;
				}
				else

				if (D3InputSystem.SlidePressedThisFrame)
				{
					directInput = DirectionInput.Down;
					activeInput = false;
				}
			}
			else
			{
				directInput = DirectionInput.Null;
			}
		}

	}

	private void DirectionAngleInput() {
		if (EnableControl)
		{
			if (D3InputSystem.PointerPressedThisFrame)
			{
				currentPos = D3InputSystem.PointerPosition;
				activeInput = true;
			}

			if (D3InputSystem.PointerIsPressed && checkSideCollision == false)
			{
				if (activeInput)
				{
					Vector2 pointerPosition = D3InputSystem.PointerPosition;
					float ang = D3CalculateAngle.GetAngle(currentPos, pointerPosition);
					if ((pointerPosition.x - currentPos.x) > 20)
					{
						if (ang < 45 && ang > -45)
						{
							directInput = DirectionInput.Right;
							activeInput = false;
						}
						else if (ang >= 45)
						{
							directInput = DirectionInput.Up;
							activeInput = false;
						}
						else if (ang <= -45)
						{
							directInput = DirectionInput.Down;
							activeInput = false;
						}
					}
					else if ((pointerPosition.x - currentPos.x) < -20)
					{
						if (ang < 45 && ang > -45)
						{
							directInput = DirectionInput.Left;
							activeInput = false;
						}
						else if (ang >= 45)
						{
							directInput = DirectionInput.Down;
							activeInput = false;
						}
						else if (ang <= -45)
						{
							directInput = DirectionInput.Up;
							activeInput = false;
						}
					}
					else if ((pointerPosition.y - currentPos.y) > 20)
					{
						if ((pointerPosition.x - currentPos.x) > 0)
						{
							if (ang > 45 && ang <= 90)
							{
								directInput = DirectionInput.Up;
								activeInput = false;
							}
							else if (ang <= 45 && ang >= -45)
							{
								directInput = DirectionInput.Right;
								activeInput = false;
							}
						}
						else if ((pointerPosition.x - currentPos.x) < 0)
						{
							if (ang < -45 && ang >= -89)
							{
								directInput = DirectionInput.Up;
								activeInput = false;
							}
							else if (ang >= -45)
							{
								directInput = DirectionInput.Left;
								activeInput = false;
							}
						}
					}
					else if ((pointerPosition.y - currentPos.y) < -20)
					{
						if ((pointerPosition.x - currentPos.x) > 0)
						{
							if (ang > -89 && ang < -45)
							{
								directInput = DirectionInput.Down;
								activeInput = false;
							}
							else if (ang >= -45)
							{
								directInput = DirectionInput.Right;
								activeInput = false;
							}
						}
						else if ((pointerPosition.x - currentPos.x) < 0)
						{
							if (ang > 45 && ang < 89)
							{
								directInput = DirectionInput.Down;
								activeInput = false;
							}
							else if (ang <= 45)
							{
								directInput = DirectionInput.Left;
								activeInput = false;
							}
						}

					}
				}
			}

			if (D3InputSystem.PointerReleasedThisFrame)
			{
				directInput = DirectionInput.Null;
				activeInput = false;
			}
		}

	}

	//Sprint Item
	public void Sprint(float speed, float time) {
		if (!isSprint && !IsPowerMounting && !IsSpecial)
		{
            if (D3EnemyController.instance)
            {

                D3EnemyController.instance.HideMesh();
                D3EnemyController.instance.statusPlay = false;

            }
            RememberRunningSpeed();
            D3GameAttribute.gameAttribute.speed = speed;
            timeSprint = time;
			D3GUIManager.instance.pauseInSpecial();
            rideTimer=StartCoroutine(CancelSprint());
        }
	}

	IEnumerator CancelSprint() {
		if (D3PatternSystem.instance)
		{
			EnableControl = false;
			Vector3 start = transform.position;
			Vector3 end = new Vector3(transform.position.x, D3PatternSystem.instance.PositionYItemRocket, transform.position.z);
			DisebleHoverboard(false);
			gravitysave = gravity;
			gravity = 0;
            moveDir.y=0;
			float t = 0;

			ForRocket = true;

			while (t < 1)
			{
				yield return null;
				if (PowerPresentationPaused) continue;
                t += Time.deltaTime / Mathf.Max(.01f,D3PatternSystem.instance.TimeForTheTransitionToRocket);
				transform.position = Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,Mathf.Clamp01(t)));
			}

			ForRocket = false;
			isSprint = true;
            animationManager.m_Animator.SetBool("ForRocket",false);
            animationManager.m_Animator.SetBool("isSprint",true);
            animationManager.m_Animator.CrossFadeInFixedTime("HoverLoop",.14f,0,0f);
			EnableControl = true;
            D3GUIManager.instance.resumeInSpecial();
            while (timeSprint > 0 || PowerPresentationPaused)
			{
				if (!PowerPresentationPaused) timeSprint = Mathf.Max(0,timeSprint - Time.deltaTime);
				yield return 0;
			}
            isSprint=false; AniHoverBike=false; timeSprint=0;
            animationManager.m_Animator.SetBool("isSprint",false);
            if(EffectHover) EffectHover.Play();
            if(HoverBike) HoverBike.SetActive(false);
            if(D3EnemyController.instance) D3EnemyController.instance.statusPlay=true;
            RestoreRunningSpeed();
			if (D3PatternSystem.instance.CleanwhenFinishingRocketItem)
			{
                D3PatternSystem.instance.HidenObjectInPatterSystem();
            }
			gravity = gravitysave;
			animationManager.RecoverFromEquipment();

        }
        rideTimer=null;
	}

	//Magnet Item
	public void Magnet(float time) {
		if (magnetTimer!=null) StopCoroutine(magnetTimer);
		animationManager.MagnetPose(true);
        magnetCollider.SetActive(true);
		if (magnetCollider.GetComponent<D3Magnet>() != null)
		{
			if (magnetCollider.GetComponent<D3Magnet>().ObjectMagnet != null)
			{
                magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.SetActive(true);
			}
		}
		timeMagnet = time;
		magnetTimer=StartCoroutine(CancleMagnet());
	}

	public void ActivateImmortality()
	{
		_ImmortalityTime = ImmortalityTimeWhenRevived;
		IsImmortality = true;
		if (!IsImmortalityAnimation)
		{
			IsImmortalityAnimation = true;
			if (ImmortalityEffect != null)
			{
				ImmortalityEffect.SetActive(true);
			}

		}
	}

	public void ItemImmortality(float time)
	{
		_ImmortalityTime = time;
		IsImmortality = true;
		if (!IsImmortalityAnimation)
		{
			IsImmortalityAnimation = true;
			if (ImmortalityEffect != null)
			{
				ImmortalityEffect.SetActive(true);
			}

		}
	}

	IEnumerator CancleMagnet() {
		while (timeMagnet > 0 || PowerPresentationPaused) {
			if (!PowerPresentationPaused) timeMagnet = Mathf.Max(0,timeMagnet - Time.deltaTime);
			yield return 0;
		}
		animationManager.MagnetPose(false);
        magnetTimer=null;
        magnetCollider.SetActive(false);
		if (magnetCollider.GetComponent<D3Magnet>() != null)
		{
			if (magnetCollider.GetComponent<D3Magnet>().ObjectMagnet != null)
			{
                magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.SetActive(false);
			}
		}

	}

	//Double jump Item
	public void JumpDouble(float time) {
		if (jumpTimer!=null) StopCoroutine(jumpTimer);
		isDoubleJump = true;
		timeJump = time;
		jumpTimer=StartCoroutine(CancleJumpDouble());
	}

	IEnumerator CancleJumpDouble() {
		while (timeJump > 0 || PowerPresentationPaused) {
			if (!PowerPresentationPaused) timeJump = Mathf.Max(0,timeJump - Time.deltaTime);
			yield return 0;
		}
		isDoubleJump = false;
        jumpTimer=null;
	}

	//Multiply Item
	public void Multiply(float time) {
		if (multiplyTimer!=null) StopCoroutine(multiplyTimer);
		isMultiply = true;
		timeMultiply = time;
		multiplyTimer=StartCoroutine(CancleMultiply());
	}

	IEnumerator CancleMultiply() {
		while (timeMultiply > 0 || PowerPresentationPaused) {
			if (!PowerPresentationPaused) timeMultiply = Mathf.Max(0,timeMultiply - Time.deltaTime);
			yield return 0;
		}
		isMultiply = false;
        multiplyTimer=null;
	}


    public void InitArrest()
    {
        StopCoroutine("Arrest");
        D3GUIManager.instance.pauseInSpecial();
        StartCoroutine(Arrest());
    }

    void RememberRunningSpeed()
    {
        runningSpeedBeforeRide=D3GameAttribute.gameAttribute.speed;
        speedStepsBeforeRide=D3GameController.instace.countAddSpeed;
    }

    void RestoreRunningSpeed()
    {
        var game=D3GameController.instace;
        int steps=Mathf.Max(0,game.countAddSpeed-speedStepsBeforeRide);
        D3GameAttribute.gameAttribute.speed=Mathf.Min(game.speedMax,runningSpeedBeforeRide+steps*game.speedAdd);
    }

    IEnumerator Arrest()
    {
        if (D3PatternSystem.instance)
        {
			IsArrest = true;
            EnableControl = false;
            DisebleHoverboard(false);
            animationManager.IsSArrest();
			if (D3EnemyController.instance)
			{
				D3EnemyController.instance.Arrest();
			}
            yield return new WaitForSeconds(0.5f);
        }

    }


    public void ItemSpecial(float speed, float time)
	{
		if (!IsSpecial && !IsPowerMounting && !isSprint)
		{
            if (D3EnemyController.instance)
            {

                D3EnemyController.instance.HideMesh();
                D3EnemyController.instance.statusPlay = false;

            }
            RememberRunningSpeed();
            D3GUIManager.instance.pauseInSpecial();
            D3GameAttribute.gameAttribute.speed = speed;
            if (SpecialItem != null)
            {
                SpecialItem.SetActive(true);
            }
            rideTimer=StartCoroutine(InitSpecial());
            timeSpecial = time;
        }
    }

    IEnumerator InitSpecial()
    {
        if (D3PatternSystem.instance)
        {
            EnableControl = false;
            DisebleHoverboard(false);
            gravitysave = gravity;
            gravity = 0;
            moveDir.y=0;
            ForSpecial = true;
            Vector3 start = transform.position;
            Vector3 end = new Vector3(transform.position.x, D3PatternSystem.instance.PositionAnimationYItemSpecial, transform.position.z);
            float t = 0;
            while (t < 1)
            {
                yield return null;
                if (PowerPresentationPaused) continue;
                t += Time.deltaTime / Mathf.Max(.01f,D3PatternSystem.instance.TimeForTheTransitionToSpecial);
                transform.position = Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,Mathf.Clamp01(t)));
                
            }
            ForSpecial = false;
            IsSpecial = true;
            animationManager.m_Animator.SetBool("GetItemSpecial",false);
            animationManager.m_Animator.SetBool("IsSpecial",true);
            animationManager.m_Animator.CrossFadeInFixedTime("IsSpecialRum",.14f,0,0f);
            EnableControl = true;
            gravity = gravitysave;
            D3GUIManager.instance.resumeInSpecial();

        }
        rideTimer=null;
    }


}

