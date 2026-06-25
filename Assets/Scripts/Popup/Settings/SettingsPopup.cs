using UnityEngine;

namespace MNV
{
    [PopupPath("UI/Popups/Settings")]
    public class PopupSettings : PopupBase
    {
        [SerializeField]
        private SettingToggle musicToggle;

        [SerializeField]
        private SettingToggle sfxToggle;

        private void OnEnable()
        {
            musicToggle.Setup(
                 AudioManager.Instance.audioSettings.IsMusicEnabled);

            sfxToggle.Setup(
                 AudioManager.Instance.audioSettings.IsSfxEnabled);

            musicToggle.OnValueChanged =
                OnMusicChanged;

            sfxToggle.OnValueChanged =
                OnSfxChanged;
        }

        private void OnDisable()
        {
            musicToggle.OnValueChanged = null;
            sfxToggle.OnValueChanged = null;
        }

        private void OnMusicChanged(bool value)
        {
            AudioManager.Instance.audioSettings.SetMusicEnabled(
                value);
        }

        private void OnSfxChanged(bool value)
        {
            AudioManager.Instance.audioSettings.SetSfxEnabled(
                value);

            if (value)
            {
                AudioManager.Instance.PlaySfx(
                    SfxId.ButtonClick);
            }
        }

    }
}