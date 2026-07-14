using System;
using System.Collections;
using UnityEngine;

namespace MNV.Monetization
{
    public class OfferPopupRequest : IPopupRequest
    {
        private readonly IapOfferConfig _offer;
        private readonly IOfferHistory _history;
        private readonly IOfferSessionTracker _session;
        private readonly IOfferPopupRouter _router;
        private readonly Action _onPurchased;

        public OfferPopupRequest(
            IapOfferConfig offer,
            IOfferHistory history,
            IOfferSessionTracker session,
            IOfferPopupRouter router,
            Action onPurchased = null)
        {
            _offer = offer;
            _history = history;
            _session = session;
            _router = router;
            _onPurchased = onPurchased;
        }

        public int Priority => _offer.Priority;

        public void Show(Action onClosed)
        {
            IOfferPopup popup = _router.Present(_offer.PopupKind, p => Configure(p, onClosed));

            if (popup == null)
            {
                onClosed?.Invoke();
                return;
            }

            _history.MarkShown(_offer.OfferId);
            _session.Increment(_offer.OfferId);
        }

        private void Configure(IOfferPopup popup, Action onClosed)
        {
            popup.Setup(_offer);

            void OnBought(string productId)
            {
                _history.MarkPurchased(_offer.OfferId);
                _onPurchased?.Invoke();
            }

            void OnClosedHandler()
            {
                popup.OnClosed -= OnClosedHandler;
                popup.ProductPurchased -= OnBought;
                PopupManager.Instance.StartCoroutine(WaitRewardClosedThen(onClosed));
            }

            popup.ProductPurchased += OnBought;
            popup.OnClosed += OnClosedHandler;
        }

        private static IEnumerator WaitRewardClosedThen(Action onClosed)
        {
            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            onClosed?.Invoke();
        }
    }
}
