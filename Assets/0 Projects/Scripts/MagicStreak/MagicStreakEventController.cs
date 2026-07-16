using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class MagicStreakEventController : SingletonDontDestroy<MagicStreakEventController>, IMagicStreakController, IEjectable
    {
        [Inject] private readonly IEventBus _eventBus;

        public event Action OnRewardClaim;

        private const int TRIGGER_LEVEL = 20;
        private const int MAX_STREAK = 5;
        private const int EVENT_DURATION_HOURS = 7 * 24;

        private List<IDisposable> _subscriptions = new();
        private MagicStreakRewardController _rewardController;

        public bool PendingIntroPopup { get; set; }
        public bool PendingCompletePopup { get; set; }

        public int CurrentStreak => UserData.Data.magicStreakCount;

        public MagicStreakRewardController RewardController => _rewardController ??= new MagicStreakRewardController(new MagicStreakRewardConfigFactory().Create());

        private TimeSpan _remainingTime;
        public TimeSpan RemainingTime => _remainingTime > TimeSpan.Zero ? _remainingTime : TimeSpan.Zero;
        public string RemainingTimeString => _remainingTime > TimeSpan.Zero ? Format(_remainingTime) : "Completed";

        private void Start()
        {
            Bind();
            InvokeRepeating(nameof(CheckEventExpired), 0, 1);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnBind();
        }

        private void Bind()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnLevelCompleted));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelFailedEvent>(OnLevelFailed));
        }

        private void UnBind()
        {
            if (_subscriptions == null)
                return;

            foreach (var subscription in _subscriptions)
            {
                subscription.Dispose();
            }
            _subscriptions.Clear();
            _subscriptions = null;
        }

        #region Event State

        public bool IsEventActive
        {
            get
            {
                if (UserData.Data.level < TRIGGER_LEVEL) return false;
                if (UserData.Data.magicStreakEventCompleted)
                    return false;

                if (UserData.Data.magicStreakEventStartTimeTicks == 0)
                    return false;

                return GetTimeRemaining() > TimeSpan.Zero;
            }
        }

        public bool IsEventCompleted => UserData.Data.magicStreakEventCompleted;

        /// <summary>
        /// Thời gian còn lại của event, tính trực tiếp từ data (nguồn chân lý).
        /// Trả về Zero nếu chưa start hoặc đã hết hạn.
        /// </summary>
        private TimeSpan GetTimeRemaining()
        {
            if (UserData.Data.magicStreakEventStartTimeTicks == 0)
                return TimeSpan.Zero;

            DateTime endTime = new DateTime(UserData.Data.magicStreakEventStartTimeTicks)
                .AddHours(EVENT_DURATION_HOURS);

            TimeSpan remaining = endTime - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        /// <summary>
        /// Ép kiểm tra hết hạn ngay (gọi khi về Home để bắt kịp trước khi hiện popup).
        /// </summary>
        public void CheckExpiredNow() => CheckEventExpired();

        private void CheckEventExpired()
        {
            // Đã kết thúc → dừng tick.
            if (UserData.Data.magicStreakEventCompleted)
            {
                CancelInvoke(nameof(CheckEventExpired));
                return;
            }

            if (UserData.Data.level < TRIGGER_LEVEL)
                return;

            // Chưa start: chờ TryStartEvent kích hoạt (không tự start ở đây).
            if (UserData.Data.magicStreakEventStartTimeTicks == 0)
            {
                _remainingTime = TimeSpan.Zero;
                return;
            }

            _remainingTime = GetTimeRemaining();

            if (_remainingTime <= TimeSpan.Zero)
            {
                CancelInvoke(nameof(CheckEventExpired));
                EndEvent();
            }
        }

        public static readonly int[] StreakMultipliers = { 1, 5, 10, 25, 100 };

        public static int GetMultiplier(int streak)
        {
            int index = Mathf.Clamp(streak - 1, 0, StreakMultipliers.Length - 1);
            return StreakMultipliers[index];
        }

        public bool TryStartEvent()
        {
            if (IsEventActive)
                return false;

            if (IsEventCompleted)
                return false;

            if (UserData.Data.magicStreakEventStartTimeTicks != 0)
                return false;

            if (UserData.Data.level < TRIGGER_LEVEL)
                return false;

            StartEvent();
            return true;
        }

        private void StartEvent()
        {
            UserData.Data.magicStreakEventStartTimeTicks = DateTime.UtcNow.Ticks;
            UserData.Data.magicStreakCount = 1;
            UserData.Data.magicStreakProgress = 0;
            UserData.Data.magicStreakClaimedMilestones = 0;
            UserData.Save();

            _remainingTime = GetTimeRemaining();

            PendingIntroPopup = true;
            RewardController.Reset();
        }

        private void EndEvent()
        {
            UserData.Data.magicStreakEventCompleted = true;
            UserData.Data.magicStreakCount = 0;
            UserData.Save();

            // Chỉ show complete popup khi còn reward chưa nhận (còn mốc claimable).
            bool hasUnclaimedReward =
                RewardController.GetClaimableMilestones(UserData.Data.magicStreakProgress).Count > 0;
            PendingCompletePopup = hasUnclaimedReward;
        }

        #endregion

        #region Level Result Handlers

        private void OnLevelCompleted(TrackLevelCompletedEvent evt)
        {
            if (!IsEventActive)
            {
                TryStartEvent();
                return;
            }

            int currentStreak = UserData.Data.magicStreakCount;
            int multiplier = GetMultiplier(currentStreak);

            UserData.Data.magicStreakProgress += multiplier;

            if (currentStreak < MAX_STREAK)
            {
                UserData.Data.magicStreakCount++;
            }

            UserData.Save();
        }

        private void OnLevelFailed(TrackLevelFailedEvent evt)
        {
            if (!IsEventActive)
                return;

            UserData.Data.magicStreakCount = 1;
            UserData.Save();
        }

        #endregion
        
        public static string Format(TimeSpan ts)
        {
            if (ts.TotalDays >= 1)
                return $"{(int)ts.TotalDays}d {ts.Hours:D2}h {ts.Minutes:D2}m";

            if (ts.TotalHours >= 1)
                return $"{(int)ts.TotalHours}h {ts.Minutes:D2}m {ts.Seconds:D2}s";

            return $"{ts.Minutes:D2}m {ts.Seconds:D2}s";
        }

        public void RefreshSlider()
        {
            OnRewardClaim?.Invoke();
        }

        public void Register(IScope scope) => scope.Register<IMagicStreakController>(this);

        public void Unregister(IScope scope) => scope.Unregister<IMagicStreakController>();
    }
}
