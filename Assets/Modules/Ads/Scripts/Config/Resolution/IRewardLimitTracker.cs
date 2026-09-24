namespace Games.Modules.Ads
{
    public interface IRewardLimitTracker
    {
        bool IsWithinLimit(RewardAdsConfig config, int level);
        void NotifyShown(int level);
    }
}
