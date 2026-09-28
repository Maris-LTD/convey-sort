using BallSort.Analytics.Amore;
using Games.Modules.Ads.Amobear;

namespace BallSort
{
    public class AmobearAdPlacementMap : IAmobearAdPlacements
    {
        public bool TryGetInterAdId(string placement, out string adId)
        {
            adId = AdPlacementIds.TryInter(placement, out var inter) ? AmoreAdIds.Inter(inter) : null;
            return adId != null;
        }

        public bool TryGetRewardAdId(string placement, out string adId, out string position)
        {
            adId = AdPlacementIds.TryReward(placement, out var reward) ? AmoreAdIds.Reward(reward) : null;
            position = adId != null ? AmorePosition.Current : null;
            return adId != null;
        }
    }
}
