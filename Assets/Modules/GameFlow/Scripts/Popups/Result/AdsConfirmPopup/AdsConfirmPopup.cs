using System;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/AdsConfirmPopup")]
    public class AdsConfirmPopup : PopupBase
    {
        [SerializeField] private Button continueWithAdsButton;
        [SerializeField] private Button checkOfferButton;

        private Action _onContinueWithAds;
        private Action _onCheckOffer;

        protected override void Awake()
        {
            base.Awake();
            continueWithAdsButton.onClick.AddListener(HandleContinueWithAds);
            checkOfferButton.onClick.AddListener(HandleCheckOffer);
        }

        private void OnDestroy()
        {
            continueWithAdsButton.onClick.RemoveListener(HandleContinueWithAds);
            checkOfferButton.onClick.RemoveListener(HandleCheckOffer);
        }

        public void Init(Action onContinueWithAds, Action onCheckOffer)
        {
            _onContinueWithAds = onContinueWithAds;
            _onCheckOffer = onCheckOffer;
        }

        private void HandleContinueWithAds()
        {
            HideWith(_onContinueWithAds);
        }

        private void HandleCheckOffer()
        {
            HideWith(_onCheckOffer);
        }

        private void HideWith(Action callback)
        {
            _onContinueWithAds = null;
            _onCheckOffer = null;
            _onHideComplete = callback;
            HideAndInvokeCallback();
        }
    }
}
