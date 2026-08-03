using MNV.Notification;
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

        [SerializeField]
        private SettingToggle vibrationToggle;

        [SerializeField]
        private SettingToggle notificationToggle;

        private void OnEnable()
        {
            musicToggle.Setup(
                 AudioManager.Instance.audioSettings.IsMusicEnabled);

            sfxToggle.Setup(
                 AudioManager.Instance.audioSettings.IsSfxEnabled);

            if (vibrationToggle != null)
                vibrationToggle.Setup(
                    HapticManager.Instance.Settings.IsEnabled);

            if (notificationToggle != null)
                notificationToggle.Setup(
                    NotificationService.IsEnabled);

            musicToggle.OnValueChanged =
                OnMusicChanged;

            sfxToggle.OnValueChanged =
                OnSfxChanged;

            if (vibrationToggle != null)
                vibrationToggle.OnValueChanged =
                    OnVibrationChanged;

            if (notificationToggle != null)
                notificationToggle.OnValueChanged =
                    OnNotificationChanged;
        }

        private void OnDisable()
        {
            musicToggle.OnValueChanged = null;
            sfxToggle.OnValueChanged = null;

            if (vibrationToggle != null)
                vibrationToggle.OnValueChanged = null;

            if (notificationToggle != null)
                notificationToggle.OnValueChanged = null;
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

        private void OnVibrationChanged(bool value)
        {
            HapticManager.Instance.Settings.SetEnabled(value);

            if (value)
                HapticManager.Instance.Play(HapticType.Selection);
        }

        private void OnNotificationChanged(bool value)
        {
            NotificationService.SetEnabled(value);
        }

    }
}