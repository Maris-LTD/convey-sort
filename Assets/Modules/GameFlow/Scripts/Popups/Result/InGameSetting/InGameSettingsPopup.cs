using System;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/InGameSettings")]
    public class InGameSettingsPopup : PopupSettings
    {
        [SerializeField] private Button retryButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private GameObject defaultBackground;
        [SerializeField] private GameObject quickSpamBackground;
        [SerializeField] private SettingsControlSet quickSpamControls;

        public Action OnClickRetry;
        public Action OnClickHome;

        [Inject] private readonly IGameAds _gameAdsService;

        private bool _skipResumeAds;
        private SettingsControlSet _defaultControls;

        protected override void Awake()
        {
            CacheDefaultControls();

            base.Awake();
            retryButton.onClick.AddListener(OnRetryButtonClick);
            homeButton.onClick.AddListener(OnHomeButtonClick);
        }

        private void CacheDefaultControls()
        {
            _defaultControls ??= new SettingsControlSet(musicToggle, sfxToggle, vibrationToggle,
                notificationToggle, privacy, version);
        }

        public void SetQuickSpamLayout(bool useQuickSpamLayout)
        {
            CacheDefaultControls();

            if (defaultBackground != null)
                defaultBackground.SetActive(!useQuickSpamLayout);

            if (quickSpamBackground != null)
                quickSpamBackground.SetActive(useQuickSpamLayout);

            ApplyControls(useQuickSpamLayout && quickSpamControls != null && quickSpamControls.IsValid
                ? quickSpamControls
                : _defaultControls);
        }

        private void ApplyControls(SettingsControlSet controls)
        {
            if (controls == null || controls.MusicToggle == musicToggle)
                return;

            bool bound = isActiveAndEnabled;
            if (bound)
                UnbindControls();

            musicToggle = controls.MusicToggle;
            sfxToggle = controls.SfxToggle;
            vibrationToggle = controls.VibrationToggle;
            notificationToggle = controls.NotificationToggle;
            privacy = controls.PrivacyButton;
            version = controls.VersionText;

            if (bound)
                BindControls();
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            bool showResumeAds = !_skipResumeAds;
            _skipResumeAds = false;

            base.Hide();

            if (showResumeAds)
                _gameAdsService.TryShowInter(GameFlowAds.ResumeLevel, null, null);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryButtonClick);
            homeButton.onClick.RemoveListener(OnHomeButtonClick);
        }

        private void OnRetryButtonClick()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnRetry);
            _skipResumeAds = true;
            OnClickRetry?.Invoke();
            PopupManager.Instance.Hide( this);
        }

        private void OnHomeButtonClick()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnQuit);
            _skipResumeAds = true;
            OnClickHome?.Invoke();
            PopupManager.Instance.Hide( this);
        }
    }
}