using Electron.Eject;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/Settings")]
    public class PopupSettings : PopupBase
    {
        [SerializeField]
        protected SettingToggle musicToggle;

        [SerializeField]
        protected SettingToggle sfxToggle;

        [SerializeField]
        protected SettingToggle vibrationToggle;

        [SerializeField]
        protected SettingToggle notificationToggle;

        [SerializeField] private Button restorePurchase;
        [SerializeField] private Button SupportBtn;

        [SerializeField] protected Button privacy;
        [SerializeField] protected TMP_Text version;

        [SerializeField] private string supportUrl = "https://m.me/VCGame.support";
        [SerializeField] private string privacyUrl = "https://sites.google.com/view/amobear-privacy-policy/home";
        
        [Inject] private readonly IGameToast _toast;
        [Inject] private readonly IFeedbackSettings _feedbackSettings;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;
        [Inject] private readonly INotificationPermission _notifications;
        [Inject] private readonly IPurchaseRestorer _purchaseRestorer;

        private bool _restoring;

        private void OnEnable()
        {
            BindControls();
        }

        protected void BindControls()
        {
            musicToggle.Setup(
                 _feedbackSettings.IsMusicEnabled);

            sfxToggle.Setup(
                 _feedbackSettings.IsSfxEnabled);

            if (vibrationToggle != null)
                vibrationToggle.Setup(
                    _feedbackSettings.IsHapticEnabled);

            if (notificationToggle != null)
                notificationToggle.Setup(
                    _notifications != null && _notifications.IsEnabled);

            if (SupportBtn != null)
                SupportBtn.onClick.AddListener(OnSupportBtnClicked);

            if (restorePurchase != null)
            {
                restorePurchase.onClick.AddListener(OnRestorePurchased);
            }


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

            if (privacy != null)
            {
                privacy.onClick.AddListener(OnPrivacyClick);
            }

            if (version != null)
            {
                version.text = $"Ver : {Application.version}";
            }
        }

        private void OnDisable()
        {
            UnbindControls();
        }

        protected void UnbindControls()
        {
            if (SupportBtn != null)
                SupportBtn.onClick.RemoveListener(OnSupportBtnClicked);

            musicToggle.OnValueChanged = null;
            sfxToggle.OnValueChanged = null;

            if (vibrationToggle != null)
                vibrationToggle.OnValueChanged = null;

            if (notificationToggle != null)
                notificationToggle.OnValueChanged = null;

            if (privacy != null)
            {
                privacy.onClick.RemoveListener(OnPrivacyClick);
            }

            if (restorePurchase != null)
            {
                restorePurchase.onClick.RemoveListener(OnRestorePurchased);
            }
        }

        private void OnMusicChanged(bool value)
        {
            _feedbackSettings.SetMusicEnabled(
                value);
        }

        private void OnSfxChanged(bool value)
        {
            _feedbackSettings.SetSfxEnabled(
                value);

            if (value)
            {
                _gameAudio.PlaySfx(
                    GameFlowSfx.ButtonClick);
            }
        }

        private void OnVibrationChanged(bool value)
        {
            _feedbackSettings.SetHapticEnabled(value);

            if (value)
                _haptic.Play(HapticType.Selection);
        }

        private void OnNotificationChanged(bool value)
        {
            _notifications?.SetEnabled(value);
        }

        private void OnSupportBtnClicked()
        {
            Application.OpenURL(supportUrl);
        }

        private void OnRestorePurchased()
        {
#if UNITY_EDITOR || (!UNITY_IOS && !UNITY_ANDROID)
            _toast.Show("Platform not supported.");
            return;
#else
            if (_restoring)
                return;

            _restoring = true;
            restorePurchase.interactable = false;
            _toast.Show("Restoring purchases...");

            if (_purchaseRestorer == null || !_purchaseRestorer.RestorePurchases(OnRestoreFinished))
                OnRestoreFinished(false);
#endif
        }

        private void OnRestoreFinished(bool success)
        {
            _restoring = false;

            if (restorePurchase != null)
                restorePurchase.interactable = true;

            _toast.Show(success
                ? "Restore completed!"
                : "Nothing to restore!");
        }


        private void OnPrivacyClick()
        {
            Application.OpenURL(privacyUrl);
        }
    }
}