using System;
using Games.Core.Economy;

namespace Games.Modules.Leaderboard
{
    [Serializable]
    public class LeaderboardRewardData
    {
        public int rank;
        public int coin;
        public int liveHours;
        public int booster1;
        public int booster2;
        public int booster3;
        public int booster4;

        public LeaderboardRewardData()
        {
        }

        public LeaderboardRewardData(int rank, int coin, int liveHours, int booster1, int booster2, int booster3, int booster4)
        {
            this.rank = rank;
            this.coin = coin;
            this.liveHours = liveHours;
            this.booster1 = booster1;
            this.booster2 = booster2;
            this.booster3 = booster3;
            this.booster4 = booster4;
        }

        public RewardData[] ToRewardDataArray()
        {
            var rewards = new System.Collections.Generic.List<RewardData>();

            if (coin > 0)
                rewards.Add(RewardData.Coin(coin));

            if (liveHours > 0)
                rewards.Add(RewardData.Live(liveHours));

            if (booster1 > 0)
                rewards.Add(RewardData.Booster1(booster1));

            if (booster2 > 0)
                rewards.Add(new RewardData(ItemType.Booster2, booster2));

            if (booster3 > 0)
                rewards.Add(new RewardData(ItemType.Booster3, booster3));

            if (booster4 > 0)
                rewards.Add(new RewardData(ItemType.Booster4, booster4));

            return rewards.ToArray();
        }
    }
}
