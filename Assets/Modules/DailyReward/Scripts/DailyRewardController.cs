using System;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.DailyReward
{
    public class DailyRewardController : IDailyRewardController
    {
        private readonly DailyRewardConfig _config;
        private readonly IModuleSaveStore _store;
        private readonly IRewardGranter _granter;
        private readonly Func<DateTime> _nowUtc;

        private DailyRewardSaveData _save;

        public DailyRewardController(
            DailyRewardConfig config,
            IModuleSaveStore store,
            Func<DateTime> nowUtc,
            IRewardGranter granter = null)
        {
            _config = config;
            _store = store;
            _nowUtc = nowUtc;
            _granter = granter;
            _save = Load();
        }

        public int GetCycleDays() => _config != null ? _config.CycleDays : 7;

        public int GetStartAtLevel() => _config != null ? _config.StartAtLevel : 1;

        public int GetCurrentDayIndex()
        {
            int cycleDays = GetCycleDays();
            int claimedDays = GetClaimedDaysInCycle();

            if (HasClaimedToday())
                return Math.Min(Math.Max(claimedDays - 1, 0), cycleDays - 1);

            return claimedDays % cycleDays;
        }

        public DailyRewardDayState GetDayState(int dayIndex)
        {
            int cycleDays = GetCycleDays();
            if (dayIndex < 0 || dayIndex >= cycleDays)
                return DailyRewardDayState.Locked;

            int currentDay = GetCurrentDayIndex();

            if (dayIndex < currentDay)
                return DailyRewardDayState.Claimed;

            if (dayIndex > currentDay)
                return DailyRewardDayState.Locked;

            return HasClaimedToday() ? DailyRewardDayState.Claimed : DailyRewardDayState.Claimable;
        }

        public DailyRewardEntry GetReward(int dayIndex)
        {
            if (_config == null || _config.Rewards == null)
                return null;

            if (dayIndex < 0 || dayIndex >= _config.Rewards.Count)
                return null;

            return _config.Rewards[dayIndex];
        }

        public bool CanClaimToday()
        {
            _save = Load();
            return !HasClaimedToday();
        }

        public bool HasAutoShownToday()
        {
            _save = Load();
            return IsSameOrFutureLocalDate(_save.lastAutoShowUtcTicks);
        }

        public void MarkAutoShownToday()
        {
            _save = Load();
            DateTime nowUtc = _nowUtc();
            _save.lastAutoShowUtcTicks = nowUtc.Ticks;
            _store?.Save(DailyRewardIds.ModuleId, _save);
        }

        public bool TryClaim() => TryClaim(1);

        public bool TryClaimDouble() => TryClaim(2);

        public bool TryClaim(int multiplier)
        {
            if (multiplier < 1)
                multiplier = 1;

            _save = Load();

            if (!CanClaimToday())
                return false;

            int cycleDays = GetCycleDays();
            int claimedDays = GetClaimedDaysInCycle();
            if (claimedDays >= cycleDays)
                claimedDays = 0;

            int dayIndex = claimedDays;
            var rewards = new System.Collections.Generic.List<RewardData>();
            if (!TryGetValidRewards(dayIndex, multiplier, rewards))
                return false;

            DateTime nowUtc = _nowUtc();
            if (claimedDays == 0)
                _save.cycleStartUtcTicks = nowUtc.Ticks;

            _save.claimedDays = claimedDays + 1;
            _save.lastClaimUtcTicks = nowUtc.Ticks;
            _store.Save(DailyRewardIds.ModuleId, _save);

            try
            {
                _granter?.GrantAll(rewards.ToArray(), DailyRewardIds.Source);
            }
            catch (Exception)
            {
            }

            return true;
        }

        private bool TryGetValidRewards(int dayIndex, int multiplier, System.Collections.Generic.List<RewardData> rewards)
        {
            DailyRewardEntry entry = GetReward(dayIndex);
            if (entry == null || entry.amount <= 0)
                return false;

            if (!Enum.IsDefined(typeof(ItemType), entry.itemType))
                return false;

            rewards.Add(new RewardData(entry.itemType, entry.amount * multiplier));

            if (entry.extraRewards != null)
            {
                for (int i = 0; i < entry.extraRewards.Count; i++)
                {
                    DailyRewardBundleItem extra = entry.extraRewards[i];
                    if (extra == null || extra.amount <= 0 || !Enum.IsDefined(typeof(ItemType), extra.itemType))
                        continue;
                    rewards.Add(new RewardData(extra.itemType, extra.amount * multiplier));
                }
            }

            return true;
        }

        private bool HasClaimedToday() => IsSameOrFutureLocalDate(_save.lastClaimUtcTicks);

        private bool IsSameOrFutureLocalDate(long utcTicks)
        {
            if (utcTicks <= 0)
                return false;

            DateTime lastLocal = new DateTime(utcTicks, DateTimeKind.Utc).ToLocalTime();
            DateTime nowLocal = DateTime.SpecifyKind(_nowUtc(), DateTimeKind.Utc).ToLocalTime();

            if (nowLocal < lastLocal)
                return true;

            return nowLocal.Date == lastLocal.Date;
        }

        private int GetClaimedDaysInCycle()
        {
            int claimedDays = _save.claimedDays;

            if (claimedDays < 0)
                claimedDays = 0;

            return Math.Min(claimedDays, GetCycleDays());
        }

        private DailyRewardSaveData Load() =>
            _store != null
                ? _store.Load<DailyRewardSaveData>(DailyRewardIds.ModuleId) ?? new DailyRewardSaveData()
                : _save ?? new DailyRewardSaveData();
    }
}
