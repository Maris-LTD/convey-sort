using System;
using System.Collections.Generic;
using Games.Core.Services;

namespace Games.Modules.Monetization
{
    public class RemoveAdsGate : IRemoveAdsGate
    {
        private readonly OfferCatalogConfig _catalog;
        private readonly IOfferPopupRouter _router;
        private readonly IOfferService _offerService;

        public RemoveAdsGate(OfferCatalogConfig catalog, IOfferPopupRouter router, IOfferService offerService)
        {
            _catalog = catalog;
            _router = router;
            _offerService = offerService;
        }

        // Present thẳng qua router, không qua OfferService.Show() vì cái đó chặn ở
        // ShowRule.levelUnlock (25) trong khi AdsConfirmGate đã mở từ level 15.
        public bool TryPresent(string offerId, Action onClosed)
        {
            IapOfferConfig offer = FindOffer(offerId);
            if (offer == null || _router == null)
                return false;

            IOfferPopup popup = _router.Present(offer.PopupKind, p =>
            {
                p.Setup(offer);

                void OnPurchased(string productId) => _offerService?.NotifyChanged();

                void OnClosed()
                {
                    p.OnClosed -= OnClosed;
                    p.ProductPurchased -= OnPurchased;
                    onClosed?.Invoke();
                }

                p.ProductPurchased += OnPurchased;
                p.OnClosed += OnClosed;
            });

            return popup != null;
        }

        private IapOfferConfig FindOffer(string offerId)
        {
            if (_catalog == null || string.IsNullOrEmpty(offerId))
                return null;

            IReadOnlyList<IapOfferConfig> offers = _catalog.Offers;
            for (int i = 0; i < offers.Count; i++)
            {
                if (offers[i] != null && offers[i].OfferId == offerId)
                    return offers[i];
            }

            return null;
        }
    }
}
