using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/RetryPopup")]
    public class RetryPopup : PopupBase
    {
        [SerializeField] private Button retryButton;

        [Inject] private readonly IGameLiveData _gameLiveData;
        [Inject] private readonly IGameAds _gameAdsService;
        
        private Action _onRetry;
        private LoadingPopup _loadingPopup;

        protected override void Awake()
        {
            base.Awake();
            retryButton.onClick.AddListener(HandleRetryClicked);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(HandleRetryClicked);
        }

        public void Initialize(Action onRetry)
        {
            _onRetry = onRetry;
        }

        private void HandleRetryClicked()
        {
            if (!_gameLiveData.HasLife())
            {
                PopupManager.Instance.Show<MoreLivesPopup>()
                    .SetOnClose(ExecuteRetry);
                return;
            }

            ExecuteRetry();
        }

        private void ExecuteRetry()
        {
            if (_gameLiveData.IsUnlimitedLive)
            {
                ShowRetryInterThenLoading();
                return;
            }
            
            var confirmFailPopup = PopupManager.Instance.Get<ConfirmFailPopup>();
            if (confirmFailPopup != null)
            {
                confirmFailPopup.Init("Retry Level?","Retry",true, ShowRetryInterThenLoading);
            }

            PopupManager.Instance.Show<ConfirmFailPopup>();
        }

        private void ShowRetryInterThenLoading()
        {
            _gameAdsService.TryShowInter(GameFlowAds.TryLevelAgain, ShowRetryLoading, ShowRetryLoading);
        }

        private void ShowRetryLoading()
        {
            ShowLoadingWithCallback(HandleRetry);
        }

        private void HandleRetry()
        {
            _onRetry?.Invoke();
            _onRetry = null;
            
            
            PopupManager.Instance.Hide<ConfirmFailPopup>();
            PopupManager.Instance.Hide<RetryPopup>();
        }
        
        private void ShowLoadingWithCallback(Action onLoadingComplete)
        {
            _loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(() => HandleLoadingPopupShowCompleted(onLoadingComplete));
                _loadingPopup.StartManualLoading();
            }
            else
            {
                onLoadingComplete?.Invoke();
            }
        }

        private void HandleLoadingPopupShowCompleted(Action onLoadingComplete)
        {
            onLoadingComplete?.Invoke();
            _loadingPopup.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }
    }
}