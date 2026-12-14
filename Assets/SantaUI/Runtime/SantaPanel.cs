using TMPro;
using UnityEngine;

namespace SantaEndless.UI
{
    /// <summary>Saved native panel. All artwork and text references are serialized by the Editor authoring tool.</summary>
    public sealed class SantaPanel : MonoBehaviour
    {
        public string id;
        public TMP_Text[] values;
        public void Put(string key, string value)
        {
            foreach (var t in values)
                if (t && t.name == key) { if (t.text != value) t.text = value; return; }
        }
    }
}
