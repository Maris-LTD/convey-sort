using System.Collections.Generic;
using MNV;

namespace BallSort.Journey
{
    public interface IJourneyController
    {
        JourneyRewardData RewardData { get; }
        JourneyRewardData RewardDataLoop { get; }
        bool PendingChapterReward { get; }
        bool PendingLevelReward { get; }
        RewardJourney GetRewardJourney(int index);
        int GetLevelByIndex(int index);
        void RefreshPendingRewards();
        int GetPendingChapterIndex();
        List<RewardData> BuildLevelReward();
        void OnClaimReward();
    }
}
