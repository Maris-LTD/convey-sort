using System;
using System.Collections;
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
    [PopupPath("UI/Popups/NewWinPopup")]
    public class NewWinPopup : PopupBase
    {
        private const int AdsMultiplier = 2;

        [Serializable]
        private class WinFace
        {
            public GameObject root;
            public AnimationHelper animationHelper;
            public TMP_Text levelText;
            public TMP_Text defaultCoin;
            public TMP_Text adsCoin;
            public Button defaultNextButton;
            public Button adsNextButton;
            public LayoutGroup layoutGroup;
            public Animator perfectAnimator;
        }

        [SerializeField] private WinFace normalFace;
        [SerializeField] private WinFace hardFace;
        [SerializeField] private WinFace superHardFace;

        private readonly float _coin = GameConfigAdapter.WinCoin;
        private int _coinMultiplier = 1;
        private int _levelIndex;
        private WinFace _activeFace;
        private LoadingPopup _loadingPopup;

        [Inject] private readonly IGameAdsService gameAdsService;
        [Inject] private readonly ILevelFlowService levelFlowService;
        [Inject] private readonly IGameCoinData _gameCoinData;

        protected override void Awake()
        {
            base.Awake();

            BindFace(normalFace);
            BindFace(hardFace);
            BindFace(superHardFace);
        }

        private void BindFace(WinFace face)
        {
            if (face == null)
                return;

            if (face.adsNextButton != null)
                face.adsNextButton.onClick.AddListener(OnClickAdsNext);

            if (face.defaultNextButton != null)
                face.defaultNextButton.onClick.AddListener(OnClickDefaultNext);
        }

        public void Setup(int levelIndex, LevelType levelType)
        {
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

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            normalFace.root.SetActive(true);
            hardFace.root.SetActive(true);
            superHardFace.root.SetActive(true);
            
            if (_activeFace == null)
                _activeFace = normalFace;

            if (normalFace?.root != null)
                normalFace.root.SetActive(_activeFace == normalFace);
            if (hardFace?.root != null)
                hardFace.root.SetActive(_activeFace == hardFace);
            if (superHardFace?.root != null)
                superHardFace.root.SetActive(_activeFace == superHardFace);

            bool canShowReward = gameAdsService.CanShowReward(RewardPlacement.Victory);
            if (_activeFace.adsNextButton != null)
                _activeFace.adsNextButton.gameObject.SetActive(_levelIndex >= GameConfigAdapter.LevelTox2WinReward && canShowReward);

            if (_activeFace.levelText != null)
                _activeFace.levelText.text = $"Level {_levelIndex}";

            _activeFace.defaultCoin.text = $"+{_coin * _coinMultiplier}";
            _activeFace.adsCoin.text = $"<sprite=0>{_coin * _coinMultiplier * AdsMultiplier}";

            _activeFace.animationHelper?.StartAnimation();
            _activeFace.perfectAnimator?.Play("perfect");
            
            EnableButton();

            StartCoroutine(COForceUpdateCanvas());
        }

        private IEnumerator COForceUpdateCanvas()
        {
            yield return null;
            _activeFace.layoutGroup.enabled = false;
            yield return null;
            _activeFace.layoutGroup.enabled = true;
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.transform as RectTransform);
            
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            base.Refresh();
            EnableButton();
        }

        private void OnClickAdsNext()
        {
            DisableButton();
            gameAdsService.TryShowReward(RewardPlacement.Victory, () =>
            {
                var extra = (int)(_coin * _coinMultiplier * (AdsMultiplier - 1));
                _gameCoinData.AddCoin(extra, true, addToCache: true);
                ProceedAfterClaim();
            }, null);
        }

        private void OnClickDefaultNext()
        {
            DisableButton();
            gameAdsService.TryShowInter(InterPlacement.WinLevel, ProceedAfterClaim, ProceedAfterClaim);
        }

        private void ProceedAfterClaim()
        {
            if (AdsConfirmGate.ShouldShow(_levelIndex))
            {
                AdsConfirmGate.MarkShown();
                PopupManager.Instance.Get<AdsConfirmPopup>()
                    .Init(ShowLoadingAndLoadNextLevel, ShowMiniShopThenNextLevel);
                PopupManager.Instance.Hide<NewWinPopup>();
                PopupManager.Instance.Show<AdsConfirmPopup>();
                return;
            }

            ShowLoadingAndLoadNextLevel();
            EnableButton();
        }

        private void ShowMiniShopThenNextLevel()
        {
            var miniShop = PopupManager.Instance.Get<MiniShopPopup>();
            miniShop.SetOnClose(ShowLoadingAndLoadNextLevel);
            PopupManager.Instance.Show<MiniShopPopup>();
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
            PopupManager.Instance.Hide<NewWinPopup>();
            levelFlowService?.CheckNextLevel();
            _loadingPopup?.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }

        private void DisableButton()
        {
            SetInteractable(false);
        }

        private void EnableButton()
        {
            SetInteractable(true);
        }

        private void SetInteractable(bool value)
        {
            if (_activeFace == null)
                return;

            if (_activeFace.adsNextButton != null)
                _activeFace.adsNextButton.interactable = value;
            if (_activeFace.defaultNextButton != null)
                _activeFace.defaultNextButton.interactable = value;
        }
    }
}
