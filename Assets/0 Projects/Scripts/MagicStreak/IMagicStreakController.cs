using System;

namespace BallSort.MagicStreak
{
    public interface IMagicStreakController
    {
        bool IsEventActive { get; }
        bool IsEventCompleted { get; }
        int CurrentStreak { get; }

        TimeSpan RemainingTime { get; }
        string RemainingTimeString { get; }

        bool PendingIntroPopup { get; set; }
        bool PendingCompletePopup { get; set; }

        MagicStreakRewardController RewardController { get; }

        bool TryStartEvent();
        void CheckExpiredNow();
        void RefreshSlider();

        event Action OnRewardClaim;
    }
}