using System;
using TMPro;
using UnityEngine;

namespace SantaEndless.UI
{
    // Authoring lookup table only. Bind direct references into saved prefabs; do not
    // retain this entire catalog from a persistent runtime manager or gameplay view.
    // Does not construct panels, initialize plugins or load scenes.
    public sealed class SantaUIAssets : ScriptableObject
    {
        [Serializable] public sealed class Entry { public string key; public Sprite sprite; }
        public Entry[] sprites;
        public Sprite snowBackground, santaCutout;
        public TMP_FontAsset displayFont, bodyFont;
        public Material displayCream, displayGold, bodyCream;

        public Sprite Find(string key)
        {
            if (sprites == null) return null;
            foreach (Entry entry in sprites) if (entry.key == key) return entry.sprite;
            return null;
        }
    }
}
