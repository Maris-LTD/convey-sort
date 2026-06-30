using System;
using BallSort;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;

namespace MNV
{
    [PopupPath("UI/Popups/LosePopup")]
    public class LosePopup : PopupBase, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button defaultContinueButton;
        [SerializeField] private Button adsContinueButton;
        [SerializeField] private LoseReasonController loseReasonController;
        [SerializeField] private Button holdButton;
        [SerializeField] private CanvasGroup allCanvasGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private RectTransform reasonContainer;

        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;

        private Tween _hideTween;
        private Tween _sweepTween;
        private float _reasonWidth;
        private const float SweepDuration = 0.3f;

        private Action _onHideComplete;

        private int continueCoinCost;
        private bool _isUsingReward;
        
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
        }

        private void OnEnable()
        {
            adsContinueButton.gameObject.SetActive(
                _gameAdsService.CanShowReward(RewardPlacement.PlayOnContinue));
        }

        public void Init(List<string> reasons)
        {
            loseReasonController.Init(reasons);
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
            var inGameManager = FindFirstObjectByType<BallSort.GameFlow.InGameManager>();

            var confirmFailPopup = PopupManager.Instance.Get<ConfirmFailPopup>();
            if (confirmFailPopup != null)
            {
                var resourceIds = new List<string> { "heart" };
                var quantities = new Dictionary<string, int> { { "heart", 1 } };
                confirmFailPopup.Init(resourceIds, quantities, () => OnConfirmFailPopup(inGameManager));
            }

            PopupManager.Instance.Show<ConfirmFailPopup>();
        }

        private void OnConfirmFailPopup(BallSort.GameFlow.InGameManager inGameManager)
        {
            PopupManager.Instance.Hide<LosePopup>();
            PopupManager.Instance.Hide<ConfirmFailPopup>();

            var quitPopup = PopupManager.Instance.Get<QuitPopup>();
            if (quitPopup != null && inGameManager != null)
            {
                quitPopup.Init(
                    inGameManager.QuitToHome,
                    inGameManager.RetryLevel,
                    UserData.Level,
                    inGameManager.LevelTrackerManager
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
                return;

            _isUsingReward = false;
            Hide();
        }

        private void OnAdsContinueButtonClicked()
        {
            _gameAdsService.TryShowReward(
                RewardPlacement.PlayOnContinue,
                () =>
                {
                    _isUsingReward = true;
                    Hide();
                },
                null);
        }

        private void OnHideComplete()
        {
            GameplayEventBus.Publish<ContinueGameEvent>(new()
            {
                isReward = _isUsingReward
            });
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            content.DOKill();

            Sequence seq = DOTween.Sequence();

            seq.Join(
                bgCanvasGroup.DOFade(0f, 0.15f)
            );

            seq.Join(
                content.DOScale(0f, 0.18f)
                    .SetEase(Ease.InBack)
            );

            seq.OnComplete(() =>
            {
                gameObject.SetActive(false);
                OnHideComplete();
            });
        }
    }
}