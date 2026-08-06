using BallSort;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BallSort.Adapter;
using BallSort.AnimationSequencer;
using BallSort.GameData;
using BallSort.GameFlow;
using Electron.Eject;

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
        
        private readonly float _coin = GameConfigAdapter.WinCoin;
        private int _levelCompleted;
        private int _coinMultiplier;
        private LoadingPopup _loadingPopup;

        [Inject] private readonly IGameAdsService gameAdsService;
        [Inject] private readonly ILevelFlowService levelFlowService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        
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

        private void OnEnable()
        {
            if (!gameAdsService.CanShowReward(RewardPlacement.Victory))
            {
                adsNextButton.gameObject.SetActive(false);
                adsGroupDetector.gameObject.SetActive(false);
            }
            else
            {
                adsNextButton.gameObject.SetActive(true);
                adsGroupDetector.gameObject.SetActive(true);

                // ad_offered đúng lúc NÚT HIỆN RA (docs), không phải lúc bấm.
                gameAdsService.NotifyRewardOffered(RewardPlacement.Victory);
            }
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            animationHelper.StartAnimation();

            defaultCoin.text = $"+{_coin * _coinMultiplier}<sprite=0>";
            adsCoin.text = $"+{_coin * _coinMultiplier * adsGroupDetector.GetCurrentMultiplier()}<sprite=0>";
            
            DisableButton();
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            gameObject.SetActive(false);
            adsGroupDetector.ResetMoving();
        }

        public void Setup(int levelCompleted, LevelType levelType)
        {
            _levelCompleted = levelCompleted;
            if (newFeatureBar != null)
                newFeatureBar.Initialize(_levelCompleted);
            
            switch (levelType)
            {
                case LevelType.Hard:
                    _coinMultiplier = GameConfigAdapter.HardMultiplier;
                    return;
                case LevelType.SuperHard:
                    _coinMultiplier = GameConfigAdapter.SuperHardMultiplier;
                    return;
                default:
                    _coinMultiplier = 1;
                    return;
            }   

        }

        public override void Refresh()
        {
            base.Refresh();

            if (adsGroupDetector != null)
                adsGroupDetector.StartRunning();

            if (newFeatureBar != null && newFeatureBar.gameObject.activeSelf)
                newFeatureBar.StartManually(EnableButton);
            else
            {
                EnableButton();
            }
        }

        private void OnClickAdsNext()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnWatchAd);
            DisableButton();
            gameAdsService.TryShowReward(RewardPlacement.Victory, () =>
            {
                if (adsGroupDetector != null)
                {
                    float multiplier = adsGroupDetector.StopRunning();
                    var ad = (int)(_coin * _coinMultiplier * (multiplier - 1));
                    _gameCoinData.AddCoin(ad, true, addToCache: true);
                    BallSort.Analytics.GameEconomyAnalytics.Earn(
                        VCGames.LiveOps.Analytics.Game.ResourceType.Coin, ad,
                        VCGames.LiveOps.Analytics.Game.Source.RewardedAd);
                }

                ShowLoadingAndLoadNextLevel();
            }, null);
        }

        private void OnClickDefaultNext()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnNextLevel);
            DisableButton();

            if (adsGroupDetector != null)
                adsGroupDetector.StopRunning();

            gameAdsService.TryShowInter(InterPlacement.WinLevel, ShowLoadingAndLoadNextLevel, ShowLoadingAndLoadNextLevel);
        }

        private void ShowLoadingAndLoadNextLevel()
        {
            EnableButton();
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
            levelFlowService?.CheckNextLevel();
            _loadingPopup?.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }

        private void OnMultiplierChange(float multiplier)
        {
            adsCoin.text = $"+{multiplier * _coin * _coinMultiplier}<sprite=0>";
        }

        private void DisableButton()
        {
            adsNextButton.interactable = false;
            defaultNextButton.interactable = false;
        }

        private void EnableButton()
        {
            adsNextButton.interactable = true;
            defaultNextButton.interactable = true;
        }
    }
}