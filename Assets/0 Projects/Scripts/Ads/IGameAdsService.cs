using System;

namespace BallSort
{
    public interface IGameAdsService
    {
        bool IsAdsEnabled { get; set; }
        bool TryShowInter(InterPlacement placement, Action onComplete, Action onFail);
        bool TryShowReward(RewardPlacement placement, Action onComplete, Action onFail);
        bool CanShowReward(RewardPlacement placement);
        bool CanShowInter(InterPlacement placement);
    }
}
