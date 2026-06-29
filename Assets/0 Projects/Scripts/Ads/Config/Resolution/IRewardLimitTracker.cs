namespace BallSort
{
    public interface IRewardLimitTracker
    {
        bool IsWithinLimit(RewardAdsConfig config, int level);
        void NotifyShown(int level);
    }
}
