using System;

namespace BallSort
{
    public interface IGameAdsService
    {
        bool IsAdsEnabled { get; set; }
        bool TryShowInter(InterPlacement placement, Action onComplete, Action onFail);
        bool TryShowReward(RewardPlacement placement, Action onComplete, Action onFail);
        /// <summary>Nút "xem ads" vừa hiện ra (chưa ai bấm) -> bắn ad_offered. Mẫu số của Reward CTR.</summary>
        void NotifyRewardOffered(RewardPlacement placement);
        bool CanShowReward(RewardPlacement placement);
        bool CanShowInter(InterPlacement placement);
    }
}
