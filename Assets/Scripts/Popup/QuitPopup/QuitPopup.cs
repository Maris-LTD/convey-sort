using System;
using UnityEngine;
using UnityEngine.UI;
using VcGame.AnimationSequencer;

namespace MNV
{
    [PopupPath("UI/Popups/QuitPopup")]
    public class QuitPopup : PopupBase
    {
        [SerializeField] private Button homeButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private AnimationHelper animationHelper;

        private Action _onHome;
        private Action _onRetry;

        private LoadingPopup _loadingPopup;
        
        protected override void Awake()
        {
            base.Awake();
            if (homeButton != null)
                homeButton.onClick.AddListener(OnHomeButtonClicked);
            if (retryButton != null)
                retryButton.onClick.AddListener(OnRetryButtonClicked);
        }

        public override void Refresh()
        {
            base.Refresh();
            animationHelper?.StartAnimation();
        }

        public void Init(Action onHome, Action onRetry)
        {
            _onHome = onHome;
            _onRetry = onRetry;
        }
        
        public void OnDestroy()
        {
            _onHome = null;
            _onRetry = null;
        }

        private void OnHomeButtonClicked()
        {
            ShowLoadingWithCallback(() =>
            {
                _onHome?.Invoke();
            });
        }

        private void OnRetryButtonClicked()
        {
            ShowLoadingWithCallback(() =>
            {
                _onRetry?.Invoke();
            });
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
            PopupManager.Instance.Hide<QuitPopup>();
            _loadingPopup.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }
    }
}