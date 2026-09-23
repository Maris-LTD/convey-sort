using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Random = UnityEngine.Random;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusRewardResolver
    {
        private const int LowLifeThreshold = 3;
        private const int LowCoinThreshold = 900;
        private const int CoinFloor = 300;
        private const int BoosterOverThreshold = 5;
        private const int BoosterGiftAmount = 1;

        private const int ExceptionCoin = 300;
        private const int ExceptionTotalBooster = 2;

        private static readonly ItemType[] BoosterItems =
        {
            ItemType.Booster1,
            ItemType.Booster2,
            ItemType.Booster3,
            ItemType.Booster4
        };

        [Inject] private readonly IGameCoinData _coinData;
        [Inject] private readonly IGameLiveData _liveData;
        [Inject] private readonly IGameBoosterData _boosterData;

        private int Life => _liveData?.Life ?? 0;
        private bool IsUnlimitedLife => _liveData?.IsUnlimitedLive ?? false;

        /// <param name="forceException">Debug: ép vào nhánh exception để test, không cần thoả điều kiện.</param>
        public List<RewardData> Resolve(bool isLoseCase, bool forceException = false)
        {
            int coin = _coinData?.Coin ?? 0;
            int totalBoosters = GetTotalBoosters();

            // Exception: spec §3 bắt buộc luôn có unlimited life -> nhánh này KHÔNG random.
            if (forceException || (isLoseCase && coin < ExceptionCoin && totalBoosters < ExceptionTotalBooster))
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
            if (!IsUnlimitedLife && Life < LowLifeThreshold)
            {
                LogPick(coin, totalBoosters, $"rule 1: life < {LowLifeThreshold} -> Live");
                return One(UnlimitedLife());
            }

            // 2. Coin: coin < 900, lấy mức NHỎ NHẤT trong {100,200,300} sao cho coin sau khi nhận > 300.
            if (coin < LowCoinThreshold)
            {
                int amount = CoinToFloor(coin);
                LogPick(coin, totalBoosters, $"rule 2: coin < {LowCoinThreshold} -> Coin x{amount}");
                return One(RewardData.Coin(amount));
            }

            // 3. Booster: có loại nào đang hết.
            if (TryFindBooster(amount => amount == 0, out var emptyBooster))
            {
                LogPick(coin, totalBoosters, $"rule 3: {emptyBooster} = 0 -> booster");
                return One(BoosterReward(emptyBooster));
            }

            // 4. Booster: có loại nào đang có > 5.
            if (TryFindBooster(amount => amount > BoosterOverThreshold, out var overBooster))
            {
                LogPick(coin, totalBoosters, $"rule 4: {overBooster} > {BoosterOverThreshold} -> booster");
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

        private static RewardData UnlimitedLife()
        {
            int minutes = Random.value < 0.5f ? 15 : 30;
            return RewardData.Live(minutes);
        }

        private static readonly int[] CoinSteps = { 100, 200, 300 };

        private static int CoinToFloor(int currentCoin)
        {
            foreach (int amount in CoinSteps)
            {
                if (currentCoin + amount > CoinFloor)
                    return amount;
            }

            return 300;
        }

        private int GetTotalBoosters()
        {
            int total = 0;
            foreach (ItemType booster in BoosterItems)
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
            foreach (var type in BoosterItems)
            {
                if (!predicate(GetBoosterAmount(type)))
                    continue;

                matches ??= new List<ItemType>(BoosterItems.Length);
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

        private static RewardData BoosterReward(ItemType booster)
        {
            return new RewardData(booster, BoosterGiftAmount);
        }

        private static List<RewardData> One(RewardData reward) => new() { reward };
    }
}