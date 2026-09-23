using System;
using Games.Core.Services;
using Games.Core.Ui;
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
        [Serializable]
        private class QuitFace
        {
            public GameObject root;
            public AnimationHelper animationHelper;
            public TMP_Text levelText;
            public TMP_Text coinText;
            public Button homeButton;
            public Button retryButton;
        }

        [SerializeField] private QuitFace normalFace;
        [SerializeField] private QuitFace hardFace;
        [SerializeField] private QuitFace superHardFace;
        [SerializeField] private LoseGameShop loseGameShop;

        private Action _onHome;
        private Action _onRetry;

        private int _levelIndex;
        private int _coinMultiplier = 1;
        private QuitFace _activeFace;

        private LoadingPopup _loadingPopup;
        private ILevelTrackerManager _levelTrackerManager;

        [Inject] private readonly IGameAdsService gameAdsService;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;

        protected override void Awake()
        {
            base.Awake();

            BindFace(normalFace);
            BindFace(hardFace);
            BindFace(superHardFace);
        }

        private void BindFace(QuitFace face)
        {
            if (face == null)
                return;

            if (face.homeButton != null)
                face.homeButton.onClick.AddListener(OnHomeButtonClicked);

            if (face.retryButton != null)
                face.retryButton.onClick.AddListener(OnRetryButtonClicked);
        }

        public override void Refresh()
        {
            base.Refresh();

            ApplyActiveFace();

            _activeFace?.animationHelper?.StartAnimation();
            _levelTrackerManager.OnLevelFailed(_levelIndex, LevelLoader.LoadLevelType(_levelIndex));
            _gameAudio.Play(SfxId.Lose);
            _haptic.Play(HapticType.LightImpact);
            loseGameShop?.OnShown();
        }

        public void Init(Action onHome, Action onRetry, int levelIndex, LevelType levelType, ILevelTrackerManager levelTrackerManager)
        {
            _onHome = onHome;
            _onRetry = onRetry;
            _levelTrackerManager = levelTrackerManager;
            _levelIndex = levelIndex;

            switch (levelType)
            {
                case LevelType.Hard:
                    _coinMultiplier = GameConfigAdapter.HardMultiplier;
                    _activeFace = hardFace;
                    break;
                case LevelType.SuperHard:
                    _coinMultiplier = GameConfigAdapter.SuperHardMultiplier;
                    _activeFace = superHardFace;
                    break;
                default:
                    _coinMultiplier = 1;
                    _activeFace = normalFace;
                    break;
            }
        }

        private void ApplyActiveFace()
        {
            if (_activeFace == null)
                _activeFace = normalFace;

            if (normalFace?.root != null)
                normalFace.root.SetActive(_activeFace == normalFace);
            if (hardFace?.root != null)
                hardFace.root.SetActive(_activeFace == hardFace);
            if (superHardFace?.root != null)
                superHardFace.root.SetActive(_activeFace == superHardFace);

            if (_activeFace == null)
                return;

            if (_activeFace.levelText != null)
                _activeFace.levelText.text = $"Level {_levelIndex}";

            if (_activeFace.coinText != null)
                _activeFace.coinText.text = $"+{GameConfigAdapter.WinCoin * _coinMultiplier}";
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
