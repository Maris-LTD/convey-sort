using System;
using BallSort.Gameplay.Events;
using Games.Core.Events;

namespace BallSort
{
    public class GameEventRelay
    {
        private IDisposable _adsImpressionSub;

        public void Install()
        {
            _adsImpressionSub ??= GameEventBus.SubscribeAsDisposable<TrackAdsImpressionEvent>(OnAdsImpression);
        }

        public void Uninstall()
        {
            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
        }

        private static void OnAdsImpression(TrackAdsImpressionEvent evt)
        {
            GameEventBus.Publish(new AdsImpressionEvent { IsInterstitial = evt.isInter, IsOpen = evt.isOpen });
        }
    }
}
