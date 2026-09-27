using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public sealed class SeasonSettlementResult
    {
        public static readonly SeasonSettlementResult None =
            new(BattlePassSeason.None, Array.Empty<RewardData>(), 0, 0);

        public int SeasonId { get; }
        public IReadOnlyList<RewardData> UnclaimedRewards { get; }
        public int BankKeys { get; }
        public int BankCoins { get; }

        public SeasonSettlementResult(int seasonId, IReadOnlyList<RewardData> unclaimedRewards, int bankKeys,
            int bankCoins)
        {
            SeasonId = seasonId;
            UnclaimedRewards = unclaimedRewards ?? Array.Empty<RewardData>();
            BankKeys = Math.Max(0, bankKeys);
            BankCoins = Math.Max(0, bankCoins);
        }

        public bool HasSeason => SeasonId != BattlePassSeason.None;
        public bool HasUnclaimedRewards => UnclaimedRewards.Count > 0;
        public bool HasBankCoins => BankCoins > 0;
        public bool IsEmpty => !HasUnclaimedRewards && !HasBankCoins;

        public List<RewardData> CollectGrant()
        {
            var rewards = new List<RewardData>(UnclaimedRewards);
            if (HasBankCoins)
                rewards.Add(RewardData.Coin(BankCoins));

            return RewardMerger.Merge(rewards);
        }
    }
}
