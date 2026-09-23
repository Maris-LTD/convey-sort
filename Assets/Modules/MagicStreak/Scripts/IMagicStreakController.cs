using System;

namespace Games.Modules.MagicStreak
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

        /// <summary>
        /// Progress vừa ăn được ở màn chơi nhưng player CHƯA thấy bar chạy. Chỉ giữ trong RAM
        /// (controller là DontDestroy) — kill app giữa chừng thì mất animation, không mất progress.
        /// </summary>
        int PendingProgress { get; }

        void ConsumePendingProgress();

        MagicStreakRewardController RewardController { get; }

        bool TryStartEvent();
        void CheckExpiredNow();
        void RefreshSlider();

        event Action OnRewardClaim;
    }
}