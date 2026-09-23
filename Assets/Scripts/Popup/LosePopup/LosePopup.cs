using BallSort;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using BallSort.Adapter;
using BallSort.GameData;
using BallSort.Gameplay.Events;

namespace MNV
{
    [PopupPath("UI/Popups/LosePopup")]
    public class LosePopup : PopupBase, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button defaultContinueButton;
        [SerializeField] private Button adsContinueButton;
        [SerializeField] private Button monoContinueButton;
        [SerializeField] private HoldOnController holdOnController;
        [SerializeField] private CanvasGroup allCanvasGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private LoseGameShop loseGameShop;

        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly BallSort.GameFlow.IGameNavigationService _gameNavigation;
        [Inject] private readonly BallSort.GameFlow.ILevelTrackerManager _levelTrackerManager;

        private Tween _hideTween;
        private Tween _sweepTween;
        private bool _isFadingByBackground;
        private float _reasonWidth;
        private const float SweepDuration = 0.3f;

        private int continueCoinCost;

        protected override void Awake()
        {
            bgCanvasGroup.GetComponent<Image>().color = new Color(0, 0, 0, alphaPanel / 255f);
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(OnCloseButtonClicked);
            }
            defaultContinueButton.onClick.AddListener(OnDefaultContinueButtonClicked);
            adsContinueButton.onClick.AddListener(OnAdsContinueButtonClicked);
            monoContinueButton.onClick.AddListener(OnDefaultContinueButtonClicked);
            
            if (loseGameShop != null)
                loseGameShop.OnRevivePurchased += OnRevivePurchased;
        }

        private void OnDestroy()
        {
            if (loseGameShop != null)
                loseGameShop.OnRevivePurchased -= OnRevivePurchased;
        }

        private void OnRevivePurchased()
        {
            ContinueAndHide(false);
        }

        private void OnEnable()
        {
            // Nếu popup bị ẩn/mất focus lúc đang giữ tay, OnPointerUp không bao giờ tới -> alpha kẹt ở 0.
            _hideTween?.Kill();
            _isFadingByBackground = false;
            allCanvasGroup.alpha = 1f;

            var canShowReward = _gameAdsService.CanShowReward(RewardPlacement.PlayOnContinue);
            adsContinueButton.gameObject.SetActive(canShowReward);
            defaultContinueButton.gameObject.SetActive(canShowReward);
            
            monoContinueButton.gameObject.SetActive(!canShowReward);

            // ad_offered đúng lúc NÚT HIỆN RA (docs), không phải lúc bấm.
            if (canShowReward)
                _gameAdsService.NotifyRewardOffered(RewardPlacement.PlayOnContinue);
        }

        public override void Refresh()
        {
            if (loseGameShop != null)
                loseGameShop.OnShown();

            if (holdOnController.gameObject.activeSelf)
            {
                holdOnController.OnShowNextResource();
            }
        }

        public void Init()
        {
            holdOnController.Init();
            _sweepTween?.Kill();
            var rt = holdOnController.GetComponent<RectTransform>();
            rt.anchoredPosition = Vector2.zero;
            _reasonWidth = rt.GetChild(0).GetComponent<RectTransform>().rect.width;
            continueCoinCost = GameConfigAdapter.CoinContinue;
        }
        
        private void OnCloseButtonClicked()
        {
            // Awake ở đây tự wire closeButtons (không gọi base.Awake) nên hook btn_close chung ở
            // PopupBase không chạy cho popup này -> phải log tay.
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnClose);

            if (holdOnController.MoveToNextResource())
            {
                AnimateSweep();
                holdOnController.OnShowNextResource();
            }
            else
            {
                OpenQuitPopup();
            }
        }

        private void AnimateSweep()
        {
            int index = holdOnController.GetCurrentResourceIndex();
            float targetX = -index * _reasonWidth;
            _sweepTween?.Kill();
            _sweepTween = holdOnController.GetComponent<RectTransform>().DOAnchorPosX(targetX, SweepDuration).OnComplete(holdOnController.OnShowNextResource);
        }

        private void OpenQuitPopup()
        {
            PopupManager.Instance.Hide<LosePopup>();

            var quitPopup = PopupManager.Instance.Get<QuitPopup>();
            if (quitPopup != null)
            {
                quitPopup.Init(
                    _gameNavigation.QuitToHome,
                    _gameNavigation.RetryLevel,
                    UserData.Level,
                    LevelLoader.LoadLevelType(UserData.Level),
                    _levelTrackerManager
                );
            }

            PopupManager.Instance.Show<QuitPopup>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Script nằm ở root nên nhận cả event bubble từ mọi graphic con -> phải chặn lại,
            // chỉ fade khi bấm đúng lớp background mờ (bgCanvasGroup).
            if (eventData.pointerCurrentRaycast.gameObject != bgCanvasGroup.gameObject)
                return;

            _isFadingByBackground = true;
            _hideTween?.Kill();
            _hideTween = allCanvasGroup.DOFade(0, 0.3f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isFadingByBackground)
                return;

            _isFadingByBackground = false;
            _hideTween?.Kill();
            _hideTween = allCanvasGroup.DOFade(1, 0.3f);
        }

        private void OnDefaultContinueButtonClicked()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnContinue);
            if (!_gameCoinData.SpendCoin(continueCoinCost, VCGames.LiveOps.Analytics.Game.Sink.Revive))
            {
                PopupManager.Instance.Show<MiniShopPopup>();
                return;
            }

            ContinueAndHide(false);
        }

        private void OnAdsContinueButtonClicked()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnWatchAd);
            _gameAdsService.TryShowReward(
                RewardPlacement.PlayOnContinue,
                () => ContinueAndHide(true),
                null);
        }

        private void ContinueAndHide(bool reward)
        {
            _onHideComplete = () => GameEventBus.Publish<ContinueGameEvent>(new()
            {
                isReward = reward
            });
            HideAndInvokeCallback();
        }
    }
}