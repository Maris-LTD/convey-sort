using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/ConfirmFailPopup")]
    public class ConfirmFailPopup : PopupBase
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button confirmButton;
        [SerializeField] private HoldOnController holdOnController;
        [SerializeField] private RectTransform resourceContainer;
        [SerializeField] private GameObject icon;
        [SerializeField] private TMP_Text quitText;
        [SerializeField] private List<GameObject> holdOnObjects;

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

        public void Init(string titleString, string quitTextString, bool withHoldOn, Action onConfirm = null)
        {
            title.text = titleString;
            quitText.text = quitTextString;
            _sweepTween?.Kill();
            resourceContainer.anchoredPosition = Vector2.zero;

            holdOnController.gameObject.SetActive(withHoldOn);
            icon.SetActive(!withHoldOn);

            if (withHoldOn)
            {
                holdOnController.Init();
                _resourceWidth = resourceContainer.GetChild(0).GetComponent<RectTransform>().rect.width;
                holdOnObjects.ForEach(x => x.gameObject.SetActive(true));
            }
            else
            {
                holdOnObjects.ForEach(x => x.gameObject.SetActive(false));
            }

            _onConfirm = onConfirm;
        }

        public override void Refresh()
        {
            base.Refresh();
            if (holdOnController.gameObject.activeSelf)
            {
                holdOnController.OnShowNextResource();
            }
        }

        private void OnConfirmButtonClicked()
        {
            if (holdOnController.MoveToNextResource())
            {
                AnimateSweep();
                holdOnController.OnShowNextResource();
            }
            else
            {
                _onConfirm?.Invoke();
            }
        }
        
        private void AnimateSweep()
        {
            int index = holdOnController.GetCurrentResourceIndex();
            float targetX = -index * _resourceWidth;
            _sweepTween?.Kill();
            _sweepTween = resourceContainer.DOAnchorPosX(targetX, SweepDuration);
        }
    }
}