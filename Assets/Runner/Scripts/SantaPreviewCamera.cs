using UnityEngine;
using UnityEngine.UI;

namespace SantaEndlessRunner
{
    // Dedicated render-texture camera only. Envelopes are measured from complete UI
    // motions on Santa's unchanged Avatar; gameplay cameras and actor scale are untouched.
    [RequireComponent(typeof(Camera))]
    public sealed class SantaPreviewCamera : MonoBehaviour
    {
        public D3ShopCharacter shop;
        public D3GameController game;
        public Avatar santaAvatar;
        public Bounds idleEnvelope;
        public Bounds runEnvelope;
        public Bounds lossEnvelope;
        public Bounds winEnvelope;
        [Tooltip("Only the new Main scene uses the verified existing idle pose and a preview-only layer.")]
        public bool santaMenuPreview;
        public string menuPoseState = "PauseUI";
        [Range(0, 1)] public float menuPoseTime = .18f;
        [Range(0, 31)] public int menuLayer = 31;
        [System.Serializable] public struct MenuEnvelope { public Avatar avatar; public Bounds bounds; }
        public MenuEnvelope[] menuEnvelopes;

        static readonly int BestScore = Animator.StringToHash("BestScoreUI");
        static readonly int Loss = Animator.StringToHash("GameOverUI");
        static readonly int Win = Animator.StringToHash("WinGameUI");
        Camera previewCamera;
        GameObject actor;
        Animator actorAnimator;
        Vector3 originalPosition;
        Quaternion originalRotation;
        int fittedState = int.MinValue;
        bool actorReady;
        RawImage[] previewImages;
        bool originalEnabled;
        bool menuPoseHeld;

        public void RefreshMenuIdle() { if (santaMenuPreview) menuPoseHeld = false; }
        void OnEnable() { menuPoseHeld = false; }

        void Awake()
        {
            previewCamera = GetComponent<Camera>();
            originalPosition = transform.localPosition;
            originalRotation = transform.localRotation;
            originalEnabled = previewCamera.enabled;
            // The dedicated cameras and their scene UI exist before Awake/Start.
            // Cache inactive panels too; never search the scene during ordinary play.
            var images = FindObjectsByType<RawImage>(FindObjectsInactive.Include);
            var consumers = new System.Collections.Generic.List<RawImage>();
            foreach (var image in images)
                if (image.texture == previewCamera.targetTexture)
                    consumers.Add(image);
            previewImages = consumers.ToArray();
        }

        void LateUpdate()
        {
            bool visible = previewImages.Length == 0; // Unknown consumers: keep original rendering.
            foreach (var image in previewImages)
                if (image && image.isActiveAndEnabled && (!image.canvas || image.canvas.isActiveAndEnabled))
                {
                    visible = true;
                    break;
                }
            previewCamera.enabled = originalEnabled && visible;
            if (!previewCamera.enabled) return;

            GameObject current = shop ? shop.PlayerCam : game ? game.PlayerCam : null;
            if (current != actor)
            {
                actor = current;
                actorAnimator = actor ? actor.GetComponent<Animator>() : null;
                fittedState = int.MinValue;
                actorReady = false;
                menuPoseHeld = false;
            }
            if (!actor || !actorAnimator) return;
            if (!actorReady)
            {
                // Preview owners remove the gameplay controller after instantiation.
                if (actor.GetComponent<D3Controller>()) return;
                actorReady = true;
            }
            if (santaMenuPreview)
            {
                if (!menuPoseHeld) HoldMenuPose();
                return;
            }
            if (actorAnimator.avatar != santaAvatar)
            {
                transform.SetLocalPositionAndRotation(originalPosition, originalRotation);
                fittedState = int.MinValue;
                return;
            }

            int state = actorAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash;
            if (state == fittedState) return;
            Bounds envelope = state == BestScore ? runEnvelope : state == Loss ? lossEnvelope : state == Win ? winEnvelope : idleEnvelope;
            Quaternion inverse = Quaternion.Inverse(originalRotation);
            Vector3 center = transform.parent.InverseTransformPoint(actor.transform.TransformPoint(envelope.center));
            Vector3 extents = Vector3.zero;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = envelope.center + Vector3.Scale(envelope.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 point = transform.parent.InverseTransformPoint(actor.transform.TransformPoint(corner));
                point = inverse * (point - center);
                extents = Vector3.Max(extents, new Vector3(Mathf.Abs(point.x), Mathf.Abs(point.y), Mathf.Abs(point.z)));
            }
            float tangent = Mathf.Tan(previewCamera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float distance = Mathf.Max(extents.y / tangent, extents.x / (tangent * previewCamera.aspect)) * 1.08f + extents.z;
            distance = Mathf.Max(distance, previewCamera.nearClipPlane + extents.z + 0.05f);
            transform.localPosition = center - (originalRotation * Vector3.forward) * distance;
            fittedState = state;
        }

        void HoldMenuPose()
        {
            int pose = Animator.StringToHash(menuPoseState);
            if (!actorAnimator.HasState(0, pose)) return;
            // The removed gameplay animation manager may have reset this parameter
            // during Start. Without the UI protocol AnyState immediately returns to Rum.
            actorAnimator.SetBool("IsUIManger", true);
            actorAnimator.enabled = true;
            actorAnimator.Play(pose, 0, menuPoseTime);
            actorAnimator.Update(.001f);
            actorAnimator.speed = 1;
            foreach (var child in actor.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = menuLayer;
            // Full-cycle bounds are authored in the Editor; no runtime mesh baking.
            Bounds envelope = idleEnvelope;
            if (menuEnvelopes != null)
                foreach (var entry in menuEnvelopes)
                    if (entry.avatar == actorAnimator.avatar) { envelope = entry.bounds; break; }
            Bounds bounds = default; bool found = false;
            for (int i = 0; i < 8; i++)
            {
                var corner = envelope.center + Vector3.Scale(envelope.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var world = actor.transform.TransformPoint(corner);
                if (!found) { bounds = new Bounds(world, Vector3.zero); found = true; }
                else bounds.Encapsulate(world);
            }
            if (!found) return;
            transform.localRotation = originalRotation;
            float tangent = Mathf.Tan(previewCamera.fieldOfView * Mathf.Deg2Rad * .5f);
            float distance = Mathf.Max(bounds.extents.y / tangent, bounds.extents.x / (tangent * previewCamera.aspect)) * 1.12f + bounds.extents.z;
            transform.position = bounds.center - transform.forward * distance;
            previewCamera.cullingMask = 1 << menuLayer;
            previewCamera.backgroundColor = Color.clear;
            menuPoseHeld = true;
        }

        void OnDisable()
        {
            menuPoseHeld = false;
            if (previewCamera) previewCamera.enabled = originalEnabled;
        }
    }
}
