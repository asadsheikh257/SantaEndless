using UnityEngine;

namespace SantaEndlessRunner
{
    // Fits only the existing transparent preview image, between existing panel controls.
    // The preview camera separately frames the complete animation envelope. No masking.
    [RequireComponent(typeof(RectTransform))]
    public sealed class SantaPreviewLayout : MonoBehaviour
    {
        public RectTransform upperBoundary;
        public RectTransform lowerBoundary;
        public float padding = 8f;
        public float maximumSize = 280f;

        RectTransform imageRect;
        RectTransform parentRect;
        readonly Vector3[] corners = new Vector3[4];
        Vector2 originalCenter;
        Vector2 lastParentSize;
        int lastWidth, lastHeight;
        bool initialized, dirty;

        void Awake()
        {
            imageRect = (RectTransform)transform;
            parentRect = imageRect.parent as RectTransform;
            originalCenter = (Vector2)imageRect.localPosition + imageRect.rect.center;
            initialized = true;
        }

        void OnEnable() => dirty = true;

        void LateUpdate()
        {
            if (!initialized || !parentRect || !upperBoundary || !lowerBoundary) return;
            Vector2 size = parentRect.rect.size;
            if (!dirty && Screen.width == lastWidth && Screen.height == lastHeight && size == lastParentSize) return;
            if (parentRect.lossyScale.sqrMagnitude < 0.0001f) return;

            upperBoundary.GetWorldCorners(corners);
            float upper = float.PositiveInfinity;
            for (int i = 0; i < corners.Length; i++)
                upper = Mathf.Min(upper, parentRect.InverseTransformPoint(corners[i]).y);
            lowerBoundary.GetWorldCorners(corners);
            float lower = float.NegativeInfinity;
            for (int i = 0; i < corners.Length; i++)
                lower = Mathf.Max(lower, parentRect.InverseTransformPoint(corners[i]).y);
            upper -= padding;
            lower += padding;
            if (upper <= lower) return;

            float left = parentRect.rect.xMin + padding;
            float right = parentRect.rect.xMax - padding;
            float centerX = Mathf.Clamp(originalCenter.x, left, right);
            float side = Mathf.Min(maximumSize, upper - lower, 2f * Mathf.Min(centerX - left, right - centerX));
            if (side <= 1f) return;
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, side);
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, side);
            Vector3 position = imageRect.localPosition;
            position.x = centerX + (imageRect.pivot.x - 0.5f) * side;
            position.y = (upper + lower) * 0.5f + (imageRect.pivot.y - 0.5f) * side;
            imageRect.localPosition = position;
            lastParentSize = size;
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            dirty = false;
        }
    }
}
