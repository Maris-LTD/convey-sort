using BallSort.Gameplay;
using Electron.Eject;

namespace BallSort.UserSegment
{
    public class BoosterUsageTracker
    {
        private readonly ISegmentTrackingStore _store;

        [Inject] private readonly IBallSortBoosterData _boosters;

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

        private int TotalInventory()
        {
            if (_boosters == null)
                return 0;

            return _boosters.GetBoosterAmount(BoosterType.Undo)
                + _boosters.GetBoosterAmount(BoosterType.Shuffle)
                + _boosters.GetBoosterAmount(BoosterType.AddSlot)
                + _boosters.GetBoosterAmount(BoosterType.RemoveColor);
        }
    }
}
