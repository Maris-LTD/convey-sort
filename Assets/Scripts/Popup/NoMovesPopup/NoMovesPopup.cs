using System.Collections.Generic;
using BallSort;
using BallSort.Adapter;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Electron.Eject;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/NoMovesPopup")]
    public class NoMovesPopup : PopupBase
    {
        [SerializeField] private RectTransform title;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button giveUpButton;

        [Header("Title Anim")]
        [SerializeField] private Vector2 titleStartPosition = Vector2.zero;
        [SerializeField] private float titleAppearDuration = 0.3f;
        [SerializeField] private Ease titleAppearEase = Ease.OutBack;
        [SerializeField] private float titleHoldDuration = 0.15f;
        [SerializeField] private float titleMoveDuration = 0.4f;
        [SerializeField] private Ease titleMoveEase = Ease.OutQuad;
        [SerializeField] private float titleMoveMinScale = 0.8f;

        [Header("Background Anim")]
        [SerializeField] private float bgFadeDuration = 0.25f;
        [SerializeField] private float bgFadeDelay = 0.05f;

        [Header("Button Anim")]
        [SerializeField] private float buttonScaleDuration = 0.25f;
        [SerializeField] private Ease buttonScaleEase = Ease.OutBack;
        [SerializeField] private float buttonStartDelay = 0.1f;
        [SerializeField] private float buttonStagger = 0.1f;

        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;

        private int _continueCoinCost;
        private List<string> _reasons;

        private Vector2 _titleEndPosition;
        private Sequence _showSequence;

        protected override void Awake()
        {
            base.Awake();
            _titleEndPosition = title.anchoredPosition;
            continueButton.onClick.AddListener(OnContinueClicked);
            giveUpButton.onClick.AddListener(OnGiveUpClicked);
        }

        public void Init(List<string> reasons)
        {
            _reasons = reasons;
            _continueCoinCost = GameConfigAdapter.CoinContinue;
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();
            PlayShowAnimation();
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;
            _showSequence?.Kill();
            gameObject.SetActive(false);

            if (_invokeCallbackOnHide)
            {
                _onHideComplete?.Invoke();
                _invokeCallbackOnHide = false;
            }
            _onHideComplete = null;
        }

        private void PlayShowAnimation()
        {
            _showSequence?.Kill();

            bgCanvasGroup.alpha = 0f;
            title.anchoredPosition = titleStartPosition;
            title.localScale = Vector3.zero;
            continueButton.transform.localScale = Vector3.zero;
            giveUpButton.transform.localScale = Vector3.zero;

            float moveStart = titleAppearDuration + titleHoldDuration;
            float halfMove = titleMoveDuration * 0.5f;
            float buttonStart = moveStart + buttonStartDelay;

            _gameAudio.Play(SfxId.FailLevel);
            _haptic.Play(HapticType.Failure);
            
            _showSequence = DOTween.Sequence();

            _showSequence.Insert(0f,
                title.DOScale(1f, titleAppearDuration).SetEase(titleAppearEase));

            _showSequence.Insert(moveStart,
                title.DOAnchorPos(_titleEndPosition, titleMoveDuration).SetEase(titleMoveEase));
            _showSequence.Insert(moveStart,
                title.DOScale(titleMoveMinScale, halfMove).SetEase(Ease.InQuad));
            _showSequence.Insert(moveStart + halfMove,
                title.DOScale(1f, halfMove).SetEase(Ease.OutQuad));

            _showSequence.Insert(moveStart + bgFadeDelay,
                bgCanvasGroup.DOFade(1f, bgFadeDuration));

            _showSequence.Insert(buttonStart,
                continueButton.transform.DOScale(1f, buttonScaleDuration).SetEase(buttonScaleEase));
            _showSequence.Insert(buttonStart + buttonStagger,
                giveUpButton.transform.DOScale(1f, buttonScaleDuration).SetEase(buttonScaleEase));

            _showSequence.OnComplete(() =>
                _gameAdsService.TryShowInter(InterPlacement.LoseLevel, null, null));
        }

        [Button("Preview Show Animation")]
        private void PreviewShowAnimation()
        {
            _titleEndPosition = title.anchoredPosition;
            PlayShowAnimation();
        }

        private void OnContinueClicked()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnContinue);
            if (!_gameCoinData.SpendCoin(_continueCoinCost))
            {
                PopupManager.Instance.Show<MiniShopPopup>();
                return;
            }

            BallSort.Analytics.GameEconomyAnalytics.Spend(
                VCGames.LiveOps.Analytics.Game.ResourceType.Coin, _continueCoinCost,
                VCGames.LiveOps.Analytics.Game.Sink.Revive);
            // [Amore] hệ log thứ 2, độc lập: CoinTransaction (amount ÂM khi tiêu).
            BallSort.Analytics.Amore.AmoreLogger.Coin(-_continueCoinCost, BallSort.Analytics.Amore.AmoreLogger.CoinSource.Revive);

            _onHideComplete = () => GameplayEventBus.Publish<ContinueGameEvent>(new()
            {
                isReward = false
            });
            HideAndInvokeCallback();
        }

        private void OnGiveUpClicked()
        {
            PopupManager.Instance.Get<LosePopup>()?.Init();
            PopupManager.Instance.Show<LosePopup>();
            Hide();
        }

        private void OnDestroy()
        {
            _showSequence?.Kill();
        }
    }
}
