using UnityEngine;

namespace SantaEndless.UI
{
    [ExecuteAlways]
    public sealed class SantaSafeArea : MonoBehaviour
    {
        public RectTransform safeAreaRoot;
        public RectTransform contentRoot;
        [Min(0)] public float reservedTop = 90;
        Rect last; int width, height;
        void OnEnable() { width = 0; Apply(); }
        void Update() { if (last != Screen.safeArea || width != Screen.width || height != Screen.height) Apply(); }
        void Apply()
        {
            if (!safeAreaRoot || !contentRoot || Screen.width < 1 || Screen.height < 1) return;
            last = Screen.safeArea; width = Screen.width; height = Screen.height;
            safeAreaRoot.anchorMin = last.min / new Vector2(width, height);
            safeAreaRoot.anchorMax = last.max / new Vector2(width, height);
            safeAreaRoot.offsetMin = safeAreaRoot.offsetMax = Vector2.zero;
            contentRoot.anchorMin = Vector2.zero; contentRoot.anchorMax = Vector2.one;
            contentRoot.offsetMin = Vector2.zero; contentRoot.offsetMax = new Vector2(0, -reservedTop);
        }
    }
}
