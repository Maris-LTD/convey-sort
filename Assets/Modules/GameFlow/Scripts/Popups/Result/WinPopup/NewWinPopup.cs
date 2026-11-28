using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Electron.Eject;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/NewWinPopup")]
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
            public NewFeatureBar newFeatureBar;
            public GameObject adsHintObject;
        }

        [SerializeField] private WinFace normalFace;
        [SerializeField] private WinFace hardFace;
        [SerializeField] private WinFace superHardFace;
        [SerializeField] private string removeAdsOfferId = "remove_ads";

        private readonly float _coin = GameFlowConfig.WinCoin;
        private int _coinMultiplier = 1;
        private int _levelIndex;
        private WinFace _activeFace;
        private LoadingPopup _loadingPopup;
        private Sequence _showSequence;
        private readonly List<ILevelResultContent> _levelResultContents = new();

        [Inject] private readonly IGameAds gameAdsService;
        [Inject] private readonly ILevelSession _levelSession;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IRemoveAdsGate _removeAdsGate;
        [Inject] private readonly IGameHaptic _haptic;

        protected override void Awake()
        {
            base.Awake();
            BindFace(normalFace);
            BindFace(hardFace);
            BindFace(superHardFace);
        }

        private void BindFace(WinFace face)
        {
            if (face == null) return;
            if (face.adsNextButton != null) face.adsNextButton.onClick.AddListener(OnClickAdsNext);
            if (face.defaultNextButton != null) face.defaultNextButton.onClick.AddListener(OnClickDefaultNext);
        }

        public void Setup(int levelIndex, LevelDifficulty levelType)
        {
            _levelIndex = levelIndex;

            switch (levelType)
            {
                case LevelDifficulty.Hard:
                    _coinMultiplier = GameFlowConfig.HardMultiplier;
                    _activeFace = hardFace;
                    break;
                case LevelDifficulty.SuperHard:
                    _coinMultiplier = GameFlowConfig.SuperHardMultiplier;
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

            if (_activeFace == null)
                _activeFace = normalFace;

            if (normalFace?.root != null)
                normalFace.root.SetActive(false);
            if (hardFace?.root != null)
                hardFace.root.SetActive(false);
            if (superHardFace?.root != null)
                superHardFace.root.SetActive(false);
            if (_activeFace.root != null)
                _activeFace.root.SetActive(true);

            bool canShowReward = gameAdsService.CanShowReward(GameFlowAds.Victory);
            bool adsButtonVisible = _levelIndex >= GameFlowConfig.LevelTox2WinReward && canShowReward;
            if (_activeFace.adsNextButton != null)
                _activeFace.adsNextButton.gameObject.SetActive(adsButtonVisible);
            if (_activeFace.adsHintObject != null)
                _activeFace.adsHintObject.SetActive(adsButtonVisible);

            // ad_offered đúng lúc NÚT HIỆN RA (docs). Show() có guard IsShowing nên chạy 1 lần/1 lần mở.
            // Điều kiện hiện nút gồm cả gate level, không chỉ CanShowReward.
            if (adsButtonVisible)
                gameAdsService.NotifyRewardOffered(GameFlowAds.Victory);

            if (_activeFace.levelText != null)
                _activeFace.levelText.text = $"Level {_levelIndex}";

            if (_activeFace.newFeatureBar != null)
            {
                _activeFace.newFeatureBar.Initialize(_levelIndex);
                if (_activeFace.newFeatureBar.gameObject.activeSelf)
                    _activeFace.newFeatureBar.StartManually();
            }

            // Slider magic streak phải xét theo level VỪA CHƠI (_levelIndex), không theo
            // UserData.level (đã ++ trước khi win popup hiện) -> tránh rò slider sang màn
            // win của level ngay dưới mốc trigger (vd hiện ở "Level 19").
            GetComponentsInChildren(true, _levelResultContents);
            for (int i = 0; i < _levelResultContents.Count; i++)
                _levelResultContents[i].Setup(_levelIndex);

            _activeFace.defaultCoin.text = $"+ {_coin * _coinMultiplier}";
            _activeFace.adsCoin.text = "CONTINUE  x2";

            if (_activeFace.animationHelper != null)
                _activeFace.animationHelper.StartAnimation();

            RectTransform faceRect = (RectTransform)_activeFace.root.transform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(faceRect);
            LayoutRebuilder.ForceRebuildLayoutImmediate(faceRect);

            PlayShowScaleSequence(faceRect);

            _haptic.Play(HapticType.LightImpact);
        }

        private void PlayShowScaleSequence(Transform root)
        {
            _showSequence?.Kill();
            _showSequence = DOTween.Sequence();
            float delay = 0f;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.gameObject.activeSelf || child.name == "Spacer")
                    continue;
                child.localScale = Vector3.zero;
                _showSequence.Insert(delay, child.DOScale(Vector3.one, 0.28f).SetEase(Ease.OutBack));
                delay += 0.06f;
            }
        }

        public override void Hide()
        {
            if (!IsShowing) return;
            _showSequence?.Kill();
            IsShowing = false;
            gameObject.SetActive(false);
        }

        private void OnDestroy() => _showSequence?.Kill();

        private void OnClickAdsNext()
        {
            GameFlowAnalytics.Click(GameFlowAnalytics.BtnWatchAd);
            gameAdsService.TryShowReward(GameFlowAds.Victory, () =>
            {
                var extra = (int)(_coin * _coinMultiplier * (AdsMultiplier - 1));
                _gameCoinData.AddCoin(extra, true, addToCache: true,
                    source: GameFlowAnalytics.SourceRewardedAd);
                ProceedAfterClaim();
            }, null);
        }

        private void OnClickDefaultNext()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnNextLevel);
            gameAdsService.TryShowInter(GameFlowAds.WinLevel, ProceedAfterClaim, ProceedAfterClaim);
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
        /// load level tiếp.
        /// </summary>
        private void ShowRemoveAdsOfferThenNextLevel()
        {
            if (_removeAdsGate == null || !_removeAdsGate.TryPresent(removeAdsOfferId, ShowLoadingAndLoadNextLevel))
            {
                Debug.LogWarning($"[NewWinPopup] Không present được offer '{removeAdsOfferId}' " +
                                 "(offerCatalog chưa wire hoặc offerId sai) → load level tiếp.");
                ShowLoadingAndLoadNextLevel();
            }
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
            _levelSession?.NextLevel();
            _loadingPopup?.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }
    }
}
