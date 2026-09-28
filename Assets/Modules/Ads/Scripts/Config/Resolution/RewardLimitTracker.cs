namespace Games.Modules.Ads
{
    public class RewardLimitTracker : IRewardLimitTracker, IRewardLimitInspector
    {
        private int _trackedLevel = int.MinValue;
        private int _count;

        public bool IsWithinLimit(RewardAdsConfig config, int level)
        {
            SyncLevel(level);
            return config.limitInLevel <= 0 || _count < config.limitInLevel;
        }

        public void NotifyShown(int level)
        {
            SyncLevel(level);
            _count++;
        }

        public int ShownInLevel(int level) => level == _trackedLevel ? _count : 0;

        private void SyncLevel(int level)
        {
            if (level == _trackedLevel)
                return;

            _trackedLevel = level;
            _count = 0;
        }
    }
}
