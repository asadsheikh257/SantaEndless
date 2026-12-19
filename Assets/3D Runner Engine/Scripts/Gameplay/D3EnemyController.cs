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

    const float Escape = 6.5f;
    readonly Vector2[] path = new Vector2[192];
    readonly Collider[] hits = new Collider[32];
    D3Controller runner;
    D3GameAttribute game;
    D3CameraFollow view;
    Animator animator;
    Transform hips, spine;
    CapsuleCollider capsule;
    int head, count, hitPlayer, reason;
    float floor, normalCamera, presentationRemaining, distance, gap, clean, cooldown, recovery, action;
    bool armed, caught, suspended, paused;
    bool clearingFallView;
    float fallLaneX;
    public float Opening => Mathf.Clamp(DistanceEnemy, 2.35f, 3f);
    float First => Mathf.Clamp(FirsHitPlayerDistanceEnemy, 1.5f, Opening - .2f);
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
        gap = distance = start;
        transform.position = new Vector3(pos.x, floor, pos.z - start);
        hitPlayer = reason = 0;
        clean = cooldown = action = 0;
        armed = false;
    }

    // Store actual X/Z after the player's Move. Spacing keeps more than
    // nine metres even at very high refresh rates.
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
        for (int i = 0; i < transform.childCount; i++) transform.GetChild(i).gameObject.SetActive(show);
        if (show) isRum();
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
        suspended = true;
        Show(false);
    }

    bool Protected => runner.isSprint || runner.IsSpecial || runner.IsImmortality ||
                      runner.IsHoverboard || game.ageless || game.deleyDetect;

    // 1 blocked lane, 2 consumed board, 3 surviving damage. Repeated
    // callbacks for one impact cannot consume multiple pursuit stages.
    public void Mistake(int cause)
    {
        if (!runner || !statusPlay || suspended || caught || game.pause || game.life <= 0 ||
            !runner.ColActivate || cooldown > 0 || Protected) return;
        reason = cause;
        cooldown = .35f;
        clean = 0;
        Cue();
        if (hitPlayer == 0 || gap > First + .45f) hitPlayer = 1;
        else if (hitPlayer == 1 || gap > Second + .35f) hitPlayer = 2;
        else hitPlayer = 3;
        armed = hitPlayer == 3;
        distance = armed ? Mathf.Clamp(ThirdHitPlayerDistanceEnemy, .52f, .65f)
                         : hitPlayer == 2 ? Second : First;
    }

    void Update()
    {
        if (!runner || !game || caught) return;
        if (paused != game.pause)
        {
            paused = game.pause;
            animator.speed = paused ? 0 : 1;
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
            return;
        }
        if (game.life <= 0)
        {
            // The backward fall comes toward the officer and the camera.
            // Use the existing lane-step presentation after a fatal obstacle
            // hit, then stand aside while the run's failure UI arrives.
            if (mesh && !runner.IsArrest && !game.pause) ClearFallView();
            return;
        }
        if (!statusPlay || game.pause || !game.isPlaying ||
            runner.isSprint || runner.IsSpecial || Time.deltaTime <= 0) return;
        Vector3 pos = runner.transform.position;
        float expectedTravel = Mathf.Max(game.speed, runner.speedMove) * Time.deltaTime;
        if (suspended || pos.z - path[head].y > Mathf.Max(4f, expectedTravel * 2f + 1f) ||
            pos.z < path[head].y - .1f)
        {
            Seed(pos, suspended ? Escape : Opening);
            suspended = false;
        }
        float dt = Time.deltaTime;
        clean += dt;
        cooldown -= dt;
        action -= dt;
        if (clean >= 3.25f || (armed && Protected))
        {
            hitPlayer = reason = 0;
            armed = false;
            distance = Escape;
        }
        float previous = transform.position.z;
        float release = Mathf.Min(1.4f * dt, Mathf.Max(0, pos.z - previous - gap));
        gap = Mathf.MoveTowards(gap, distance, distance > gap ? release : 4.6f * dt);
        float z = pos.z - gap;
        transform.position = new Vector3(Lane(pos, z), floor, z);
        if (gap > 5.7f) Show(false);
        else if (gap < 5.1f) Show(true);
        if (!mesh) return;
        CentreRig();
        if (armed) TryCatch();
        // Boards and shields clear the obstacle on impact. Anticipating
        // that same item makes the officer flip through the arrest pose.
        else if (action <= 0 && !Protected) Avoid((z - previous) / dt);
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
            action = .65f;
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
        Cue();
        if (D3SoundManager.instance && ArrestPlayer) D3SoundManager.instance.PlayingAudioClip(ArrestPlayer);
        animator.SetBool("IsCatch", true);
        animator.PlayInFixedTime("IsCatch");
        game.life -= decreaseLife;
        game.ActiveShakeCamera();
    }

    public void isRum() => animator.PlayInFixedTime("Run");
}
