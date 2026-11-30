using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/LosePopup")]
    public class LosePopup : PopupBase, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button defaultContinueButton;
        [SerializeField] private Button adsContinueButton;
        [SerializeField] private Button monoContinueButton;
        [SerializeField] private TMP_Text monoContinueCoinText;
        [SerializeField] private HoldOnController holdOnController;
        [SerializeField] private CanvasGroup allCanvasGroup;
        [SerializeField] private TMP_Text titleText;

        [Inject] private readonly IGameAds _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly ILevelSession _levelSession;
        [Inject] private readonly IShopEntry _shopEntry;

        private ILoseOfferContent _loseOffer;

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
        }

        private ILoseOfferContent LoseOffer
        {
            get
            {
                if (_loseOffer == null)
                {
                    _loseOffer = GetComponentInChildren<ILoseOfferContent>(true);
                    if (_loseOffer != null)
                        _loseOffer.OnRevivePurchased += OnRevivePurchased;
                }

                return _loseOffer;
            }
        }

        private void OnDestroy()
        {
            if (_loseOffer != null)
                _loseOffer.OnRevivePurchased -= OnRevivePurchased;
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

            var canShowReward = _gameAdsService.CanShowReward(GameFlowAds.PlayOnContinue);
            adsContinueButton.gameObject.SetActive(canShowReward);
            defaultContinueButton.gameObject.SetActive(canShowReward);
            
            monoContinueButton.gameObject.SetActive(!canShowReward);
            RefreshMonoContinueCoinText();

            // ad_offered đúng lúc NÚT HIỆN RA (docs), không phải lúc bấm.
            if (canShowReward)
                _gameAdsService.NotifyRewardOffered(GameFlowAds.PlayOnContinue);
        }

        public override void Refresh()
        {
            LoseOffer?.OnShown();

            if (holdOnController.gameObject.activeSelf)
            {
                holdOnController.OnShowNextResource();
            }
        }

        private void RefreshMonoContinueCoinText()
        {
            if (monoContinueCoinText == null)
                return;

            if (continueCoinCost <= 0)
                continueCoinCost = GameFlowConfig.CoinContinue;

            monoContinueCoinText.text = continueCoinCost.ToString();
        }

        public void Init()
        {
            holdOnController.Init();
            _sweepTween?.Kill();
            var rt = holdOnController.GetComponent<RectTransform>();
            rt.anchoredPosition = Vector2.zero;
            _reasonWidth = rt.GetChild(0).GetComponent<RectTransform>().rect.width;
            continueCoinCost = GameFlowConfig.CoinContinue;
            RefreshMonoContinueCoinText();
        }
        
        private void OnCloseButtonClicked()
        {
            // Awake ở đây tự wire closeButtons (không gọi base.Awake) nên hook btn_close chung ở
            // PopupBase không chạy cho popup này -> phải log tay.
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnClose);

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
            void ProceedToQuit()
            {
                if (PopupManager.Instance != null)
                {
                    PopupManager.Instance.Hide<LosePopup>();

                    var quitPopup = PopupManager.Instance.Get<QuitPopup>();
                    if (quitPopup != null)
                    {
                        int level = _gameUserData != null ? _gameUserData.Level : 0;
                        quitPopup.Init(
                            _levelSession != null ? _levelSession.QuitToHome : null,
                            _levelSession != null ? _levelSession.RetryLevel : null,
                            level,
                            _levelSession != null ? _levelSession.GetDifficulty(level) : LevelDifficulty.Normal
                        );
                    }

                    PopupManager.Instance.Show<QuitPopup>();
                }
            }

            Action onProceed = ProceedToQuit;
            if (_gameAdsService != null)
            {
                _gameAdsService.TryShowInter(GameFlowAds.LoseLevel, onProceed, onProceed);
            }
            else
            {
                onProceed();
            }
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
            GameFlowAnalytics.Click(GameFlowAnalytics.BtnContinue);
            if (!_gameCoinData.SpendCoin(continueCoinCost, GameFlowAnalytics.SinkRevive))
            {
                _shopEntry?.ShowCoinShop();
                return;
            }

            ContinueAndHide(false);
        }

        private void OnAdsContinueButtonClicked()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnWatchAd);
            _gameAdsService.TryShowReward(
                GameFlowAds.PlayOnContinue,
                () => ContinueAndHide(true),
                null);
        }

        private void ContinueAndHide(bool reward)
        {
            _onHideComplete = () => _levelSession.ContinueLevel(reward);
            HideAndInvokeCallback();
        }
    }
}