using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Singletons;
using MNV;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class MagicStreakEventController : SingletonDontDestroy<MagicStreakEventController>, IMagicStreakController, IEjectable
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGameAnalytics _analytics;

        public event Action OnRewardClaim;

        private const int TRIGGER_LEVEL = 20;
        private const int MAX_STREAK = 5;
        private const int EVENT_DURATION_HOURS = 72;

        private List<IDisposable> _subscriptions = new();
        private MagicStreakRewardController _rewardController;

        public bool PendingIntroPopup { get; set; }
        public bool PendingCompletePopup { get; set; }

        public int PendingProgress { get; private set; }

        public void ConsumePendingProgress() => PendingProgress = 0;

        public int CurrentStreak => UserData.Data.magicStreakCount;

        public int TriggerLevel => TRIGGER_LEVEL;

        private int UserLevel => _userData?.Level ?? 0;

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
                if (UserLevel < TRIGGER_LEVEL) return false;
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

            // End time = end of Sunday of the week event was activated
            DateTime startTime = new DateTime(UserData.Data.magicStreakEventStartTimeTicks);
            DateTime endTime = CalculateEventEndTime(startTime);

            TimeSpan remaining = endTime - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        /// <summary>
        /// Ép kiểm tra hết hạn ngay (gọi khi về Home để bắt kịp trước khi hiện popup).
        /// </summary>
        public void CheckExpiredNow() => CheckEventExpired();

        private void CheckEventExpired()
        {
            if (UserLevel < TRIGGER_LEVEL)
                return;

            if (UserData.Data.magicStreakEventStartTimeTicks == 0)
            {
                _remainingTime = TimeSpan.Zero;
                // Try auto-activate on Friday (weekly schedule)
                TryStartEvent();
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
            TryResetForNewWeek();

            if (IsEventActive)
                return false;

            if (IsEventCompleted)
                return false;

            if (UserData.Data.magicStreakEventStartTimeTicks != 0)
                return false;

            if (UserLevel < TRIGGER_LEVEL)
                return false;

            // Chỉ activate khi: đang trong window Fri-Sun, HOẶC là lần đầu tiên user chạm level 30.
            if (!IsWithinActivationWindow() && !IsFirstTriggerAtLevel())
                return false;

            // Check if already activated this week
            if (IsAlreadyActivatedThisWeek())
                return false;

            StartEvent();
            return true;
        }

        /// <summary>
        /// Sang tuần ISO mới thì mở lại cổng activate (event là event tuần, không phải one-shot).
        /// Chỉ xoá cờ chặn; progress/claimed/streak để StartEvent reset, nhờ vậy reward tồn từ
        /// tuần trước vẫn claim được qua complete popup trước khi event mới bắt đầu.
        /// GIỮ magicStreakActivationWeek làm dấu "đã từng activate" cho IsFirstTriggerAtLevel;
        /// IsAlreadyActivatedThisWeek tự pass vì số tuần đã khác.
        /// </summary>
        private void TryResetForNewWeek()
        {
            if (UserData.Data.magicStreakActivationWeek == 0)
                return;

            if (UserData.Data.magicStreakActivationWeek == GetISOWeekNumber(DateTime.UtcNow))
                return;

            if (GetTimeRemaining() > TimeSpan.Zero)
                return;

            UserData.Data.magicStreakEventStartTimeTicks = 0;
            UserData.Data.magicStreakEventCompleted = false;
            UserData.Save();

            _remainingTime = TimeSpan.Zero;
        }

        /// <summary>
        /// Check if current time is within Friday 00:00 to Sunday 23:59 UTC
        /// </summary>
        private bool IsWithinActivationWindow()
        {
            DayOfWeek today = DateTime.UtcNow.DayOfWeek;
            return today == DayOfWeek.Friday || today == DayOfWeek.Saturday || today == DayOfWeek.Sunday;
        }

        /// <summary>
        /// Cổng "đang đứng ở level 30" chỉ dùng cho lần activate ĐẦU TIÊN của user
        /// (magicStreakActivationWeek == 0 = chưa từng activate). Từ lần sau trở đi event
        /// chỉ mở trong window Fri-Sun, tránh việc user dừng ở level 30 được activate
        /// vào giữa tuần mỗi tuần.
        /// </summary>
        private bool IsFirstTriggerAtLevel()
        {
            return UserLevel == TRIGGER_LEVEL && UserData.Data.magicStreakActivationWeek == 0;
        }

        /// <summary>
        /// Check if event was already activated in current ISO 8601 week
        /// </summary>
        private bool IsAlreadyActivatedThisWeek()
        {
            if (UserData.Data.magicStreakActivationWeek == 0)
                return false;

            int currentWeek = GetISOWeekNumber(DateTime.UtcNow);
            return UserData.Data.magicStreakActivationWeek == currentWeek;
        }

        /// <summary>
        /// Get ISO 8601 week number (year * 100 + week)
        /// </summary>
        private static int GetISOWeekNumber(DateTime date)
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;

            // Chuẩn ISO: tuần thuộc về năm chứa thứ Năm của tuần đó. Không dời về thứ Năm thì
            // 31/12 và 01/01 tuy cùng 1 tuần ISO lại sinh 2 key khác nhau -> user được activate
            // 2 lần trong cùng tuần bắc qua năm mới.
            DayOfWeek day = culture.Calendar.GetDayOfWeek(date);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
                date = date.AddDays(3);

            int week = culture.Calendar.GetWeekOfYear(date, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return date.Year * 100 + week;
        }

        private void StartEvent()
        {
            DateTime now = DateTime.UtcNow;
            DateTime eventEnd = CalculateEventEndTime(now);
            DateTime eventStart = eventEnd.AddHours(-EVENT_DURATION_HOURS);

            UserData.Data.magicStreakEventStartTimeTicks = eventStart.Ticks;
            UserData.Data.magicStreakCount = 1;
            UserData.Data.magicStreakProgress = 0;
            UserData.Data.magicStreakClaimedMilestones = 0;
            UserData.Data.magicStreakEventCompleted = false;
            UserData.Data.magicStreakActivationWeek = GetISOWeekNumber(now);
            UserData.Data.magicStreakIntroScrolled = false;
            UserData.Save();

            // Event mới reset progress về 0 → pending của event cũ không còn nghĩa lý.
            PendingProgress = 0;

            _analytics?.EventJoin(MagicStreakIds.Event);

            _remainingTime = GetTimeRemaining();

            // CheckEventExpired đã bị CancelInvoke ở lần event trước hết hạn → re-arm cho event mới.
            CancelInvoke(nameof(CheckEventExpired));
            InvokeRepeating(nameof(CheckEventExpired), 1, 1);

            PendingIntroPopup = true;
            RewardController.Reset();
        }

        /// <summary>
        /// Calculate event end time based on activation time:
        /// - If activated during Fri-Sun: end at Sunday 23:59:59 UTC
        /// - If activated outside Fri-Sun: end at now + 72h
        /// </summary>
        private DateTime CalculateEventEndTime(DateTime activationTime)
        {
            DayOfWeek today = activationTime.DayOfWeek;

            // Check if within Fri-Sun window
            if (today >= DayOfWeek.Friday || today <= DayOfWeek.Sunday)
            {
                // End this Sunday at 23:59:59
                int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)today + 7) % 7;
                if (daysUntilSunday == 0 && today != DayOfWeek.Sunday)
                    daysUntilSunday = 7;

                DateTime endDate = activationTime.AddDays(daysUntilSunday).Date;
                if (today == DayOfWeek.Sunday)
                    endDate = activationTime.Date;

                return endDate.AddDays(1).AddTicks(-1); // 23:59:59.9999999
            }
            else
            {
                // Outside Fri-Sun: end at now + 72h
                return activationTime.AddHours(EVENT_DURATION_HOURS);
            }
        }

        private void EndEvent()
        {
            UserData.Data.magicStreakEventCompleted = true;
            UserData.Data.magicStreakCount = 0;
            UserData.Save();

            PendingProgress = 0;

            _analytics?.EventComplete(MagicStreakIds.Event);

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
                return;

            int currentStreak = UserData.Data.magicStreakCount;
            int multiplier = GetMultiplier(currentStreak);

            UserData.Data.magicStreakProgress += multiplier;
            PendingProgress += multiplier;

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
