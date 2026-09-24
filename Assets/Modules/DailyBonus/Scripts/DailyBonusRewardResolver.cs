using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Random = UnityEngine.Random;

namespace Games.Modules.DailyBonus
{
    public class DailyBonusRewardResolver
    {
        private readonly DailyBonusRewardRules _rules;

        [Inject] private readonly IGameCoinData _coinData;
        [Inject] private readonly IGameLiveData _liveData;
        [Inject] private readonly IGameBoosterData _boosterData;

        private int Life => _liveData?.Life ?? 0;
        private bool IsUnlimitedLife => _liveData?.IsUnlimitedLive ?? false;

        public DailyBonusRewardResolver(DailyBonusRewardRules rules)
        {
            _rules = rules ?? new DailyBonusRewardRules();
        }

        /// <param name="forceException">Debug: ép vào nhánh exception để test, không cần thoả điều kiện.</param>
        public List<RewardData> Resolve(bool isLoseCase, bool forceException = false)
        {
            int coin = _coinData?.Coin ?? 0;
            int totalBoosters = GetTotalBoosters();

            // Exception: spec §3 bắt buộc luôn có unlimited life -> nhánh này KHÔNG random.
            if (forceException || (isLoseCase && coin < _rules.ExceptionCoin && totalBoosters < _rules.ExceptionTotalBooster))
            {
                LogPick(coin, totalBoosters, "exception -> Live + booster/coin");

                var gifts = new List<RewardData> { UnlimitedLife() };
                if (TryFindBooster(amount => amount == 0, out var empty))
                {
                    gifts.Add(BoosterReward(empty));
                }
                else
                {
                    gifts.Add(RewardData.Coin(CoinToFloor(coin)));
                }

                return gifts;
            }
            
            // 1. Unlimit live: số live còn lại < 3.
            if (!IsUnlimitedLife && Life < _rules.LowLifeThreshold)
            {
                LogPick(coin, totalBoosters, $"rule 1: life < {_rules.LowLifeThreshold} -> Live");
                return One(UnlimitedLife());
            }

            // 2. Coin: coin < 900, lấy mức NHỎ NHẤT trong {100,200,300} sao cho coin sau khi nhận > 300.
            if (coin < _rules.LowCoinThreshold)
            {
                int amount = CoinToFloor(coin);
                LogPick(coin, totalBoosters, $"rule 2: coin < {_rules.LowCoinThreshold} -> Coin x{amount}");
                return One(RewardData.Coin(amount));
            }

            // 3. Booster: có loại nào đang hết.
            if (TryFindBooster(amount => amount == 0, out var emptyBooster))
            {
                LogPick(coin, totalBoosters, $"rule 3: {emptyBooster} = 0 -> booster");
                return One(BoosterReward(emptyBooster));
            }

            // 4. Booster: có loại nào đang có > 5.
            if (TryFindBooster(amount => amount > _rules.BoosterOverThreshold, out var overBooster))
            {
                LogPick(coin, totalBoosters, $"rule 4: {overBooster} > {_rules.BoosterOverThreshold} -> booster");
                return One(BoosterReward(overBooster));
            }

            // 5. Còn lại: unlimit live 15 hoặc 30 phút.
            LogPick(coin, totalBoosters, "rule 5: fallback -> Live");
            return One(UnlimitedLife());
        }

        /// <summary>Log để kiểm tra rule nào đã trúng khi QA.</summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void LogPick(int coin, int totalBoosters, string picked)
        {
            UnityEngine.Debug.Log(
                $"[DailyBonus] life={Life} unlimited={IsUnlimitedLife} " +
                $"coin={coin} totalBoosters={totalBoosters} => {picked}");
        }

        private RewardData UnlimitedLife()
        {
            int[] options = _rules.UnlimitedLifeMinutes;
            int minutes = options is { Length: > 0 } ? options[Random.Range(0, options.Length)] : 15;
            return RewardData.Live(minutes);
        }

        private int CoinToFloor(int currentCoin)
        {
            int[] steps = _rules.CoinSteps;
            if (steps == null || steps.Length == 0)
                return _rules.CoinFloor;

            foreach (int amount in steps)
            {
                if (currentCoin + amount > _rules.CoinFloor)
                    return amount;
            }

            return steps[steps.Length - 1];
        }

        private int GetTotalBoosters()
        {
            int total = 0;
            foreach (ItemType booster in _rules.BoosterItems)
                total += GetBoosterAmount(booster);
            return total;
        }

        private int GetBoosterAmount(ItemType booster)
        {
            return _boosterData?.GetAmount(booster) ?? 0;
        }

        // Random trong các booster thoả điều kiện, không lấy cái đầu danh sách.
        private bool TryFindBooster(Func<int, bool> predicate, out ItemType booster)
        {
            List<ItemType> matches = null;
            foreach (var type in _rules.BoosterItems)
            {
                if (!predicate(GetBoosterAmount(type)))
                    continue;

                matches ??= new List<ItemType>(_rules.BoosterItems.Length);
                matches.Add(type);
            }

            if (matches == null)
            {
                booster = default;
                return false;
            }

            booster = matches[Random.Range(0, matches.Count)];
            return true;
        }

        private RewardData BoosterReward(ItemType booster)
        {
            return new RewardData(booster, _rules.BoosterGiftAmount);
        }

        private static List<RewardData> One(RewardData reward) => new() { reward };
    }
}