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
            }
            if (!actor || !actorAnimator) return;
            if (!actorReady)
            {
                // Preview owners remove the gameplay controller after instantiation.
                if (actor.GetComponent<D3Controller>()) return;
                actorReady = true;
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

        void OnDisable()
        {
            if (previewCamera) previewCamera.enabled = originalEnabled;
        }
    }
}
