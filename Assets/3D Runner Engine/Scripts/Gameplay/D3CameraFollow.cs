using UnityEngine;

[System.Serializable]
public class D3CameraFollow : MonoBehaviour
{
    [HideInInspector] public Transform target;
    [HideInInspector] public float angle = 15f;
    [HideInInspector] public float distance = -4f;
    [HideInInspector] public float height = 2.5f;

    [Tooltip("Vertical follow time constant in seconds. Shorter tracks a jump more closely.")]
    [Range(.03f, .25f)] public float verticalResponse = .095f;
    [Tooltip("Maximum lag above landing height in metres, to protect the feet on fast descents.")]
    [Range(.1f, .65f)] public float landingMargin = .32f;
    [Tooltip("Horizontal follow time constant in seconds during lane changes.")]
    [Range(.04f, .25f)] public float laneResponse = .105f;
    [Tooltip("Seconds to ease changes in pursuit camera distance.")]
    [Range(.05f, .5f)] public float pursuitResponse = .17f;

    public static D3CameraFollow instace;
    public static D3CameraFollow Instance => instace;

    Transform cameraTransform;
    Vector3 follow;
    float offset, impactRemaining;
    bool initialized;

    void Awake() => cameraTransform = transform;
    void Start() => instace = this;

    static float Ease(float seconds) => 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(.001f, seconds));

    void LateUpdate()
    {
        if (!target) return;
        Vector3 runner = target.position;
        if (runner.z < 0)
        {
            if (!D3PatternSystem.instance || !D3PatternSystem.instance.loadingComplete) return;
            runner = Vector3.zero;
        }

        float desiredY = height + Mathf.Max(0f, runner.y);
        if (!initialized)
        {
            follow = new Vector3(runner.x, desiredY, runner.z);
            offset = distance;
            initialized = true;
        }

        // Track forward travel exactly. Only the chase offset should ease with time.
        offset = Mathf.Lerp(offset, distance, Ease(pursuitResponse));
        follow.z = runner.z + offset;
        follow.x = Mathf.Lerp(follow.x, runner.x, Ease(laneResponse));
        // Bound the tracking error independently of frame rate and jump impulse.
        float y = Mathf.Lerp(follow.y, desiredY, Ease(verticalResponse));
        follow.y = Mathf.Clamp(y, desiredY - .45f, desiredY + landingMargin);
        Vector3 position = follow;
        if (impactRemaining > 0f)
        {
            position.x += .014f * Mathf.Sin(impactRemaining * 80f) * (impactRemaining / .2f);
            impactRemaining = Mathf.Max(0f, impactRemaining - Time.deltaTime);
        }
        cameraTransform.SetPositionAndRotation(position, Quaternion.Euler(angle, 0f, 0f));
    }

    public void Reset()
    {
        initialized = false;
        impactRemaining = 0f;
        if (cameraTransform)
            cameraTransform.SetPositionAndRotation(new Vector3(0f, height, distance), Quaternion.Euler(angle, 0f, 0f));
    }

    public void ActiveShake()
    {
        if (isActiveAndEnabled && target) impactRemaining = .2f;
    }

    // Suppress only passed barriers that cross the view corridor. Their trigger
    // state and pooled GameObjects remain active. Restore even on a camera cut.
    readonly Collider[] corridor = new Collider[32];
    readonly System.Collections.Generic.List<Renderer> parts = new System.Collections.Generic.List<Renderer>(16);
    readonly System.Collections.Generic.List<Renderer> obscuring = new System.Collections.Generic.List<Renderer>(16);

    void OnPreCull()
    {
        RestoreView();
        if (!target || !initialized) return;
        Vector3 player = target.position;
        Vector3 eye = cameraTransform.position;
        if (eye.z >= player.z || player.y > 2.5f) return;
        float halfDepth = (player.z - eye.z) * .5f;
        Vector3 center = new Vector3((eye.x + player.x) * .5f, 1f, player.z - halfDepth);
        Vector3 half = new Vector3(.32f + Mathf.Abs(player.x - eye.x) * .5f, 1f, halfDepth + .4f);
        int count = Physics.OverlapBoxNonAlloc(center, half, corridor, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            var hit = corridor[i];
            corridor[i] = null;
            if (!hit.TryGetComponent<D3Item>(out var item)) continue;
            if (item.typeItem != D3Item.TypeItem.Obstacle_Roll && item.typeItem != D3Item.TypeItem.Obstacle &&
                item.typeItem != D3Item.TypeItem.Moving_Obstacle) continue;
            if (hit.bounds.center.z > player.z) continue;
            item.GetComponentsInChildren(false, parts);
            foreach (var part in parts)
            {
                if (!part.enabled || part.forceRenderingOff || !(part is MeshRenderer)) continue;
                var bounds = part.bounds;
                if (bounds.min.z > player.z || bounds.max.z < eye.z) continue;
                part.forceRenderingOff = true;
                obscuring.Add(part);
            }
            parts.Clear();
        }
    }

    void OnPostRender() => RestoreView();
    void OnDisable() => RestoreView();

    void RestoreView()
    {
        foreach (var part in obscuring)
            if (part) part.forceRenderingOff = false;
        obscuring.Clear();
    }
}
