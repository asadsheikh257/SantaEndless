using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaLoader : MonoBehaviour
    {
        [Min(0), Tooltip("Unscaled minimum. Completion also waits for the real destination readiness barrier.")]
        public float minimumDuration = 1;
        public Image progressFill;
        public TMP_Text progressText;
        public Button retry;
        float previous;
        SantaSlicedFill progressView;
        void Awake() { if(progressFill) progressView=progressFill.GetComponent<SantaSlicedFill>(); }
        public void Progress(float value)
        {
            previous = Mathf.Max(previous, Mathf.Clamp01(value));
            if (progressView) progressView.SetFraction(previous);
            if (progressText) progressText.SetText("LOADING  {0:0}%", previous * 100);
        }
        public void ResetProgress() { previous=0; Progress(0); if(retry) { retry.onClick.RemoveAllListeners(); retry.gameObject.SetActive(false); } }
        public void Failed(UnityEngine.Events.UnityAction action)
        {
            if(progressText) progressText.text="UNABLE TO LOAD – PLEASE RETRY";
            if(retry) { retry.gameObject.SetActive(true); retry.onClick.RemoveAllListeners(); retry.onClick.AddListener(action); }
        }
    }
}
