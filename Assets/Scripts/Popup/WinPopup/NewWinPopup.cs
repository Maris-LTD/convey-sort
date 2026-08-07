using System;
using System.Collections;
using System.Collections.Generic;
using BallSort;
using MNV.Monetization;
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
        [SerializeField] private OfferCatalogConfig offerCatalog;
        [SerializeField] private string removeAdsOfferId = "remove_ads";

        private readonly float _coin = GameConfigAdapter.WinCoin;
        private int _coinMultiplier = 1;
        private int _levelIndex;
        private WinFace _activeFace;
        private LoadingPopup _loadingPopup;

        [Inject] private readonly IGameAdsService gameAdsService;
        [Inject] private readonly ILevelFlowService levelFlowService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IOfferService _offerService;
        [Inject] private readonly IOfferPopupRouter _offerRouter;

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
            bool adsButtonVisible = _levelIndex >= GameConfigAdapter.LevelTox2WinReward && canShowReward;
            if (_activeFace.adsNextButton != null)
                _activeFace.adsNextButton.gameObject.SetActive(adsButtonVisible);

            // ad_offered đúng lúc NÚT HIỆN RA (docs). Show() có guard IsShowing nên chạy 1 lần/1 lần mở.
            // Điều kiện hiện nút gồm cả gate level, không chỉ CanShowReward.
            if (adsButtonVisible)
                gameAdsService.NotifyRewardOffered(RewardPlacement.Victory);

            if (_activeFace.levelText != null)
                _activeFace.levelText.text = $"Level {_levelIndex}";

            // Slider magic streak phải xét theo level VỪA CHƠI (_levelIndex), không theo
            // UserData.level (đã ++ trước khi win popup hiện) -> tránh rò slider sang màn
            // win của level ngay dưới mốc trigger (vd hiện ở "Level 19").
            GetComponentInChildren<BallSort.MagicStreak.MagicStreakEndLevel>(true)?.Setup(_levelIndex);

            _activeFace.defaultCoin.text = $"+{_coin * _coinMultiplier}";
            _activeFace.adsCoin.text = $"<sprite=0>{_coin * _coinMultiplier * AdsMultiplier}";

            _activeFace.animationHelper?.StartAnimation();
            _activeFace.perfectAnimator?.Play("perfect");
            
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
        }

        private void OnClickAdsNext()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnWatchAd);
            gameAdsService.TryShowReward(RewardPlacement.Victory, () =>
            {
                var extra = (int)(_coin * _coinMultiplier * (AdsMultiplier - 1));
                _gameCoinData.AddCoin(extra, true, addToCache: true);
                BallSort.Analytics.GameEconomyAnalytics.Earn(
                    VCGames.LiveOps.Analytics.Game.ResourceType.Coin, extra,
                    VCGames.LiveOps.Analytics.Game.Source.RewardedAd);
                ProceedAfterClaim();
            }, null);
        }

        private void OnClickDefaultNext()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnNextLevel);
            gameAdsService.TryShowInter(InterPlacement.WinLevel, ProceedAfterClaim, ProceedAfterClaim);
        }

        private void ProceedAfterClaim()
        {
            if (AdsConfirmGate.ShouldShow(_levelIndex))
            {
                AdsConfirmGate.MarkShown();
                PopupManager.Instance.Get<AdsConfirmPopup>()
                    .Init(ShowLoadingAndLoadNextLevel, ShowRemoveAdsOfferThenNextLevel);
                PopupManager.Instance.Hide<NewWinPopup>();
                PopupManager.Instance.Show<AdsConfirmPopup>();
                return;
            }

            ShowLoadingAndLoadNextLevel();
        }

        /// <summary>
        /// "Check offer" của AdsConfirmPopup → mở RemoveAdsOffer popup, đóng xong mới
        /// load level tiếp. Present thẳng qua router, không qua OfferService.Show() vì
        /// cái đó chặn ở ShowRule.levelUnlock (25) trong khi AdsConfirmGate mở từ 15.
        /// </summary>
        private void ShowRemoveAdsOfferThenNextLevel()
        {
            IapOfferConfig offer = FindOffer(removeAdsOfferId);
            IOfferPopup popup = null;

            if (offer != null && _offerRouter != null)
            {
                popup = _offerRouter.Present(offer.PopupKind, p =>
                {
                    p.Setup(offer);

                    void OnPurchased(string productId) => _offerService?.NotifyChanged();

                    void OnClosed()
                    {
                        p.OnClosed -= OnClosed;
                        p.ProductPurchased -= OnPurchased;
                        ShowLoadingAndLoadNextLevel();
                    }

                    p.ProductPurchased += OnPurchased;
                    p.OnClosed += OnClosed;
                });
            }
            
            if (popup == null)
            {
                Debug.LogWarning($"[NewWinPopup] Không present được offer '{removeAdsOfferId}' " +
                                 "(offerCatalog chưa wire hoặc offerId sai) → load level tiếp.");
                ShowLoadingAndLoadNextLevel();
            }
        }

        private IapOfferConfig FindOffer(string offerId)
        {
            if (offerCatalog == null || string.IsNullOrEmpty(offerId))
                return null;

            IReadOnlyList<IapOfferConfig> offers = offerCatalog.Offers;
            for (int i = 0; i < offers.Count; i++)
            {
                if (offers[i] != null && offers[i].OfferId == offerId)
                    return offers[i];
            }

            return null;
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
    }
}
