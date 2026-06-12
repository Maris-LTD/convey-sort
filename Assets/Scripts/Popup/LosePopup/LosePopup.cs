using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace MNV
{
    [PopupPath("UI/Popups/LosePopup")]
    public class LosePopup : PopupBase, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private LoseReasonController loseReasonController;
        [SerializeField] private Button holdButton;
        [SerializeField] private CanvasGroup allCanvasGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private RectTransform reasonContainer;

        private Tween _hideTween;
        private Tween _sweepTween;
        private float _reasonWidth;
        private const float SweepDuration = 0.3f;
        private VcGame.GameFlow.PlaySceneController _playSceneController;

        protected override void Awake()
        {
            bgCanvasGroup.GetComponent<Image>().color = new Color(0, 0, 0, alphaPanel / 255f);
            Init();
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(OnCloseButtonClicked);
            }
        }

        public void Init(List<string> reasons)
        {
            loseReasonController.Init(reasons);
            _reasonWidth = reasonContainer.GetChild(0).GetComponent<RectTransform>().rect.width;
            UpdateTitle();
        }

        public void SetPlaySceneController(VcGame.GameFlow.PlaySceneController playSceneController)
        {
            _playSceneController = playSceneController;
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
            var inGameManager = Object.FindFirstObjectByType<VcGame.GameFlow.InGameManager>();

            var confirmFailPopup = PopupManager.Instance.Get<ConfirmFailPopup>();
            if (confirmFailPopup != null)
            {
                var resourceIds = new List<string> { "heart" };
                var quantities = new Dictionary<string, int> { { "heart", 1 } };
                confirmFailPopup.Init(resourceIds, quantities, () => OnConfirmFailPopup(inGameManager));
            }

            PopupManager.Instance.Show<ConfirmFailPopup>();
        }

        private void OnConfirmFailPopup(VcGame.GameFlow.InGameManager inGameManager)
        {
            PopupManager.Instance.Hide<LosePopup>();
            PopupManager.Instance.Hide<ConfirmFailPopup>();

            var quitPopup = PopupManager.Instance.Get<QuitPopup>();
            if (quitPopup != null && inGameManager != null)
            {
                quitPopup.Init(
                    inGameManager.QuitToHome,
                    inGameManager.RetryLevel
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
    }
}