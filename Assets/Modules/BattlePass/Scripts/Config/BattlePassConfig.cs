using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassConfig
    {
        private readonly int[] _levelKeys;
        private readonly int[] _stageCosts;
        private readonly BattlePassStageRewards[] _rewards;

        public int UnlockLevel { get; }
        public BattlePassCoinBank CoinBank { get; }
        public int StageCount => _stageCosts.Length;

        public BattlePassConfig(int unlockLevel, int[] levelKeys, int[] stageCosts, BattlePassCoinBank coinBank,
            BattlePassStageRewards[] rewards)
        {
            UnlockLevel = unlockLevel;
            CoinBank = coinBank;
            _levelKeys = Copy(levelKeys);
            _stageCosts = Copy(stageCosts);
            _rewards = AlignRewards(rewards, _stageCosts.Length);
        }

        public bool IsValidStage(int stage) => stage >= 0 && stage < _stageCosts.Length;

        public int GetStageCost(int stage) => IsValidStage(stage) ? _stageCosts[stage] : 0;

        public int KeysFor(int difficulty) =>
            difficulty >= 0 && difficulty < _levelKeys.Length ? _levelKeys[difficulty] : 0;

        public BattlePassStageRewards GetStageRewards(int stage) =>
            IsValidStage(stage) ? _rewards[stage] : BattlePassStageRewards.Empty;

        public IReadOnlyList<RewardData> GetRewards(int stage, BattlePassTrack track) =>
            GetStageRewards(stage).Get(track);

        private static int[] Copy(int[] source)
        {
            if (source == null || source.Length == 0)
                return Array.Empty<int>();

            var copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        private static BattlePassStageRewards[] AlignRewards(BattlePassStageRewards[] source, int stageCount)
        {
            var aligned = new BattlePassStageRewards[stageCount];
            int sourceCount = source?.Length ?? 0;
            for (int i = 0; i < stageCount; i++)
                aligned[i] = i < sourceCount && source[i] != null ? source[i] : BattlePassStageRewards.Empty;

            return aligned;
        }
    }
}
