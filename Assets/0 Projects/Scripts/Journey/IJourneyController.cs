using System;
using System.Collections.Generic;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public interface IJourneyController
    {
        JourneyRewardData RewardData { get; }
        JourneyRewardData RewardDataLoop { get; }
        bool PendingChapterReward { get; }
        bool PendingLevelReward { get; }
        Sprite Image { get; }
        RewardJourney GetRewardJourney(int index);
        int GetLevelByIndex(int index);
        void RefreshPendingRewards();
        int GetPendingChapterIndex();
        List<RewardData> BuildLevelReward();
        void OnClaimReward();
        void ChangeImage(int index);
    }
}
