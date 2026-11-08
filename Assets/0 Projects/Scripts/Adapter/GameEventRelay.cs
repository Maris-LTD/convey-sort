using System;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class GameEventRelay
    {
        private IDisposable _adsImpressionSub;
        private IDisposable _pageOpenedSub;
        private IDisposable _boosterConsumedSub;
        private IDisposable _holderCompletedSub;

        public void Install()
        {
            _adsImpressionSub ??= GameEventBus.SubscribeAsDisposable<AdsImpressionEvent>(OnAdsImpression);
            _pageOpenedSub ??= GameEventBus.SubscribeAsDisposable<PageOpenedEvent>(OnPageOpened);
            _boosterConsumedSub ??= GameEventBus.SubscribeAsDisposable<BoosterConsumedEvent>(OnBoosterConsumed);
            _holderCompletedSub ??= GameEventBus.SubscribeAsDisposable<HolderCompletedEvent>(OnHolderCompleted);
        }

        public void Uninstall()
        {
            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
            _pageOpenedSub?.Dispose();
            _pageOpenedSub = null;
            _boosterConsumedSub?.Dispose();
            _boosterConsumedSub = null;
            _holderCompletedSub?.Dispose();
            _holderCompletedSub = null;
        }

        private static void OnAdsImpression(AdsImpressionEvent evt)
        {
            var track = new TrackAdsImpressionEvent { isInter = evt.IsInterstitial, isOpen = evt.IsOpen };
            if (evt.IsInterstitial)
                AdPlacementIds.TryInter(evt.Placement, out track.interPlacement);
            else
                AdPlacementIds.TryReward(evt.Placement, out track.rewardPlacement);
            GameEventBus.Publish(track);
        }

        private static void OnPageOpened(PageOpenedEvent evt)
        {
            if (evt.PageId == PageIds.Journey)
                Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.Journey, oncePerSession: true);

            // Leaderboard tuần CHÍNH LÀ event weekly_reward. Cùng lý do chặn trùng như journey:
            // đây là màn mở đi mở lại trong một session, join chỉ có nghĩa "lượt tham gia đầu tiên".
            if (evt.PageId == PageIds.Leaderboard)
                Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.WeeklyReward, oncePerSession: true);
        }

        private static void OnBoosterConsumed(BoosterConsumedEvent evt)
        {
            GameEventBus.Publish(new BoosterUsedEvent());
        }

        private static void OnHolderCompleted(HolderCompletedEvent evt)
        {
            GameEventBus.Publish(new BallSortedEvent { Count = 1 });
        }
    }
}
