using UnityEngine;
using UnityEngine.Audio;

namespace Games.Modules.Feedback
{
    public class AudioSettings : MonoBehaviour
    {
        [SerializeField]
        private AudioMixer mixer;

        private const string MUSIC_KEY = "music_enabled";
        private const string SFX_KEY = "sfx_enabled";

        public bool IsMusicEnabled { get; private set; }
        public bool IsSfxEnabled { get; private set; }

        private void Awake()
        {
            IsMusicEnabled =
                PlayerPrefs.GetInt(MUSIC_KEY, 1) == 1;

            IsSfxEnabled =
                PlayerPrefs.GetInt(SFX_KEY, 1) == 1;
        }

        private void Start()
        {
            ApplyMusic();
            ApplySfx();
        }

        public void SetMusicEnabled(bool enabled)
        {
            IsMusicEnabled = enabled;

            PlayerPrefs.SetInt(
                MUSIC_KEY,
                enabled ? 1 : 0);

            ApplyMusic();
        }

        public void SetSfxEnabled(bool enabled)
        {
            IsSfxEnabled = enabled;

            PlayerPrefs.SetInt(
                SFX_KEY,
                enabled ? 1 : 0);

            ApplySfx();
        }

        private void ApplyMusic()
        {
            mixer.SetFloat(
                "MusicVolume",
                IsMusicEnabled ? 0f : -80f);
        }

        private void ApplySfx()
        {
            mixer.SetFloat(
                "SfxVolume",
                IsSfxEnabled ? 0f : -80f);
        }
    }
}