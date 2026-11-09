using System;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace BallSort.Gameplay.FloatingChest
{
    public class FloatingChestService : IFloatingChestService
    {
        private const string SaveKey = "FloatingChest";

        private readonly FloatingChestConfig _config;
        private readonly IModuleSaveStore _store;
        private readonly IRewardGranter _granter;
        private readonly Func<DateTime> _nowUtcProvider;
        private readonly System.Random _rng;

        private FloatingChestSaveData _save;

        public FloatingChestService(
            FloatingChestConfig config = null,
            IModuleSaveStore store = null,
            IRewardGranter granter = null,
            Func<DateTime> nowUtcProvider = null,
            System.Random rng = null)
        {
            _config = config != null ? config : ScriptableObject.CreateInstance<FloatingChestConfig>();
            _store = store;
            _granter = granter;
            _nowUtcProvider = nowUtcProvider ?? (() => DateTime.UtcNow);
            _rng = rng ?? new System.Random();

            _save = _store != null ? _store.Load<FloatingChestSaveData>(SaveKey) : null;
            _save ??= new FloatingChestSaveData();
        }

        public int MaxClaimsPerDay => _config != null ? _config.MaxClaimsPerDay : 4;

        public float CooldownSeconds => _config != null ? _config.CooldownSeconds : 180f;

        public int ClaimsToday
        {
            get
            {
                CheckAndResetDaily(_nowUtcProvider());
                return _save.claimsToday;
            }
        }

        public int RemainingClaimsToday
        {
            get
            {
                CheckAndResetDaily(_nowUtcProvider());
                return Math.Max(0, MaxClaimsPerDay - _save.claimsToday);
            }
        }

        public float RemainingCooldownSeconds
        {
            get
            {
                DateTime now = _nowUtcProvider();
                if (now.Ticks < _save.nextAvailableUtcTicks)
                {
                    float remaining = (float)TimeSpan.FromTicks(_save.nextAvailableUtcTicks - now.Ticks).TotalSeconds;
                    return remaining > 0f ? remaining : 0f;
                }
                return 0f;
            }
        }

        public bool IsCooldownActive => RemainingCooldownSeconds > 0f;

        public bool CanShowChest
        {
            get
            {
                CheckAndResetDaily(_nowUtcProvider());
                return RemainingClaimsToday > 0 && !IsCooldownActive;
            }
        }

        public bool IsReadyToClaim => CanShowChest;

        public FloatingChestReward RollReward()
        {
            return _config != null ? _config.RollReward(_rng) : new FloatingChestReward(FloatingChestRewardType.Coin, 100);
        }

        public bool ClaimReward(FloatingChestReward reward)
        {
            DateTime now = _nowUtcProvider();
            CheckAndResetDaily(now);

            if (RemainingClaimsToday <= 0 || IsCooldownActive)
                return false;

            _save.claimsToday++;
            _save.nextAvailableUtcTicks = now.AddSeconds(CooldownSeconds).Ticks;
            Save();

            GrantReward(reward);
            return true;
        }

        public bool TryClaimChestReward(out FloatingChestReward reward)
        {
            DateTime now = _nowUtcProvider();
            CheckAndResetDaily(now);

            if (!CanShowChest)
            {
                reward = default;
                return false;
            }

            reward = RollReward();
            return ClaimReward(reward);
        }

        public bool TryClaimChestReward()
        {
            return TryClaimChestReward(out _);
        }

        private void CheckAndResetDaily(DateTime nowUtc)
        {
            string todayIso = nowUtc.ToString("yyyy-MM-dd");
            if (_save.lastClaimDate != todayIso)
            {
                _save.lastClaimDate = todayIso;
                _save.claimsToday = 0;
                Save();
            }
        }

        private void GrantReward(FloatingChestReward reward)
        {
            if (_granter == null)
                return;

            RewardData data = reward.type switch
            {
                FloatingChestRewardType.Coin => RewardData.Coin(reward.amount),
                FloatingChestRewardType.AddSlot => RewardData.Booster3(reward.amount),
                FloatingChestRewardType.RemoveColor => RewardData.Booster4(reward.amount),
                FloatingChestRewardType.Live => RewardData.Live(reward.amount),
                _ => RewardData.Coin(reward.amount)
            };

            _granter.GrantAll(new[] { data }, "HomeFloatingChest");
        }

        private void Save()
        {
            _store?.Save(SaveKey, _save);
        }
    }
}
