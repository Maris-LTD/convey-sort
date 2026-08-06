using System;
using BallSort;
using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.InGameSetting
{
    [PopupPath("UI/Popups/InGameSettings")]
    public class InGameSettingsPopup : PopupSettings
    {
        [SerializeField] private Button retryButton;
        [SerializeField] private Button homeButton;

        public Action OnClickRetry;
        public Action OnClickHome;

        [Inject] private readonly IGameAdsService _gameAdsService;

        private bool _skipResumeAds;

        protected override void Awake()
        {
            base.Awake();
            retryButton.onClick.AddListener(OnRetryButtonClick);
            homeButton.onClick.AddListener(OnHomeButtonClick);
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            bool showResumeAds = !_skipResumeAds;
            _skipResumeAds = false;

            base.Hide();

            if (showResumeAds)
                _gameAdsService.TryShowInter(InterPlacement.ResumeLevel, null, null);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryButtonClick);
            homeButton.onClick.RemoveListener(OnHomeButtonClick);
        }

        private void OnRetryButtonClick()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnRetry);
            _skipResumeAds = true;
            OnClickRetry?.Invoke();
            PopupManager.Instance.Hide( this);
        }

        private void OnHomeButtonClick()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnQuit);
            _skipResumeAds = true;
            OnClickHome?.Invoke();
            PopupManager.Instance.Hide( this);
        }
    }
}