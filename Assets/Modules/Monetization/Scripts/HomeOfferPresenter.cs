using System.Collections.Generic;

namespace Games.Modules.Monetization
{
    public class HomeOfferPresenter
    {
        private readonly IOfferProvider _provider;
        private readonly IPopupQueue _queue;
        private readonly IOfferContext _context;
        private readonly IOfferHistory _history;
        private readonly IOfferSessionTracker _session;
        private readonly IOfferPopupRouter _router;
        private readonly IOfferService _offerService;

        public HomeOfferPresenter(
            IOfferProvider provider,
            IPopupQueue queue,
            IOfferContext context,
            IOfferHistory history,
            IOfferSessionTracker session,
            IOfferPopupRouter router,
            IOfferService offerService)
        {
            _provider = provider;
            _queue = queue;
            _context = context;
            _history = history;
            _session = session;
            _router = router;
            _offerService = offerService;
        }

        public bool IsRunning => _queue.IsRunning;

        public void Present()
        {
            if (_queue.IsRunning)
                return;

            var offers = _provider.GetEligible(_context);
            if (offers == null || offers.Count == 0)
                return;

            var requests = new List<IPopupRequest>(offers.Count);
            foreach (var offer in offers)
                requests.Add(new OfferPopupRequest(offer, _history, _session, _router, _offerService.NotifyChanged));

            _queue.EnqueueRange(requests);
        }
    }
}
