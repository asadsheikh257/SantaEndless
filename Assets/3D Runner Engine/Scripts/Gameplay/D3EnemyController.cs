using UnityEngine;

[RequireComponent(typeof(CapsuleCollider), typeof(Rigidbody), typeof(Animator))]
public class D3EnemyController : MonoBehaviour
{
    public static D3EnemyController instance;
    public int decreaseLife = 1;
    public float DistanceEnemy = 2.5f, FirsHitPlayerDistanceEnemy = 3.5f;
    public float SecondHitPlayerDistanceEnemy = 2.5f, ThirdHitPlayerDistanceEnemy;
    public float DistanceAnimationCamera = -6;
    public Vector3 PosEnemyWhenArrestPlayer = new Vector3(.1f, 0, 0);
    public AudioClip FarPolice, ArrestPlayer;
    public bool mesh = true, statusPlay = true;
    public float ResetTime = 10;

    [Header("Pursuit")]
    [Tooltip("Seconds to stay near the runner at the opening and after a successful approach.")]
    [Min(.5f)] public float NearSeconds = 2f;
    [Tooltip("Seconds to recover when out of camera view. Faster clean runs extend this respite.")]
    [Min(1f)] public float RegroupSeconds = 4f;
    [Tooltip("Relative speed in metres per second while falling behind at normal running speed.")]
    [Min(.2f)] public float RetreatRate = 1.6f;
    [Tooltip("Relative speed in metres per second while accelerating toward the runner.")]
    [Min(.5f)] public float SurgeRate = 3.2f;
    [SerializeField] SantaEndlessRunner.SharedRunningContact runContact;

    public enum PursuitPhase { Opening, FallingBack, Regrouping, Closing, Near, Pressure, Suspended, Caught }
    public PursuitPhase Phase { get; private set; }
    public float CurrentGap => gap;
    public float ForwardSpeed { get; private set; }

    const float Escape = 7f;
    const float HideAt = 5.7f;
    const float ShowAt = 5.1f;
    const float MistakeRecovery = 3.25f;
    static readonly int RunState = Animator.StringToHash("Run");
    static readonly int RunCadence = Animator.StringToHash("PursuitCadence");
    readonly Vector2[] path = new Vector2[192];
    readonly Collider[] hits = new Collider[32];
    D3Controller runner;
    D3GameAttribute game;
    D3CameraFollow view;
    Animator animator;
    Transform hips, spine, humanoidHips;
    CapsuleCollider capsule;
    Renderer[] visuals;
    int head, count, hitPlayer, reason;
    float floor, normalCamera, presentationRemaining, distance, gap, clean, cooldown, recovery, action;
    float phaseTime, gapVelocity, lastRunnerZ, cadence = 1f;
    float stationaryTime;
    int flank = -1;
    bool hasCadence, idleForStop;
    bool armed, caught, suspended, paused;
    bool clearingFallView;
    float fallLaneX;
    public float Opening => Mathf.Clamp(DistanceEnemy, 1.75f, 3f);
    float First => Mathf.Clamp(FirsHitPlayerDistanceEnemy, 1.35f, Opening - .2f);
    float Second => Mathf.Clamp(SecondHitPlayerDistanceEnemy, .95f, First - .2f);

    public void Initialize(D3GameController owner)
    {
        instance = this;
        runner = owner.Player.GetComponent<D3Controller>();
        game = D3GameAttribute.gameAttribute;
        view = owner.cameraFol;
        normalCamera = view.distance;
        floor = owner.posStart.y;
        animator = GetComponent<Animator>();
        capsule = GetComponent<CapsuleCollider>();
        visuals = GetComponentsInChildren<Renderer>(true);
        foreach (var parameter in animator.parameters)
            if (parameter.nameHash == RunCadence && parameter.type == AnimatorControllerParameterType.Float)
                hasCadence = true;
        if (runContact != null)
        {
            runContact.Bind(animator, transform);
            if (runContact.Valid) humanoidHips = animator.GetBoneTransform(HumanBodyBones.Hips);
        }
        hips = transform.Find("Bip001");
        foreach (var bone in GetComponentsInChildren<Transform>(true))
            if (bone.name == "Bip001 Spine") { spine = bone; break; }
        ReStart();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Seed(Vector3 pos, float start)
    {
        head = 1;
        count = 2;
        path[0] = new Vector2(pos.x, pos.z - Escape - 1);
        path[1] = new Vector2(pos.x, pos.z);
        gap = start;
        gapVelocity = 0;
        lastRunnerZ = pos.z;
        ForwardSpeed = 0;
        stationaryTime = 0;
        idleForStop = false;
        flank = pos.x < -.4f ? 1 : -1;
        hitPlayer = reason = 0;
        clean = cooldown = action = 0;
        armed = false;
        transform.position = new Vector3(FlankLane(pos.x), floor, pos.z - start);
        SetPhase(start >= Escape - .1f ? PursuitPhase.Regrouping : PursuitPhase.Opening, start);
    }

    // Store actual X/Z after the player's Move. This keeps more than nine
    // metres of history even at very high refresh rates.
    float Lane(Vector3 pos, float z)
    {
        if (pos.z - path[head].y >= .05f)
        {
            head = (head + 1) % path.Length;
            path[head] = new Vector2(pos.x, pos.z);
            count = Mathf.Min(count + 1, path.Length);
        }
        int index = head;
        Vector2 next = path[index];
        for (int i = 1; i < count; i++)
        {
            index = (index + path.Length - 1) % path.Length;
            var prev = path[index];
            if (prev.y <= z) return Mathf.Lerp(prev.x, next.x, Mathf.InverseLerp(prev.y, next.y, z));
            next = prev;
        }
        return next.x;
    }

    void Cue()
    {
        presentationRemaining = 2;
        view.distance = Mathf.Max(DistanceAnimationCamera, normalCamera - .6f);
    }

    void Show(bool show)
    {
        if (mesh == show) return;
        mesh = show;
        // Keep the humanoid hierarchy intact. Re-enable the evaluated pose
        // while the officer is still behind the camera, before he re-enters.
        foreach (var visual in visuals)
            if (visual) visual.enabled = show;
        animator.cullingMode = show ? AnimatorCullingMode.AlwaysAnimate : AnimatorCullingMode.CullCompletely;
        if (show)
        {
            isRum();
            animator.Update(0f);
            if (runContact != null && runContact.Valid)
                runContact.PrimeRun(animator.GetCurrentAnimatorStateInfo(0));
            CorrectActionFloor();
        }
    }

    public void ReStart()
    {
        if (!runner) return;
        statusPlay = true;
        caught = paused = suspended = false;
        clearingFallView = false;
        recovery = 0;
        Seed(runner.transform.position, Opening);
        Show(true);
        animator.speed = 1;
        animator.SetBool("IsCatch", false);
        cadence = 1f;
        if (hasCadence) animator.SetFloat(RunCadence, cadence);
        isRum();
        CentreRig();
        Cue();
        if (FarPolice && D3SoundManager.instance && !runner.isSprint && !runner.IsSpecial)
            D3SoundManager.instance.PlayingAudioClip(FarPolice);
    }

    public void UpdateResetTime() => recovery = Mathf.Max(.01f, ResetTime);

    public void HideMesh()
    {
        armed = false;
        hitPlayer = reason = 0;
        suspended = true;
        ForwardSpeed = 0;
        SetPhase(PursuitPhase.Suspended, Escape);
        presentationRemaining = 0;
        if (view) view.distance = normalCamera;
        Show(false);
    }

    bool Protected => runner.isSprint || runner.IsSpecial || runner.IsImmortality ||
                      runner.IsHoverboard || game.ageless || game.deleyDetect;

    // 1 blocked lane, 2 consumed board, 3 surviving damage. Repeated
    // callbacks for one impact cannot consume multiple pursuit stages.
    public void Mistake(int cause)
    {
        if (!runner || !statusPlay || suspended || caught || game.pause || !game.isPlaying || game.life <= 0 ||
            !runner.ColActivate || cooldown > 0 || Protected) return;
        reason = cause;
        cooldown = .35f;
        clean = 0;
        Cue();
        if (hitPlayer == 0 || gap > First + .45f) hitPlayer = 1;
        else if (hitPlayer == 1 || gap > Second + .35f) hitPlayer = 2;
        else hitPlayer = 3;
        armed = hitPlayer == 3;
        SetPhase(PursuitPhase.Pressure, armed ? Mathf.Clamp(ThirdHitPlayerDistanceEnemy, .52f, .65f)
                            : hitPlayer == 2 ? Second : First);
    }

    void SetPhase(PursuitPhase phase, float target)
    {
        Phase = phase;
        phaseTime = 0f;
        distance = target;
    }

    // Clean runners earn time out of sight. The officer then makes another
    // bounded approach. Only the existing mistake stages can arm a catch.
    void UpdatePursuit(float dt, float pace)
    {
        phaseTime += dt;
        if (hitPlayer > 0)
        {
            if (clean < MistakeRecovery && !(armed && Protected)) return;
            hitPlayer = reason = 0;
            armed = false;
            SetPhase(PursuitPhase.FallingBack, Escape);
            return;
        }
        switch (Phase)
        {
            case PursuitPhase.Opening:
            case PursuitPhase.Near:
                if (phaseTime >= Mathf.Max(.5f, NearSeconds))
                    SetPhase(PursuitPhase.FallingBack, Escape);
                break;
            case PursuitPhase.FallingBack:
                if (gap >= Escape - .12f) SetPhase(PursuitPhase.Regrouping, Escape);
                break;
            case PursuitPhase.Regrouping:
                float respite = Mathf.Max(1f, RegroupSeconds) + 2f * Mathf.InverseLerp(7f, 18f, pace);
                if (phaseTime >= respite) SetPhase(PursuitPhase.Closing, Mathf.Max(1.6f, Opening - .15f));
                break;
            case PursuitPhase.Closing:
                if (gap <= distance + .1f) SetPhase(PursuitPhase.Near, distance);
                break;
        }
    }

    float FlankLane(float lane)
    {
        // A modest offset keeps the large officer out of Santa's silhouette.
        // Fade it away for actual arrest contact. The route's three lanes
        // remain authoritative and the physical trigger follows this root.
        if (lane > .45f) flank = -1;
        else if (lane < -.45f) flank = 1;
        float offset = Mathf.Lerp(.38f, 1.15f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Opening, Opening + 1.3f, gap)));
        if (hitPlayer > 0) offset *= armed ? 0f : hitPlayer == 2 ? .5f : .8f;
        return Mathf.Clamp(lane + flank * offset, -1.8f, 1.8f);
    }

    void Update()
    {
        if (!runner || !game || caught) return;
        if (paused != game.pause)
        {
            paused = game.pause;
            animator.speed = paused ? 0 : 1;
            if (paused) ForwardSpeed = 0;
        }
        if (paused) return;
        if (presentationRemaining > 0 && statusPlay)
        {
            presentationRemaining = runner.isSprint || runner.IsSpecial ? 0 : Mathf.Max(0, presentationRemaining - Time.deltaTime);
            if (presentationRemaining <= 0) view.distance = normalCamera;
        }
        if (recovery > 0)
        {
            recovery -= Time.deltaTime;
            if (recovery <= 0) statusPlay = true;
        }
    }

    void LateUpdate()
    {
        if (!runner || !game) return;
        // Animation may evaluate on the first frame before the runner opens
        // its gameplay gate. Keep that pose aligned with the initialized root.
        CentreRig();
        if (caught)
        {
            // The existing fail motion pulls Santa back by about half a
            // metre. Step toward his inside shoulder as he recoils.
            Vector3 contact = runner.transform.position;
            float side = contact.x < 0 ? 1 : -1;
            contact.x += side * .53f;
            contact.y = floor;
            contact.z -= .35f;
            transform.position = Vector3.MoveTowards(transform.position, contact, 2.4f * Time.deltaTime);
            CentreRig();
            CorrectActionFloor();
            return;
        }
        if (game.life <= 0)
        {
            ForwardSpeed = 0;
            // The backward fall comes toward the officer and the camera.
            // Use the existing lane-step presentation after a fatal obstacle
            // hit, then stand aside while the run's failure UI arrives.
            if (mesh && !runner.IsArrest && !game.pause) ClearFallView();
            if (mesh) CorrectActionFloor();
            return;
        }
        if (!statusPlay || game.pause || !game.isPlaying ||
            runner.isSprint || runner.IsSpecial || Time.deltaTime <= 0)
        {
            if (statusPlay && !game.pause && !game.isPlaying && !suspended) SettleAtRest();
            return;
        }
        Vector3 pos = runner.transform.position;
        float expectedTravel = Mathf.Max(game.speed, runner.speedMove) * Time.deltaTime;
        if (suspended || pos.z - path[head].y > Mathf.Max(4f, expectedTravel * 2f + 1f) ||
            pos.z < path[head].y - .1f)
        {
            Seed(pos, suspended ? Escape : Opening);
            suspended = false;
        }
        float dt = Time.deltaTime;
        float playerTravel = Mathf.Max(0, pos.z - lastRunnerZ);
        lastRunnerZ = pos.z;
        if (playerTravel <= .0001f && hitPlayer == 0)
        {
            SettleAtRest();
            return;
        }
        float pace = playerTravel / dt;
        clean += dt;
        cooldown = Mathf.Max(0, cooldown - dt);
        action -= dt;
        UpdatePursuit(dt, pace);
        float previous = transform.position.z;
        float speedBand = Mathf.InverseLerp(7f, 18f, pace);
        float rate = distance > gap ? Mathf.Max(.2f, RetreatRate) + .65f * speedBand
            : hitPlayer > 0 ? 4.6f : Mathf.Max(.5f, SurgeRate) + .65f * speedBand;
        float nextGap = Mathf.SmoothDamp(gap, distance, ref gapVelocity, .26f, rate, dt);
        // A runner who stops can be approached, but the officer must never
        // run backwards merely to increase the separation.
        gap = Mathf.Clamp(Mathf.Min(nextGap, gap + playerTravel), .52f, Escape);
        float z = pos.z - gap;
        float lane = FlankLane(Lane(pos, z));
        float x = Mathf.MoveTowards(transform.position.x, lane, 7f * dt);
        transform.position = new Vector3(x, floor, z);
        ForwardSpeed = Mathf.Max(0, (z - previous) / dt);
        if (gap > HideAt) Show(false);
        else if (gap < ShowAt) Show(true);
        if (!mesh) return;
        CentreRig();
        if (ForwardSpeed <= .05f)
        {
            SettleAtRest();
            if (armed) TryCatch();
            return;
        }
        stationaryTime = 0;
        if (idleForStop)
        {
            idleForStop = false;
            animator.CrossFadeInFixedTime("Run", .08f);
        }
        UpdateRunMotion();
        if (armed) TryCatch();
        // Boards and shields clear the obstacle on impact. Anticipating
        // that same item makes the officer flip through the arrest pose.
        else if (action <= 0 && !Protected) Avoid(ForwardSpeed);
    }

    void UpdateRunMotion()
    {
        if (!hasCadence) return;
        // Only the Run state consumes this parameter. Jump, slide, idle,
        // arrest and lane actions retain their own authored timing.
        float target = Mathf.Lerp(.85f, 2.1f, Mathf.InverseLerp(5.5f, 22.6f, ForwardSpeed));
        cadence = Mathf.MoveTowards(cadence, target, 5f * Time.deltaTime);
        animator.SetFloat(RunCadence, cadence);
        if (runContact == null || !runContact.Valid) return;
        var current = animator.GetCurrentAnimatorStateInfo(0);
        bool transitioning = animator.IsInTransition(0);
        var next = transitioning ? animator.GetNextAnimatorStateInfo(0) : default;
        if (current.shortNameHash != RunState && next.shortNameHash != RunState)
        {
            CorrectActionFloor();
            return;
        }
        float progress = transitioning ? Mathf.Clamp01(animator.GetAnimatorTransitionInfo(0).normalizedTime) : 1;
        float weight = transitioning ? (next.shortNameHash == RunState ? progress : 1f - progress) : 1f;
        var run = next.shortNameHash == RunState ? next : current;
        runContact.Run(run, ForwardSpeed, cadence, floor, weight);
        CorrectActionFloor();
    }

    void SettleAtRest()
    {
        ForwardSpeed = 0;
        if (!mesh || caught) return;
        stationaryTime += Time.deltaTime;
        if (stationaryTime >= .10f && !idleForStop)
        {
            idleForStop = true;
            animator.CrossFadeInFixedTime("Idle", .10f);
        }
        CorrectActionFloor();
    }

    void CorrectActionFloor()
    {
        if (!humanoidHips || runContact == null || !runContact.Valid) return;
        float sole = Mathf.Min(runContact.left.RawSole(), runContact.right.RawSole());
        float correction = Mathf.Clamp(floor + .005f - sole, 0f, .16f);
        if (correction > 0) humanoidHips.position += Vector3.up * correction;
    }

    void ClearFallView()
    {
        Vector3 position = transform.position;
        if (!clearingFallView)
        {
            clearingFallView = true;
            float runnerX = runner.transform.position.x;
            // If the last lane change already cleared the sightline, stop
            // there. Otherwise use the adjacent lane toward the street centre.
            float side = runnerX < 0f ? 1f : -1f;
            fallLaneX = Mathf.Abs(position.x - runnerX) >= 1.4f ? position.x : runnerX + side * 1.6f;
            string step = fallLaneX > position.x ? "Right" : "Left";
            animator.CrossFadeInFixedTime(Mathf.Approximately(fallLaneX, position.x) ? "Idle" : step, .055f);
        }
        if (Mathf.Approximately(position.x, fallLaneX)) return;
        position.x = Mathf.MoveTowards(position.x, fallLaneX, 7f * Time.deltaTime);
        transform.position = position;
        CentreRig();
        if (Mathf.Approximately(position.x, fallLaneX))
            animator.CrossFadeInFixedTime("Idle", .08f);
    }

    void CentreRig()
    {
        if (!hips || !spine) return;
        // Bip001 is an offset helper. Bound the actual torso over the
        // trigger, keeping the clip's vertical motion and natural sway.
        var delta = spine.position - transform.position;
        hips.position += new Vector3(Mathf.Clamp(delta.x, -.1f, .1f) - delta.x,
            0, Mathf.Clamp(delta.z, -.08f, .08f) - delta.z);
    }

    void Avoid(float speed)
    {
        float depth = Mathf.Clamp(speed * .26f, .6f, 5f);
        var pos = transform.position;
        int n = Physics.OverlapBoxNonAlloc(pos + new Vector3(0, .85f, depth / 2),
            new Vector3(.23f, .83f, depth / 2), hits, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < n; i++)
        {
            var hit = hits[i];
            if (!hit || !hit.TryGetComponent<D3Item>(out var item) || !item.itemActive || hit.bounds.center.z < pos.z) continue;
            bool roll = item.typeItem == D3Item.TypeItem.Obstacle_Roll;
            if (!roll && item.typeItem != D3Item.TypeItem.Obstacle && item.typeItem != D3Item.TypeItem.Moving_Obstacle) continue;
            animator.CrossFadeInFixedTime(roll ? "Sliding" : "Jump", .045f);
            action = .72f;
            break;
        }
        System.Array.Clear(hits, 0, n);
    }

    public void TryCatch()
    {
        if (!armed || !mesh || caught || !runner || !statusPlay || game.pause ||
            game.life <= 0 || Protected || !runner.ColActivate || !runner.characterController.isGrounded ||
            cooldown > 0 || gap > .7f) return;
        var delta = runner.transform.position - transform.position;
        float radius = capsule.radius + runner.characterController.radius;
        if (delta.z < 0 || delta.x * delta.x + delta.z * delta.z > radius * radius || Mathf.Abs(delta.y) > .4f) return;
        armed = false;
        runner.ColActivate = false;
        runner.InitArrest();
    }

    public void Arrest()
    {
        if (caught || game.life <= 0) return;
        caught = true;
        statusPlay = false;
        ForwardSpeed = 0;
        SetPhase(PursuitPhase.Caught, gap);
        Cue();
        if (D3SoundManager.instance && ArrestPlayer) D3SoundManager.instance.PlayingAudioClip(ArrestPlayer);
        animator.speed = 1f;
        animator.SetBool("IsCatch", true);
        animator.PlayInFixedTime("IsCatch");
        game.life -= decreaseLife;
        game.ActiveShakeCamera();
    }

    public void isRum() => animator.PlayInFixedTime("Run");
}
