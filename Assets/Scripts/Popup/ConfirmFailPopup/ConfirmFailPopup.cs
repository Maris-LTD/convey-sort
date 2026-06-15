using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/ConfirmFailPopup")]
    public class ConfirmFailPopup : PopupBase
    {
        [SerializeField] private Button confirmButton;
        [SerializeField] private HoldOnController holdOnController;
        [SerializeField] private RectTransform resourceContainer;

        private Tween _sweepTween;
        private float _resourceWidth;
        private const float SweepDuration = 0.3f;
        private Action _onConfirm;

        protected override void Awake()
        {
            base.Awake();
            if (confirmButton != null)
                confirmButton.onClick.AddListener(OnConfirmButtonClicked);
            
        }

        public void Init(List<string> resourceIds, Dictionary<string, int> quantities, Action onConfirm = null)
        {
            holdOnController.Init(resourceIds, quantities);
            _resourceWidth = resourceContainer.GetChild(0).GetComponent<RectTransform>().rect.width;
            _onConfirm = onConfirm;
        }

        private void OnConfirmButtonClicked()
        {
            if (holdOnController.MoveToNextResource())
            {
                AnimateSweep();
            }
            else
            {
                _onConfirm?.Invoke();
                Close();
            }
        }
        
        private void AnimateSweep()
        {
            int index = holdOnController.GetCurrentResourceIndex();
            float targetX = -index * _resourceWidth;
            _sweepTween?.Kill();
            _sweepTween = resourceContainer.DOAnchorPosX(targetX, SweepDuration);
        }

        private void Close()
        {
            MNV.PopupManager.Instance.Hide<ConfirmFailPopup>();
        }
    }
}