namespace BallSort
{
    public interface IAdsConfigService
    {
        bool CanShowInter(InterPlacement placement);
        bool CanShowReward(RewardPlacement placement);
        void NotifyInterShown();
        void NotifyRewardShown();
    }
}
