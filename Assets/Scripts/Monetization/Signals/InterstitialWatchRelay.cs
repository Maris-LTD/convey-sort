using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Singletons;

namespace MNV.Monetization
{
    public class InterstitialWatchRelay : PersistentMonoBehaviourSingleton<InterstitialWatchRelay>
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IInterstitialWatchTracker _tracker;

        private IDisposable _subscription;

        private void Start()
        {
            _subscription = _eventBus.SubscribeAsDisposable<AdsImpressionEvent>(OnAdsImpression);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _subscription?.Dispose();
        }

        private void OnAdsImpression(AdsImpressionEvent evt)
        {
            if (evt.IsInterstitial && !evt.IsOpen)
                _tracker.MarkWatched();
        }
    }
}
