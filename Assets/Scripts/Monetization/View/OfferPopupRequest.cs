using System;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;

namespace MNV.Monetization
{
    public class OfferPopupRequest : IPopupRequest
    {
        private readonly IapOfferConfig _offer;
        private readonly IOfferHistory _history;
        private readonly IOfferSessionTracker _session;
        private readonly IOfferPopupRouter _router;
        private readonly Action _onPurchased;

        [Inject] private readonly IGamePopup _gamePopup;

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
                WaitRewardClosedThen(onClosed).Forget();
            }

            popup.ProductPurchased += OnBought;
            popup.OnClosed += OnClosedHandler;
        }

        private async UniTaskVoid WaitRewardClosedThen(Action onClosed)
        {
            await UniTask.Yield();
            await UniTask.WaitUntil(() => _gamePopup == null || !_gamePopup.IsShowing<RewardPopup>());
            onClosed?.Invoke();
        }
    }
}
