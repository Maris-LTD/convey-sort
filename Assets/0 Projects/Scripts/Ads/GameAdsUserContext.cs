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

        public GameAdsUserContext(ISegmentService segmentService)
        {
            _segmentService = segmentService;
        }

        public string Segment => _segmentService.Segment;

        public bool IsIapUser => _purchases != null && _purchases.TryGetLastPurchase(out _, out _);

        public int Level => _userData?.Level ?? 0;
    }
}
