using System;

namespace BallSort.MagicStreak
{
    public interface IMagicStreakController
    {
        bool IsEventActive { get; }
        bool IsEventCompleted { get; }
        int CurrentStreak { get; }

        /// <summary>Level bắt đầu có Magic Streak (số level hiển thị cho player).</summary>
        int TriggerLevel { get; }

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