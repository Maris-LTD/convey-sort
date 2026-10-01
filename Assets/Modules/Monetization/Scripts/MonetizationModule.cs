using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Monetization
{
    public class MonetizationModule : ILiveOpsModule
    {
        private const string OfferCatalogPath = "Monetization/OfferCatalogConfig";
        private const string HomeEntrySlot = "home.entry.offers";
        private const string HomeOfferRailSlot = "home.offer_rail";
        private static readonly string[] HomeOfferButtons = { "Monetization/StarterPackButton", "Monetization/RemoveAdsPackButton" };

        [Inject] private readonly IModuleUiRegistry _ui;

        private readonly OfferPopupsStep _offerPopupsStep = new();
        private InterstitialWatchRelay _interstitialRelay;
        private readonly List<GameObject> _offerButtons = new();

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

            _ui.RegisterHomeEntryStep(HomeEntrySlot, _offerPopupsStep);
            foreach (string path in HomeOfferButtons)
            {
                GameObject button = Resources.Load<GameObject>(path);
                _offerButtons.Add(button);
                _ui.Provide(HomeOfferRailSlot, button);
            }
        }

        public void Uninstall()
        {
            _ui?.UnregisterHomeEntryStep(HomeEntrySlot, _offerPopupsStep);
            foreach (GameObject button in _offerButtons)
                _ui?.Withdraw(HomeOfferRailSlot, button);
            _offerButtons.Clear();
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
