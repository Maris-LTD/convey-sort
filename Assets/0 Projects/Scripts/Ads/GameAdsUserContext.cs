using System;
using BallSort.UserSegment;
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Ads;

namespace BallSort
{
    public class GameAdsUserContext : IAdsUserContext
    {
        private readonly ISegmentService _segmentService;

        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGamePurchaseHistory _purchases;
        [Inject] private readonly ISegmentTrackingStore _segmentStore;

        public GameAdsUserContext(ISegmentService segmentService)
        {
            _segmentService = segmentService;
        }

        public string Segment => _segmentService.Segment;

        public bool IsIapUser => _purchases != null && _purchases.TryGetLastPurchase(out _, out _);

        public int Level => _userData?.Level ?? 0;

        public int SessionId => _segmentStore?.Data.sessionTotal ?? 0;

        public int SessionOfDay
        {
            get
            {
                var sessions = _segmentStore?.Data.sessionsByDays;
                return sessions != null && sessions.Count > 0 ? sessions[^1] : 0;
            }
        }

        public double SessionSeconds
        {
            get
            {
                if (_segmentStore == null)
                    return 0d;

                var data = _segmentStore.Data;
                return data.sessionPlaySeconds
                       + SegmentDayRoll.SecondsSinceLocalMidnight(data.sessionStartTicks, DateTime.UtcNow);
            }
        }
    }
}
