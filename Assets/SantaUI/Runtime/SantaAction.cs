using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class SantaAction : MonoBehaviour
    {
        public string action;
        public int argument;
        SantaScreen owner;
        Button button;
        void Awake() { owner = GetComponentInParent<SantaScreen>(true); button = GetComponent<Button>(); button.onClick.AddListener(Invoke); }
        void Invoke()
        {
            if (!owner || SantaFlow.Busy) return;
            // Native transaction methods already play their own click. Navigation uses the same existing clip once.
            if(action!="buyOffer"&&action!="buyBoard"&&action!="confirmCharacter"&&action!="upgrade"&&action!="revive"&&action!="board"&&D3SoundManager.instance)
                D3SoundManager.instance.PlayingSound("Button");
            owner.Command(action, argument);
        }
        void OnDestroy() { if (button) button.onClick.RemoveListener(Invoke); }
    }
}
