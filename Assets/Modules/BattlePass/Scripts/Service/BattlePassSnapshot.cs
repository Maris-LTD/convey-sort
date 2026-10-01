using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassSnapshot
    {
        public BattlePassState State { get; }
        public int SeasonId { get; }
        public TimeSpan Remaining { get; }
        public int StageCount { get; }
        public int CurrentStage { get; }
        public int KeysInStage { get; }
        public int KeysNeeded { get; }
        public bool IsCompleted { get; }
        public IReadOnlyList<RewardData> CurrentFreeRewards { get; }
        public IReadOnlyList<RewardData> CurrentPremiumRewards { get; }
        public int ClaimableCount { get; }
        public bool IsPremium { get; }
        public int BankKeys { get; }
        public int BankCoins { get; }
        public int BankKeysPerPayout { get; }

        private BattlePassSnapshot(BattlePassState state, BattlePassSaveData save, BattlePassConfig config,
            TimeSpan remaining, bool isActive)
        {
            State = state;
            SeasonId = save.seasonId;
            Remaining = remaining;
            StageCount = config.StageCount;
            CurrentStage = KeyProgression.CurrentStage(save, config);
            KeysInStage = KeyProgression.KeysInStage(save, config);
            KeysNeeded = KeyProgression.KeysNeeded(save, config);
            IsCompleted = KeyProgression.IsCompleted(save, config);
            CurrentFreeRewards = config.GetRewards(CurrentStage, BattlePassTrack.Free);
            CurrentPremiumRewards = config.GetRewards(CurrentStage, BattlePassTrack.Premium);
            ClaimableCount = isActive ? StageClaims.ClaimableCount(save, config) : 0;
            IsPremium = isActive && save.premium;
            BankKeys = IsPremium ? save.bankKeys : 0;
            BankCoins = config.CoinBank.CoinsFor(BankKeys);
            BankKeysPerPayout = config.CoinBank.KeysPerPayout;
        }

        public static BattlePassSnapshot Create(BattlePassState state, BattlePassSaveData save,
            BattlePassConfig config, TimeSpan remaining) =>
            new(state, save, config, remaining, state == BattlePassState.Active);
    }
}
