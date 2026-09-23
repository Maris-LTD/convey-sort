using System;

namespace Games.Modules.Monetization
{
    public class OfferService : IOfferService
    {
        private readonly OfferCatalogConfig _catalog;
        private readonly IOfferContext _context;
        private readonly IOfferHistory _history;
        private readonly IOfferSessionTracker _session;
        private readonly IOfferPopupRouter _router;
        private readonly IPopupQueue _queue;

        public event Action Changed;

        public OfferService(
            OfferCatalogConfig catalog,
            IOfferContext context,
            IOfferHistory history,
            IOfferSessionTracker session,
            IOfferPopupRouter router,
            IPopupQueue queue)
        {
            _catalog = catalog;
            _context = context;
            _history = history;
            _session = session;
            _router = router;
            _queue = queue;
        }

        public bool IsAvailable(string offerId)
        {
            var offer = Find(offerId);
            return offer != null && offer.ShowRule.IsAvailable(_context, offer);
        }

        public void Show(string offerId)
        {
            var offer = Find(offerId);
            if (offer == null || !offer.ShowRule.IsAvailable(_context, offer))
                return;

            _queue.Enqueue(new OfferPopupRequest(offer, _history, _session, _router, NotifyChanged));
        }

        public void NotifyChanged() => Changed?.Invoke();

        private IapOfferConfig Find(string offerId)
        {
            if (_catalog == null || string.IsNullOrEmpty(offerId))
                return null;

            foreach (var offer in _catalog.Offers)
            {
                if (offer != null && offer.OfferId == offerId)
                    return offer;
            }

            return null;
        }
    }
}
