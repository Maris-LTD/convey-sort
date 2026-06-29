namespace BallSort.UserSegment
{
    public class MonetizationTracker
    {
        private readonly ISegmentTrackingStore _store;

        public MonetizationTracker(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public void OnLevelStart()
        {
            _store.Data.rewardInLevelCount = 0;
        }

        public void OnInterImpression(bool isOpen)
        {
            var data = _store.Data;
            if (isOpen)
                data.intertitialOpen++;
            else
                data.intertitialClose++;
        }

        public void OnRewardImpression(RewardPlacement placement, bool isOpen)
        {
            var data = _store.Data;
            if (isOpen)
            {
                data.rewardVideoOpen++;
                return;
            }

            data.rewardVideoClose++;
            if (!IsInGameBooster(placement))
                return;

            data.rewardInLevelCount++;
            if (data.rewardInLevelCount > data.rewardVideoMax)
                data.rewardVideoMax = data.rewardInLevelCount;
        }

        private static bool IsInGameBooster(RewardPlacement placement)
        {
            return placement == RewardPlacement.BoosterUndo
                || placement == RewardPlacement.BoosterShuffle
                || placement == RewardPlacement.BoosterAddSlot
                || placement == RewardPlacement.BoosterRemoveColor;
        }
    }
}
