using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Electron.Eject;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/WinPopup")]
    public class WinPopup : PopupBase
    {
        [SerializeField] private Button defaultNextButton;
        [SerializeField] private Button adsNextButton;
        [SerializeField] private AdsGroupDetector adsGroupDetector;
        [SerializeField] private NewFeatureBar newFeatureBar;
        [SerializeField] private AnimationHelper animationHelper;

        [SerializeField] private TMP_Text defaultCoin;
        [SerializeField] private TMP_Text adsCoin;
        
        private readonly float _coin = GameFlowConfig.WinCoin;
        private int _levelCompleted;
        private int _coinMultiplier;
        private LoadingPopup _loadingPopup;

        [Inject] private readonly IGameAds gameAdsService;
        [Inject] private readonly ILevelSession _levelSession;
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
            if (!gameAdsService.CanShowReward(GameFlowAds.Victory))
            {
                adsNextButton.gameObject.SetActive(false);
                adsGroupDetector.gameObject.SetActive(false);
            }
            else
            {
                adsNextButton.gameObject.SetActive(true);
                adsGroupDetector.gameObject.SetActive(true);

                // ad_offered đúng lúc NÚT HIỆN RA (docs), không phải lúc bấm.
                gameAdsService.NotifyRewardOffered(GameFlowAds.Victory);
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

        public void Setup(int levelCompleted, LevelDifficulty levelType)
        {
            _levelCompleted = levelCompleted;
            if (newFeatureBar != null)
                newFeatureBar.Initialize(_levelCompleted);
            
            switch (levelType)
            {
                case LevelDifficulty.Hard:
                    _coinMultiplier = GameFlowConfig.HardMultiplier;
                    return;
                case LevelDifficulty.SuperHard:
                    _coinMultiplier = GameFlowConfig.SuperHardMultiplier;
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
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnWatchAd);
            DisableButton();
            gameAdsService.TryShowReward(GameFlowAds.Victory, () =>
            {
                if (adsGroupDetector != null)
                {
                    float multiplier = adsGroupDetector.StopRunning();
                    var ad = (int)(_coin * _coinMultiplier * (multiplier - 1));
                    _gameCoinData.AddCoin(ad, true, addToCache: true,
                        source: GameFlowAnalytics.SourceRewardedAd);
                }

                ShowLoadingAndLoadNextLevel();
            }, null);
        }

        private void OnClickDefaultNext()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnNextLevel);
            DisableButton();

            if (adsGroupDetector != null)
                adsGroupDetector.StopRunning();

            gameAdsService.TryShowInter(GameFlowAds.WinLevel, ShowLoadingAndLoadNextLevel, ShowLoadingAndLoadNextLevel);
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
            _levelSession?.NextLevel();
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