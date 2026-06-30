using BallSort.Gameplay;
using MNV;

namespace BallSort.UserSegment
{
    public class BoosterUsageTracker
    {
        private readonly ISegmentTrackingStore _store;

        public BoosterUsageTracker(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public void OnLevelStart()
        {
            _store.Data.boosterInventoryValue += TotalInventory();
        }

        public void OnBoosterUsed(bool isReward)
        {
            var data = _store.Data;
            data.boosterUse++;
            if (isReward)
                data.rwBoosterUse++;

            if (data.lastTryAgainNum == 0)
                data.boosterUseInFirst++;
            else
                data.boosterUseAfterFail++;
        }

        public void OnLevelContinue(bool isReward)
        {
            var data = _store.Data;
            if (isReward)
                data.rwReviveBoosterUse++;
            else
                data.reviveBoosterUse++;

            data.boosterUseAfterFail++;
        }

        private static int TotalInventory()
        {
            return UserData.GetBoosterAmount(BoosterType.Undo)
                + UserData.GetBoosterAmount(BoosterType.Shuffle)
                + UserData.GetBoosterAmount(BoosterType.AddSlot)
                + UserData.GetBoosterAmount(BoosterType.RemoveColor);
        }
    }
}
