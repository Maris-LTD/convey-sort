using BallSort;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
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
        [SerializeField] private LoseReasonController loseReasonController;
        [SerializeField] private CanvasGroup allCanvasGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private RectTransform reasonContainer;
        [SerializeField] private LoseGameShop loseGameShop;

        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly BallSort.GameFlow.IGameNavigationService _gameNavigation;
        [Inject] private readonly BallSort.GameFlow.ILevelTrackerManager _levelTrackerManager;

        private Tween _hideTween;
        private Tween _sweepTween;
        private float _reasonWidth;
        private const float SweepDuration = 0.3f;

        private int continueCoinCost;

        protected override void Awake()
        {
            bgCanvasGroup.GetComponent<Image>().color = new Color(0, 0, 0, alphaPanel / 255f);
            Init();
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(OnCloseButtonClicked);
            }
            defaultContinueButton.onClick.AddListener(OnDefaultContinueButtonClicked);
            adsContinueButton.onClick.AddListener(OnAdsContinueButtonClicked);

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
            adsContinueButton.gameObject.SetActive(
                _gameAdsService.CanShowReward(RewardPlacement.PlayOnContinue));
        }

        public override void Refresh()
        {
            if (loseGameShop != null)
                loseGameShop.OnShown();
        }

        public void Init(List<string> reasons)
        {
            loseReasonController.Init(reasons);
            _sweepTween?.Kill();
            reasonContainer.anchoredPosition = Vector2.zero;
            _reasonWidth = reasonContainer.GetChild(0).GetComponent<RectTransform>().rect.width;
            continueCoinCost = GameConfigAdapter.CoinContinue;
            UpdateTitle();
        }
        
        private void OnCloseButtonClicked()
        {
            if (loseReasonController.MoveToNextReason())
            {
                AnimateSweep();
                UpdateTitle();
            }
            else
            {
                OpenConfirmFailPopup();
            }
        }

        private void AnimateSweep()
        {
            int index = loseReasonController.GetCurrentReasonIndex();
            float targetX = -index * _reasonWidth;
            _sweepTween?.Kill();
            _sweepTween = reasonContainer.DOAnchorPosX(targetX, SweepDuration);
        }

        private void UpdateTitle()
        {
            if (titleText != null)
                titleText.text = loseReasonController.GetCurrentReasonName();
        }

        private void OpenConfirmFailPopup()
        {
            var confirmFailPopup = PopupManager.Instance.Get<ConfirmFailPopup>();
            if (confirmFailPopup != null)
            {
                var resourceIds = new List<string> { "heart" };
                var quantities = new Dictionary<string, int> { { "heart", 1 } };
                confirmFailPopup.Init(resourceIds, quantities, OnConfirmFailPopup);
            }

            PopupManager.Instance.Show<ConfirmFailPopup>();
        }

        private void OnConfirmFailPopup()
        {
            PopupManager.Instance.Hide<LosePopup>();
            PopupManager.Instance.Hide<ConfirmFailPopup>();

            var quitPopup = PopupManager.Instance.Get<QuitPopup>();
            if (quitPopup != null)
            {
                quitPopup.Init(
                    _gameNavigation.QuitToHome,
                    _gameNavigation.RetryLevel,
                    UserData.Level,
                    LevelLoader.Load(UserData.Level).levelType,
                    _levelTrackerManager
                );
            }

            PopupManager.Instance.Show<QuitPopup>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _hideTween?.Kill();
            _hideTween = allCanvasGroup.DOFade(0, 0.3f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _hideTween?.Kill();
            _hideTween = allCanvasGroup.DOFade(1, 0.3f);
        }

        private void OnDefaultContinueButtonClicked()
        {
            if (!_gameCoinData.SpendCoin(continueCoinCost))
            {
                PopupManager.Instance.Show<MiniShopPopup>();
                return;
            }

            ContinueAndHide(false);
        }

        private void OnAdsContinueButtonClicked()
        {
            _gameAdsService.TryShowReward(
                RewardPlacement.PlayOnContinue,
                () => ContinueAndHide(true),
                null);
        }

        private void ContinueAndHide(bool reward)
        {
            _onHideComplete = () => GameplayEventBus.Publish<ContinueGameEvent>(new()
            {
                isReward = reward
            });
            HideAndInvokeCallback();
        }
    }
}