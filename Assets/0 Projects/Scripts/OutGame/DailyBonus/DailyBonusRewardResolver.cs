using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using MNV;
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

        private static readonly BoosterType[] BoosterTypes =
        {
            BoosterType.Undo,
            BoosterType.Shuffle,
            BoosterType.AddSlot,
            BoosterType.RemoveColor
        };


        /// <param name="forceException">Debug: ép vào nhánh exception để test, không cần thoả điều kiện.</param>
        public List<RewardData> Resolve(bool isLoseCase, bool forceException = false)
        {
            int coin = UserData.Data.coin;
            int totalBoosters = GetTotalBoosters();

            // Exception: spec §3 bắt buộc luôn có unlimited life -> nhánh này KHÔNG random.
            if (forceException || (isLoseCase && coin < ExceptionCoin && totalBoosters < ExceptionTotalBooster))
            {
                LogPick(coin, totalBoosters, 0, "exception -> Live + booster/coin");

                var gifts = new List<RewardData> { UnlimitedLife() };
                if (TryFindBooster(amount => amount == 0, out var empty))
                {
                    gifts.Add(ToBoosterReward(empty));
                }
                else
                {
                    gifts.Add(RewardData.Coin(CoinToFloor(coin)));
                }

                return gifts;
            }

            // Gom TẤT CẢ điều kiện đang thoả rồi random 1 cái. Duyệt theo thứ tự sẽ luôn
            // trả về rule đứng đầu -> quà bị lặp, không tự nhiên.
            var candidates = new List<RewardData>(4);

            if (!UserData.IsUnlimitedLife && UserData.Data.life < LowLifeThreshold)
                candidates.Add(UnlimitedLife());

            if (coin < LowCoinThreshold)
                candidates.Add(RewardData.Coin(CoinToFloor(coin)));

            if (TryFindBooster(amount => amount == 0, out var emptyBooster))
                candidates.Add(ToBoosterReward(emptyBooster));

            if (TryFindBooster(amount => amount > BoosterOverThreshold, out var booster))
                candidates.Add(ToBoosterReward(booster));

            if (candidates.Count == 0)
            {
                // Spec: "Còn lại : unlimit live 15 hoặc 30 phút"
                LogPick(coin, totalBoosters, 0, "fallback -> Live");
                return One(UnlimitedLife());
            }

            RewardData picked = candidates[Random.Range(0, candidates.Count)];
            LogPick(coin, totalBoosters, candidates.Count, $"{picked.itemType} x{picked.amount}");
            return One(picked);
        }

        /// <summary>Log để kiểm tra quà có random thật hay chỉ có đúng 1 điều kiện thoả.</summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void LogPick(int coin, int totalBoosters, int candidateCount, string picked)
        {
            UnityEngine.Debug.Log(
                $"[DailyBonus] life={UserData.Data.life} unlimited={UserData.IsUnlimitedLife} " +
                $"coin={coin} totalBoosters={totalBoosters} | candidates={candidateCount} => {picked}");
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

        private static int GetTotalBoosters()
        {
            int total = 0;
            foreach (BoosterType booster in BoosterTypes)
                total += UserData.GetBoosterAmount(booster);
            return total;
        }

        // Random trong các booster thoả điều kiện, không lấy cái đầu danh sách.
        private static bool TryFindBooster(Func<int, bool> predicate, out BoosterType booster)
        {
            List<BoosterType> matches = null;
            foreach (var type in BoosterTypes)
            {
                if (!predicate(UserData.GetBoosterAmount(type)))
                    continue;

                matches ??= new List<BoosterType>(BoosterTypes.Length);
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

        private static RewardData ToBoosterReward(BoosterType booster)
        {
            return booster switch
            {
                BoosterType.Undo => RewardData.Booster1(BoosterGiftAmount),
                BoosterType.Shuffle => RewardData.Booster2(BoosterGiftAmount),
                BoosterType.AddSlot => RewardData.Booster3(BoosterGiftAmount),
                BoosterType.RemoveColor => RewardData.Booster4(BoosterGiftAmount),
                _ => RewardData.Booster1(BoosterGiftAmount)
            };
        }

        private static List<RewardData> One(RewardData reward) => new() { reward };
    }
}