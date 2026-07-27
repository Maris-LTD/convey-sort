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

        private static readonly BoosterType[] BoosterOrder =
        {
            BoosterType.Undo,
            BoosterType.Shuffle,
            BoosterType.AddSlot,
            BoosterType.RemoveColor
        };


        public List<RewardData> Resolve(bool isLoseCase)
        {
            int coin = UserData.Data.coin;
            int totalBoosters = GetTotalBoosters();

            // Exception 
            if (isLoseCase && coin < ExceptionCoin && totalBoosters < ExceptionTotalBooster)
            {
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

            if (!UserData.IsUnlimitedLife && UserData.Data.life < LowLifeThreshold)
                return One(UnlimitedLife());

            if (coin < LowCoinThreshold)
                return One(RewardData.Coin(CoinToFloor(coin)));

            if (TryFindBooster(amount => amount == 0, out var emptyBooster))
                return One(ToBoosterReward(emptyBooster));

            if (TryFindBooster(amount => amount > BoosterOverThreshold, out var booster))
                return One(ToBoosterReward(booster));

            return One(UnlimitedLife());
        }

        private static RewardData UnlimitedLife()
        {
            int minutes = Random.value < 0.5f ? 15 : 30;
            return RewardData.Live(minutes);
        }

        private static int CoinToFloor(int currentCoin)
        {
            foreach (int amount in new[] { 100, 200, 300 })
            {
                if (currentCoin + amount > CoinFloor)
                    return amount;
            }

            return 300;
        }

        private static int GetTotalBoosters()
        {
            int total = 0;
            foreach (BoosterType booster in BoosterOrder)
                total += UserData.GetBoosterAmount(booster);
            return total;
        }

        private static bool TryFindBooster(Func<int, bool> predicate, out BoosterType booster)
        {
            foreach (var type in BoosterOrder)
            {
                if (predicate(UserData.GetBoosterAmount(type)))
                {
                    booster = type;
                    return true;
                }
            }

            booster = default;
            return false;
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