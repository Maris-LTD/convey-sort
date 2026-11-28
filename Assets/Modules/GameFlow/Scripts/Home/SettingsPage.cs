using System;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public enum SettingsScreenMode
    {
        SettingsOnly = 0,
        ProfileAndSettings = 1
    }

    public class SettingsPage : SlidePage
    {
        [Serializable]
        public class SettingsControlsGroup
        {
            public GameObject root;
            public SettingToggle musicToggle;
            public SettingToggle sfxToggle;
            public SettingToggle quickPlayToggle;
            public SettingToggle vibrationToggle;
            public SettingToggle notificationToggle;
            public Button privacyButton;
            public TMP_Text versionText;
        }

        [Header("Screen Mode Config")]
        [SerializeField] private SettingsScreenMode screenMode = SettingsScreenMode.ProfileAndSettings;
        [SerializeField] private TMP_Text headerTitle;
        [SerializeField] private SettingsControlsGroup settingsOnlyGroup;
        [SerializeField] private SettingsControlsGroup profileAndSettingsGroup;

        [Header("Legacy Fallback")]
        [SerializeField] private SettingToggle musicToggle;
        [SerializeField] private SettingToggle sfxToggle;
        [SerializeField] private SettingToggle vibrationToggle;
        [SerializeField] private SettingToggle notificationToggle;
        [SerializeField] private Button privacyButton;
        [SerializeField] private TMP_Text versionText;

        [Inject] private readonly IFeedbackSettings _feedbackSettings;
        [Inject] private readonly IUiFeedback _uiFeedback;
        [Inject] private readonly IGameHaptic _haptic;
        [Inject] private readonly INotificationPermission _notifications;
        [Inject] private readonly IModuleUiRegistry _moduleUi;

        private IFeedbackSettings _overrideFeedbackSettings;
        private IFeedbackSettings ActiveFeedback => _overrideFeedbackSettings ?? _feedbackSettings;

        private const string PrivacyUrl = "https://sites.google.com/view/amobear-privacy-policy/home";
        private const string QuickPlayPrefsKey = "Settings_QuickPlay";

        public static SettingsScreenMode ActiveScreenMode { get; private set; } = SettingsScreenMode.ProfileAndSettings;

        public SettingsScreenMode ScreenMode => screenMode;
        public SettingToggle MusicToggle => ActiveGroup?.musicToggle ?? musicToggle;
        public SettingToggle SfxToggle => ActiveGroup?.sfxToggle ?? sfxToggle;
        public SettingToggle QuickPlayToggle => ActiveGroup?.quickPlayToggle;
        public SettingToggle VibrationToggle => ActiveGroup?.vibrationToggle ?? vibrationToggle;
        public SettingToggle NotificationToggle => ActiveGroup?.notificationToggle ?? notificationToggle;
        public TMP_Text VersionText => ActiveGroup?.versionText ?? versionText;

        private SettingsControlsGroup ActiveGroup => screenMode == SettingsScreenMode.ProfileAndSettings
            ? profileAndSettingsGroup
            : settingsOnlyGroup;

        public void SetFeedbackSettings(IFeedbackSettings feedback) => _overrideFeedbackSettings = feedback;

        public void SetScreenMode(SettingsScreenMode mode)
        {
            screenMode = mode;
            ApplyScreenMode();
            RefreshControls();
        }

        protected override void Awake()
        {
            base.Awake();
            ActiveScreenMode = screenMode;
            _moduleUi?.RegisterPage(PageIds.Settings, this);
            ApplyScreenMode();
            BindControls();
        }

        private void OnEnable()
        {
            ApplyScreenMode();
            RefreshControls();
        }

        private void OnDestroy()
        {
            _moduleUi?.UnregisterPage(PageIds.Settings, this);
            UnbindControls();
        }

        private void ApplyScreenMode()
        {
            ActiveScreenMode = screenMode;
            bool isProfile = screenMode == SettingsScreenMode.ProfileAndSettings;

            if (settingsOnlyGroup?.root != null)
                settingsOnlyGroup.root.SetActive(!isProfile);

            if (profileAndSettingsGroup?.root != null)
                profileAndSettingsGroup.root.SetActive(isProfile);

            if (headerTitle != null)
                headerTitle.text = isProfile ? "PROFILE" : "SETTINGS";
        }

        private void BindControls()
        {
            BindGroup(settingsOnlyGroup);
            BindGroup(profileAndSettingsGroup);

            if (musicToggle != null) musicToggle.OnValueChanged = OnMusicChanged;
            if (sfxToggle != null) sfxToggle.OnValueChanged = OnSfxChanged;
            if (vibrationToggle != null) vibrationToggle.OnValueChanged = OnVibrationChanged;
            if (notificationToggle != null) notificationToggle.OnValueChanged = OnNotificationChanged;
            if (privacyButton != null) privacyButton.onClick.AddListener(OnPrivacyClicked);
        }

        private void UnbindControls()
        {
            UnbindGroup(settingsOnlyGroup);
            UnbindGroup(profileAndSettingsGroup);

            if (musicToggle != null) musicToggle.OnValueChanged = null;
            if (sfxToggle != null) sfxToggle.OnValueChanged = null;
            if (vibrationToggle != null) vibrationToggle.OnValueChanged = null;
            if (notificationToggle != null) notificationToggle.OnValueChanged = null;
            if (privacyButton != null) privacyButton.onClick.RemoveListener(OnPrivacyClicked);
        }

        private void BindGroup(SettingsControlsGroup group)
        {
            if (group == null) return;
            if (group.musicToggle != null) group.musicToggle.OnValueChanged = OnMusicChanged;
            if (group.sfxToggle != null) group.sfxToggle.OnValueChanged = OnSfxChanged;
            if (group.quickPlayToggle != null) group.quickPlayToggle.OnValueChanged = OnQuickPlayChanged;
            if (group.vibrationToggle != null) group.vibrationToggle.OnValueChanged = OnVibrationChanged;
            if (group.notificationToggle != null) group.notificationToggle.OnValueChanged = OnNotificationChanged;
            if (group.privacyButton != null) group.privacyButton.onClick.AddListener(OnPrivacyClicked);
        }

        private void UnbindGroup(SettingsControlsGroup group)
        {
            if (group == null) return;
            if (group.musicToggle != null) group.musicToggle.OnValueChanged = null;
            if (group.sfxToggle != null) group.sfxToggle.OnValueChanged = null;
            if (group.quickPlayToggle != null) group.quickPlayToggle.OnValueChanged = null;
            if (group.vibrationToggle != null) group.vibrationToggle.OnValueChanged = null;
            if (group.notificationToggle != null) group.notificationToggle.OnValueChanged = null;
            if (group.privacyButton != null) group.privacyButton.onClick.RemoveListener(OnPrivacyClicked);
        }

        public void RefreshControls()
        {
            RefreshGroup(ActiveGroup);
            RefreshLegacyControls();
        }

        private void RefreshGroup(SettingsControlsGroup group)
        {
            if (group == null) return;
            var fb = ActiveFeedback;
            if (fb != null)
            {
                if (group.musicToggle != null) group.musicToggle.Setup(fb.IsMusicEnabled);
                if (group.sfxToggle != null) group.sfxToggle.Setup(fb.IsSfxEnabled);
                if (group.vibrationToggle != null) group.vibrationToggle.Setup(fb.IsHapticEnabled);
            }

            if (group.quickPlayToggle != null)
                group.quickPlayToggle.Setup(IsQuickPlayEnabled());

            if (group.notificationToggle != null && _notifications != null)
                group.notificationToggle.Setup(_notifications.IsEnabled);

            if (group.versionText != null)
                group.versionText.text = $"VERSION {Application.version}";
        }

        private void RefreshLegacyControls()
        {
            var fb = ActiveFeedback;
            if (fb != null)
            {
                if (musicToggle != null) musicToggle.Setup(fb.IsMusicEnabled);
                if (sfxToggle != null) sfxToggle.Setup(fb.IsSfxEnabled);
                if (vibrationToggle != null) vibrationToggle.Setup(fb.IsHapticEnabled);
            }

            if (notificationToggle != null && _notifications != null)
                notificationToggle.Setup(_notifications.IsEnabled);

            if (versionText != null)
                versionText.text = $"Ver : {Application.version}";
        }

        public static bool IsQuickPlayEnabled() => PlayerPrefs.GetInt(QuickPlayPrefsKey, 0) == 1;

        public void OnMusicChanged(bool value) => ActiveFeedback?.SetMusicEnabled(value);

        public void OnSfxChanged(bool value)
        {
            ActiveFeedback?.SetSfxEnabled(value);
            if (value) _uiFeedback?.PlayClickSound();
        }

        public void OnQuickPlayChanged(bool value)
        {
            PlayerPrefs.SetInt(QuickPlayPrefsKey, value ? 1 : 0);
            PlayerPrefs.Save();
            _uiFeedback?.PlayClickSound();
        }

        public void OnVibrationChanged(bool value)
        {
            ActiveFeedback?.SetHapticEnabled(value);
            if (value) _haptic?.Play(HapticType.Selection);
        }

        public void OnNotificationChanged(bool value) => _notifications?.SetEnabled(value);

        public void OnPrivacyClicked() => Application.OpenURL(PrivacyUrl);
    }
}
