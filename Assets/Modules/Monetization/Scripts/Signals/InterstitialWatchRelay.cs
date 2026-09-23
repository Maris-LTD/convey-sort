using System;
using Games.Core.Events;

namespace Games.Modules.Monetization
{
    public class InterstitialWatchRelay
    {
        private readonly IInterstitialWatchTracker _tracker;

        private IDisposable _subscription;

        public InterstitialWatchRelay(IInterstitialWatchTracker tracker)
        {
            _tracker = tracker;
        }

        public void Install()
        {
            _subscription ??= GameEventBus.SubscribeAsDisposable<AdsImpressionEvent>(OnAdsImpression);
        }

        public void Uninstall()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnAdsImpression(AdsImpressionEvent evt)
        {
            if (evt.IsInterstitial && !evt.IsOpen)
                _tracker.MarkWatched();
        }
    }
}
