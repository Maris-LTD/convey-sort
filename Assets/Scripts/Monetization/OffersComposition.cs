using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace MNV.Monetization
{
    [Serializable]
    public class OffersComposition
    {
        [SerializeField] private OfferCatalogConfig offerCatalog;

        public void Install()
        {
            var history = new PrefsOfferHistory();
            var session = new OfferSessionTracker();
            var interstitial = new InterstitialWatchTracker();
            var context = new OfferContext(history, session, interstitial);
            var provider = new OfferEligibilityService(offerCatalog);
            var queue = new PopupQueueService();
            var router = new OfferPopupRouter();
            var offerService = new OfferService(offerCatalog, context, history, session, router, queue);
            var presenter = new HomeOfferPresenter(provider, queue, context, history, session, router, offerService);

            EjectService<IOfferHistory>.Register(history);
            EjectService<IOfferSessionTracker>.Register(session);
            EjectService<IInterstitialWatchTracker>.Register(interstitial);
            EjectService<IOfferContext>.Register(context);
            EjectService<IOfferProvider>.Register(provider);
            EjectService<IPopupQueue>.Register(queue);
            EjectService<IOfferPopupRouter>.Register(router);
            EjectService<IOfferService>.Register(offerService);
            EjectService<HomeOfferPresenter>.Register(presenter);
            EjectService<IRemoveAdsGate>.Register(new RemoveAdsGate(offerCatalog, router, offerService));
        }

        public void Uninstall()
        {
            EjectService<IRemoveAdsGate>.Unregister();
            EjectService<HomeOfferPresenter>.Unregister();
            EjectService<IOfferService>.Unregister();
            EjectService<IOfferPopupRouter>.Unregister();
            EjectService<IPopupQueue>.Unregister();
            EjectService<IOfferProvider>.Unregister();
            EjectService<IOfferContext>.Unregister();
            EjectService<IInterstitialWatchTracker>.Unregister();
            EjectService<IOfferSessionTracker>.Unregister();
            EjectService<IOfferHistory>.Unregister();
        }
    }
}
