using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaSettings : MonoBehaviour
    {
        public Slider music, sfx;
        D3SoundManager owner;
        void Awake() { music.onValueChanged.AddListener(Music); sfx.onValueChanged.AddListener(Sfx); }
        public void Bind(D3SoundManager sound)
        {
            owner = sound;
            if (!owner) return;
            owner.musicVolumeSlider = music; owner.SFXVolumeSlider = sfx;
            music.SetValueWithoutNotify(owner.musicVolume); sfx.SetValueWithoutNotify(owner.SFXVolume);
        }
        void Music(float value) { if (owner) owner.OnMusicVolumeSliderUpdated(); }
        void Sfx(float value) { if (owner) owner.OnSFXVolumeSliderUpdated(); }
        public void Save() { if (owner) { owner.OnAudioDataUpdated(); PlayerPrefs.Save(); } }
        void OnDestroy() { music.onValueChanged.RemoveListener(Music); sfx.onValueChanged.RemoveListener(Sfx); }
    }
}
