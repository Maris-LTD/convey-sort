using System;
using BallSort.Gameplay.Events;
using Games.Core.Events;

namespace BallSort
{
    public class GameEventRelay
    {
        private IDisposable _adsImpressionSub;
        private IDisposable _levelSetUpSub;

        public void Install()
        {
            _adsImpressionSub ??= GameEventBus.SubscribeAsDisposable<TrackAdsImpressionEvent>(OnAdsImpression);
            _levelSetUpSub ??= GameEventBus.SubscribeAsDisposable<LevelSetUpEvent>(OnLevelSetUp);
        }

        public void Uninstall()
        {
            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
            _levelSetUpSub?.Dispose();
            _levelSetUpSub = null;
        }

        private static void OnAdsImpression(TrackAdsImpressionEvent evt)
        {
            GameEventBus.Publish(new AdsImpressionEvent { IsInterstitial = evt.isInter, IsOpen = evt.isOpen });
        }

        private static void OnLevelSetUp(LevelSetUpEvent evt)
        {
            GameEventBus.Publish(new LevelStartedEvent());
        }
    }
}
