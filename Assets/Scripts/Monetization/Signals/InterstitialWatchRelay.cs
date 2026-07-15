using System;
using BallSort;
using BallSort.Common.Singleton;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace MNV.Monetization
{
    public class InterstitialWatchRelay : PersistentMonoBehaviourSingleton<InterstitialWatchRelay>
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IInterstitialWatchTracker _tracker;

        private IDisposable _subscription;

        private void Start()
        {
            _subscription = _eventBus.SubscribeAsDisposable<TrackAdsImpressionEvent>(OnAdsImpression);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _subscription?.Dispose();
        }

        private void OnAdsImpression(TrackAdsImpressionEvent evt)
        {
            if (evt.isInter && !evt.isOpen)
                _tracker.MarkWatched();
        }
    }
}
