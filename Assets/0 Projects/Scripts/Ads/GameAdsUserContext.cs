using System.Linq;
using BallSort.UserSegment;
using Games.Modules.Ads;
using MNV;

namespace BallSort
{
    public class GameAdsUserContext : IAdsUserContext
    {
        private readonly ISegmentService _segmentService;

        public GameAdsUserContext(ISegmentService segmentService)
        {
            _segmentService = segmentService;
        }

        public string Segment => _segmentService.Segment;

        public bool IsIapUser
        {
            get
            {
                var bought = UserData.Data.productBuyeds;
                return bought != null && bought.Any();
            }
        }

        public int Level => UserData.Level;
    }
}
