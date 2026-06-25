using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BallSort.Adapter;
using BallSort.AnimationSequencer;
using BallSort.GameFlow;

namespace MNV.WinPopup
{
    [PopupPath("UI/Popups/WinPopup")]
    public class WinPopup : PopupBase
    {
        [SerializeField] private Button defaultNextButton;
        [SerializeField] private Button adsNextButton;
        [SerializeField] private AdsGroupDetector adsGroupDetector;
        [SerializeField] private NewFeatureBar newFeatureBar;
        [SerializeField] private AnimationHelper animationHelper;

        [SerializeField] private TMP_Text defaultCoin;
        [SerializeField] private TMP_Text adsCoin;

        public event Action OnClaimAdsNext;
        public event Action OnClaimDefaultNext;

        private readonly float _coin = GameConfigAdapter.winCoin;
        private int _levelCompleted;
        private PlaySceneController _playSceneController;
        private LoadingPopup _loadingPopup;

        protected override void Awake()
        {
            base.Awake();

            if (adsNextButton != null)
                adsNextButton.onClick.AddListener(OnClickAdsNext);

            if (defaultNextButton != null)
                defaultNextButton.onClick.AddListener(OnClickDefaultNext);

            if (adsGroupDetector == null)
                adsGroupDetector = GetComponentInChildren<AdsGroupDetector>();

            if (newFeatureBar == null)
                newFeatureBar = GetComponentInChildren<NewFeatureBar>(true);

            adsGroupDetector.OnMultiplierChanged += OnMultiplierChange;
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            animationHelper.StartAnimation();

            defaultCoin.text = $"+{_coin}";
            adsCoin.text = $"+{_coin * adsGroupDetector.GetCurrentMultiplier()}";
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            gameObject.SetActive(false);
            adsGroupDetector.ResetMoving();
        }

        public void Setup(int levelCompleted)
        {
            _levelCompleted = levelCompleted;
            if (newFeatureBar != null)
                newFeatureBar.Initialize(_levelCompleted);
        }

        public void SetPlaySceneController(PlaySceneController playSceneController)
        {
            _playSceneController = playSceneController;
        }

        public override void Refresh()
        {
            base.Refresh();

            if (adsGroupDetector != null)
                adsGroupDetector.StartRunning();

            if (newFeatureBar != null && newFeatureBar.gameObject.activeSelf)
                newFeatureBar.StartManually();
        }

        private void OnClickAdsNext()
        {
            if (adsGroupDetector != null)
            {
                float multiplier = adsGroupDetector.StopRunning();
                var ad = (int)(_coin * (multiplier - 1));
                UserData.AddCoin(ad, true);
            }

            ShowLoadingAndLoadNextLevel();
            OnClaimAdsNext?.Invoke();
        }

        private void OnClickDefaultNext()
        {
            if (adsGroupDetector != null)
                adsGroupDetector.StopRunning();

            Debug.Log("[WinPopup] Claim default reward (1.0x)");

            ShowLoadingAndLoadNextLevel();
            OnClaimDefaultNext?.Invoke();
        }

        private void ShowLoadingAndLoadNextLevel()
        {
            _loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(HandleLoadingPopupShowCompleted);
                _loadingPopup.StartManualLoading();
            }
            else
            {
                HandleLoadingPopupShowCompleted();
            }
        }

        private void HandleLoadingPopupShowCompleted()
        {
            PopupManager.Instance.Hide<WinPopup>();
            _playSceneController?.CheckNextLevel();
            _loadingPopup?.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }

        private void OnMultiplierChange(float multiplier)
        {
            adsCoin.text = $"+{multiplier * _coin}";
        }
    }
}