using System;
using UnityEngine;
using UnityEngine.UI;
using BallSort;
using BallSort.Adapter;
using BallSort.AnimationSequencer;
using BallSort.GameData;
using BallSort.GameFlow;
using Electron.Eject;
using TMPro;

namespace MNV
{
    [PopupPath("UI/Popups/QuitPopup")]
    public class QuitPopup : PopupBase
    {
        [SerializeField] private Button homeButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private AnimationHelper animationHelper;
        [SerializeField] private LoseGameShop loseGameShop;

        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text levelTypeText;
        [SerializeField] private TMP_Text coinText;
        [SerializeField] private TMP_Text tagText;
        
        private Action _onHome;
        private Action _onRetry;

        private int _levelIndex;
        
        private LoadingPopup _loadingPopup;
        private ILevelTrackerManager  _levelTrackerManager;

        [Inject] private readonly IGameAdsService gameAdsService;
        [Inject] private readonly IGameAudio _gameAudio;
        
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
            _levelTrackerManager.OnLevelFailed(_levelIndex, LevelLoader.LoadLevelType(_levelIndex));
            _gameAudio.Play(SfxId.Lose);
            loseGameShop?.OnShown();
        }

        public void Init(Action onHome, Action onRetry, int levelIndex, LevelType levelType, ILevelTrackerManager levelTrackerManager)
        {
            _onHome = onHome;
            _onRetry = onRetry;
            _levelTrackerManager = levelTrackerManager;
            _levelIndex = levelIndex;
            
            levelText.text = $"Level {_levelIndex}";
            levelTypeText.gameObject.SetActive(levelType != LevelType.Normal);

            if (levelType == LevelType.Hard)
            {
                levelTypeText.text = "Hard";
                tagText.text = "x3";
                coinText.text = $"+{GameConfigAdapter.WinCoin * 3}";
            }
            else if (levelType == LevelType.SuperHard)
            {
                levelTypeText.text = "Super Hard";
                tagText.text = "x5";
                coinText.text = $"+{GameConfigAdapter.WinCoin * 5}";
            }
            else
            {
                tagText.transform.parent.gameObject.SetActive(false);
                coinText.text = $"+{GameConfigAdapter.WinCoin}";
            }
        }
        
        public void OnDestroy()
        {
            _onHome = null;
            _onRetry = null;
        }

        private void OnHomeButtonClicked()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnQuit);
            gameAdsService.TryShowInter(InterPlacement.QuitLevel, ShowHomeLoading, ShowHomeLoading);
        }

        private void ShowHomeLoading()
        {
            ShowLoadingWithCallback(() =>
            {
                _onHome?.Invoke();
            });
        }

        private void OnRetryButtonClicked()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnRetry);
            if (UserData.Data.life <= 0)
            {
                PopupManager.Instance.Show<MoreLivesPopup>()
                    .SetOnClose(ExecuteRetryAfterPurchase);
                return;
            }

            ExecuteRetryAfterPurchase();
        }

        private void ExecuteRetryAfterPurchase()
        {
            gameAdsService.TryShowInter(InterPlacement.TryLevelAgain, ShowRetryLoading, ShowRetryLoading);
        }

        private void ShowRetryLoading()
        {
            ShowLoadingWithCallback(ExecuteRetry);
        }

        private void ExecuteRetry()
        {
            _onRetry?.Invoke();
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