using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class SettingsPage : SlidePage
    {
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

        public SettingToggle MusicToggle => musicToggle;
        public SettingToggle SfxToggle => sfxToggle;
        public SettingToggle VibrationToggle => vibrationToggle;
        public SettingToggle NotificationToggle => notificationToggle;
        public TMP_Text VersionText => versionText;

        public void SetFeedbackSettings(IFeedbackSettings feedback) => _overrideFeedbackSettings = feedback;

        protected override void Awake()
        {
            base.Awake();
            _moduleUi?.RegisterPage(PageIds.Settings, this);
            BindControls();
        }

        private void OnEnable()
        {
            RefreshControls();
        }

        private void OnDestroy()
        {
            _moduleUi?.UnregisterPage(PageIds.Settings, this);
            UnbindControls();
        }

        private void BindControls()
        {
            if (musicToggle != null) musicToggle.OnValueChanged = OnMusicChanged;
            if (sfxToggle != null) sfxToggle.OnValueChanged = OnSfxChanged;
            if (vibrationToggle != null) vibrationToggle.OnValueChanged = OnVibrationChanged;
            if (notificationToggle != null) notificationToggle.OnValueChanged = OnNotificationChanged;
            if (privacyButton != null) privacyButton.onClick.AddListener(OnPrivacyClicked);
        }

        private void UnbindControls()
        {
            if (musicToggle != null) musicToggle.OnValueChanged = null;
            if (sfxToggle != null) sfxToggle.OnValueChanged = null;
            if (vibrationToggle != null) vibrationToggle.OnValueChanged = null;
            if (notificationToggle != null) notificationToggle.OnValueChanged = null;
            if (privacyButton != null) privacyButton.onClick.RemoveListener(OnPrivacyClicked);
        }

        public void RefreshControls()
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

        public void OnMusicChanged(bool value) => ActiveFeedback?.SetMusicEnabled(value);

        public void OnSfxChanged(bool value)
        {
            ActiveFeedback?.SetSfxEnabled(value);
            if (value) _uiFeedback?.PlayClickSound();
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
