using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    [RequireComponent(typeof(Image))]
    public sealed class SantaSlicedFill : MonoBehaviour
    {
        public Image image;
        [SerializeField, Range(0, 1)] float fraction = 1;
        public float Fraction => fraction;
        void Awake() { if (!image) image = GetComponent<Image>(); Apply(); }
        void OnEnable() { if (!image) image = GetComponent<Image>(); Apply(); }
        public void SetFraction(float value)
        {
            value = float.IsNaN(value) || float.IsInfinity(value) ? 0 : Mathf.Clamp01(value);
            if (fraction == value && image && image.enabled == (value > 0)) return;
            fraction = value; Apply();
        }
        void Apply()
        {
            if (!image) return;
            image.type = Image.Type.Sliced;
            var rect = image.rectTransform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = new Vector2(fraction, 1);
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            image.enabled = fraction > 0;
            // No minimum-cap width: Unity adjusts sliced borders inside this exact rect,
            // including near-zero widths, and the empty state emits no geometry.
        }
    }
}
