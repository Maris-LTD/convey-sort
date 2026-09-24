using System;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class GameEventRelay
    {
        private IDisposable _adsImpressionSub;
        private IDisposable _levelSetUpSub;
        private IDisposable _pageOpenedSub;

        public void Install()
        {
            _adsImpressionSub ??= GameEventBus.SubscribeAsDisposable<AdsImpressionEvent>(OnAdsImpression);
            _levelSetUpSub ??= GameEventBus.SubscribeAsDisposable<LevelSetUpEvent>(OnLevelSetUp);
            _pageOpenedSub ??= GameEventBus.SubscribeAsDisposable<PageOpenedEvent>(OnPageOpened);
        }

        public void Uninstall()
        {
            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
            _levelSetUpSub?.Dispose();
            _levelSetUpSub = null;
            _pageOpenedSub?.Dispose();
            _pageOpenedSub = null;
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

        private static void OnLevelSetUp(LevelSetUpEvent evt)
        {
            GameEventBus.Publish(new LevelStartedEvent());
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
    }
}
