using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Monetization
{
    public class MonetizationModule : ILiveOpsModule
    {
        private const string OfferCatalogPath = "Monetization/OfferCatalogConfig";

        private InterstitialWatchRelay _interstitialRelay;

        public void Install()
        {
            OfferCatalogConfig offerCatalog = Resources.Load<OfferCatalogConfig>(OfferCatalogPath);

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

            _interstitialRelay = new InterstitialWatchRelay(interstitial);
            _interstitialRelay.Install();
        }

        public void Uninstall()
        {
            _interstitialRelay?.Uninstall();
            _interstitialRelay = null;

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
