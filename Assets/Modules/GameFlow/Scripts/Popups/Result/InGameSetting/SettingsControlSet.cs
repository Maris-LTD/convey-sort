using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class SettingsControlSet
    {
        [SerializeField] private SettingToggle musicToggle;
        [SerializeField] private SettingToggle sfxToggle;
        [SerializeField] private SettingToggle vibrationToggle;
        [SerializeField] private SettingToggle notificationToggle;
        [SerializeField] private Button privacyButton;
        [SerializeField] private TMP_Text versionText;

        public SettingsControlSet() { }

        public SettingsControlSet(SettingToggle music, SettingToggle sfx, SettingToggle vibration,
            SettingToggle notification, Button privacy, TMP_Text version)
        {
            musicToggle = music;
            sfxToggle = sfx;
            vibrationToggle = vibration;
            notificationToggle = notification;
            privacyButton = privacy;
            versionText = version;
        }

        public SettingToggle MusicToggle => musicToggle;
        public SettingToggle SfxToggle => sfxToggle;
        public SettingToggle VibrationToggle => vibrationToggle;
        public SettingToggle NotificationToggle => notificationToggle;
        public Button PrivacyButton => privacyButton;
        public TMP_Text VersionText => versionText;

        public bool IsValid => musicToggle != null && sfxToggle != null;
    }
}
