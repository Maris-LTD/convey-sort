using System;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.DailyBonus
{
    [Serializable]
    public class DailyBonusRewardRules
    {
        [SerializeField] private int lowLifeThreshold = 3;
        [SerializeField] private int lowCoinThreshold = 900;
        [SerializeField] private int coinFloor = 300;
        [SerializeField] private int[] coinSteps = { 100, 200, 300 };
        [SerializeField] private int boosterOverThreshold = 5;
        [SerializeField] private int boosterGiftAmount = 1;
        [SerializeField] private int exceptionCoin = 300;
        [SerializeField] private int exceptionTotalBooster = 2;
        [SerializeField] private int[] unlimitedLifeMinutes = { 15, 30 };
        [SerializeField] private ItemType[] boosterItems =
            { ItemType.Booster1, ItemType.Booster2, ItemType.Booster3, ItemType.Booster4 };

        public int LowLifeThreshold => lowLifeThreshold;
        public int LowCoinThreshold => lowCoinThreshold;
        public int CoinFloor => coinFloor;
        public int[] CoinSteps => coinSteps;
        public int BoosterOverThreshold => boosterOverThreshold;
        public int BoosterGiftAmount => boosterGiftAmount;
        public int ExceptionCoin => exceptionCoin;
        public int ExceptionTotalBooster => exceptionTotalBooster;
        public int[] UnlimitedLifeMinutes => unlimitedLifeMinutes;
        public ItemType[] BoosterItems => boosterItems;
    }
}
