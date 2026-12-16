using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class D3EnemyController : MonoBehaviour
{
    public static D3EnemyController instance;



    public int decreaseLife = 1; //decrease life if item = obstacle 
    public float DistanceEnemy = 2.5f;
    public float FirsHitPlayerDistanceEnemy = 3.5f;
    public float SecondHitPlayerDistanceEnemy = 2.5f;
    public float ThirdHitPlayerDistanceEnemy = 0f;
    public float DistanceAnimationCamera = -6;
    public Vector3 PosEnemyWhenArrestPlayer = new Vector3(0.1f,0f,0f);
    public AudioClip FarPolice, ArrestPlayer;




    private float SpeedEnemy;
    public bool mesh = true;
    private Vector3 posEnemy;
    private float DurationEnemy = 20;
    private float Count;
    private float distance;
    private float hideMesh = 5;
    private int hitPlayer ;
    public bool statusPlay = true;
    private float PlayerDist;
    private float DefaultDistanceCamera;
    public float ResetTime = 10;
    private float countReset = 0;
    private bool EnabledResetTime = false;
    private const float ChasePresentationSeconds = 2f;
    private float presentationRemaining;
    private bool presentationVisible = true;

    // Offset only the rendered rig after animation. Never move the pursuit collider.
    private Transform visualRig;
    private Vector3 unshiftedRigPosition;
    private bool shifted;
    private Animator animator;
    [Tooltip("Lateral separation in metres during an active chase.")]
    [Range(.4f, 1.2f)] public float chaseSeparation = .88f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        visualRig = transform.Find("Bip001");
        if (visualRig && visualRig.GetComponentInChildren<Collider>(true)) visualRig = null;
    }

    void RestorePose()
    {
        if (shifted && visualRig) visualRig.localPosition = unshiftedRigPosition;
        shifted = false;
    }

    void OnDisable() => RestorePose();

    void LateUpdate()
    {
        if (!presentationVisible || !visualRig || !visualRig.gameObject.activeInHierarchy) return;
        var camera = D3CameraFollow.Instance;
        if (!camera || !camera.target) return;
        Vector3 player = camera.target.position;
        unshiftedRigPosition = visualRig.localPosition;
        var pose = visualRig.position;
        // The authored police rig already has a backward hip offset. Keep it
        // away from the lens even when the physical pursuit root trails by metres.
        pose.z = Mathf.Clamp(pose.z, player.z - (statusPlay ? 1.35f : .65f), player.z);
        // Pursuit copies runner Y for collision. Its own jump clip already
        // supplies the police pose, so do not lift it a second time into the lens.
        if (statusPlay && D3GameController.instace)
            pose.y -= Mathf.Max(0f, transform.position.y - D3GameController.instace.posStart.y);
        pose.x = player.x - (statusPlay ? chaseSeparation : .55f);
        visualRig.position = pose;
        shifted = true;
    }

    private void BeginChasePresentation(bool catchEvent = false)
    {
        presentationRemaining = ChasePresentationSeconds;
        if (D3CameraFollow.instace)
            D3CameraFollow.instace.distance = Mathf.Max(DistanceAnimationCamera, DefaultDistanceCamera - 0.6f);

        if (catchEvent)
            SetPresentationVisible(true);
        else if (D3Controller.instace)
            ShowMesh();
    }

    private void RestoreRunningCamera()
    {
        if (D3CameraFollow.instace)
            D3CameraFollow.instace.distance = DefaultDistanceCamera;
    }

    private void SetPresentationVisible(bool visible)
    {
        if (presentationVisible == visible)
            return;

        foreach (Transform child in transform)
            child.gameObject.SetActive(visible);
        presentationVisible = visible;
    }

    void Start()
    {
        instance = this;
        SpeedEnemy = D3GameAttribute.gameAttribute.speed;
        Count = DurationEnemy;
        distance = DistanceEnemy;
        if (D3CameraFollow.instace)
        {
           DefaultDistanceCamera = D3CameraFollow.instace.distance;
        }
        // On auto-start routes the enemy can start before D3Controller.Start
        // publishes its singleton. The route already owns the spawned player.
        var owner = D3GameController.instace;
        var runner = owner && owner.Player ? owner.Player.GetComponent<D3Controller>() : D3Controller.instace;
        BeginChasePresentation();
        if (runner && D3SoundManager.instance && !runner.isSprint && !runner.IsSpecial && statusPlay && FarPolice)
            D3SoundManager.instance.PlayingAudioClip(FarPolice);
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Item" && statusPlay)
        {
            if (col.GetComponent<D3Item>().typeItem == D3Item.TypeItem.Obstacle || col.GetComponent<D3Item>().typeItem == D3Item.TypeItem.Moving_Obstacle)
            {
                Jump();
            }
            if (col.GetComponent<D3Item>().typeItem == D3Item.TypeItem.Obstacle_Roll)
            {
                Roll();
            }
        }
    }

    public void UpdateResetTime()
    {
        countReset = ResetTime;
        EnabledResetTime = true;
    }

    public void ReStart()
    {
        transform.position = new Vector3(D3GameController.instace.posStart.x +1.8f, D3GameController.instace.posStart.y + 2, D3GameController.instace.posStart.z + 505);

        if (D3SoundManager.instance && !D3Controller.instace.isSprint && !D3Controller.instace.IsSpecial && statusPlay)
        {
            if (FarPolice != null)
            {
                D3SoundManager.instance.PlayingAudioClip(FarPolice);
            }
        }
        statusPlay = true;
        SpeedEnemy = D3GameAttribute.gameAttribute.speed;
        Count = DurationEnemy;
        distance = DistanceEnemy;
        BeginChasePresentation();
        animator.SetBool("IsCatch", false);
        isRum();

    }
    public void Jump()
    {
        animator.PlayInFixedTime("Jump");
    }

    public void Idle()
    {
        animator.PlayInFixedTime("Idle");
    }

    public void TurnLeft()
    {
        animator.PlayInFixedTime("Left");
    }

    //Turn Right State
    public void TurnRight()
    {
        animator.PlayInFixedTime("Right");
    }

    public void Roll()
    {
        animator.PlayInFixedTime("Sliding");
    }

    public void isRum()
    {
        animator.PlayInFixedTime("Run");
    }

    public void ResetHit()
    {
        hitPlayer = 0;
    }

    public void IsSArrest()
    {
        animator.SetBool("IsCatch", true);
        animator.PlayInFixedTime("IsCatch");
    }
    public void Arrest()
    {
        statusPlay = false;
        // Catch starts after the player is paused; reveal the visual immediately.
        BeginChasePresentation(true);
        if (D3SoundManager.instance && !D3Controller.instace.isSprint && !D3Controller.instace.IsSpecial && statusPlay)
        {
            if (ArrestPlayer != null)
            {
                D3SoundManager.instance.PlayingAudioClip(ArrestPlayer);
            }
        }
        IsSArrest();
        transform.position = Vector3.MoveTowards(transform.position, D3GameController.instace.Player.transform.position + PosEnemyWhenArrestPlayer, SpeedEnemy);
        D3GameAttribute.gameAttribute.life -= decreaseLife;
        D3GameAttribute.gameAttribute.ActiveShakeCamera();
    }
    public void ResetCount() {
        if (statusPlay)
        {
            BeginChasePresentation();
            SpeedEnemy = D3GameAttribute.gameAttribute.speed;

            if (Count >= 6 && Count <= 20)
            {
                if (hitPlayer == 2)
                {
                    if (distance > 1.2)
                    {
                        distance = ThirdHitPlayerDistanceEnemy;
                    }
                    hitPlayer = 0;
                }
                if (hitPlayer == 1)
                {
                    if (distance > 2.2)
                    {
                        distance = SecondHitPlayerDistanceEnemy;
                    }
                    hitPlayer = 2;
                }
                if (hitPlayer == 0)
                {
                    if (distance > 3.2)
                    {

                        if (D3SoundManager.instance && !D3Controller.instace.isSprint && !D3Controller.instace.IsSpecial && statusPlay)
                        {
                            if (FarPolice != null)
                            {
                                D3SoundManager.instance.PlayingAudioClip(FarPolice);
                            }
                        }
                        distance = FirsHitPlayerDistanceEnemy;
                    }
                    hitPlayer = 1;
                }
            }
            if (Count <= 2 )
            {
                Count = DurationEnemy;

            }
        }
    }

    void Update()
    {
        RestorePose();
        if (!D3GameAttribute.gameAttribute.pause && statusPlay && presentationRemaining > 0)
        {
            presentationRemaining = D3Controller.instace.isSprint || D3Controller.instace.IsSpecial
                ? 0f : Mathf.Max(0f, presentationRemaining - Time.deltaTime);
            if (presentationRemaining <= 0)
            {
                RestoreRunningCamera();
                SetPresentationVisible(false);
            }
        }

        if (EnabledResetTime)
        {
            if (countReset > 1)
            {
                countReset -= Time.deltaTime;
            }
            if (countReset <= 0)
            { 
                EnabledResetTime = false;
                statusPlay = true;

            }
        }

        if (!D3GameAttribute.gameAttribute.pause && !D3Controller.instace.isSprint && !D3Controller.instace.IsSpecial && statusPlay)
        {
            PlayerDist = Vector3.Distance(D3GameController.instace.Player.transform.position, transform.position);

            posEnemy.x = Mathf.Lerp(posEnemy.x, D3GameController.instace.Player.transform.position.x, 15 * Time.deltaTime);
            posEnemy.y = Mathf.Lerp(posEnemy.y, D3GameController.instace.Player.transform.position.y, 10 * Time.deltaTime);
            posEnemy.z = Mathf.Lerp(posEnemy.z, D3GameController.instace.Player.transform.position.z - distance, 5 * Time.deltaTime); //* Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, posEnemy, SpeedEnemy);

            if (Count > 1)
            {
                Count -= Time.deltaTime;
                if (Count < 5)
                {
                    if (SpeedEnemy > 1)
                    {
                        SpeedEnemy -= Time.deltaTime;
                    }
                    distance += Time.deltaTime;
                }
            }
            if (PlayerDist > hideMesh)
            {
                HideMesh();
            }
            else {
                ShowMesh();

            }
        }
    }

    public void ShowMesh()
    {
        if (!D3GameAttribute.gameAttribute.pause && !D3Controller.instace.isSprint && !D3Controller.instace.IsSpecial)
        {
            // The legacy mesh flag also gates catch collisions. Presentation must
            // not disable pursuit/catch eligibility when only the body is hidden.
            mesh = true;
            SetPresentationVisible(presentationRemaining > 0 || !statusPlay);
        }
    }

    public void HideMesh()
    {
        mesh = false;
        SetPresentationVisible(false);
    }
}
