using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassStageRewards
    {
        private static readonly RewardData[] None = Array.Empty<RewardData>();

        public static readonly BattlePassStageRewards Empty = new(None, None);

        public IReadOnlyList<RewardData> Free { get; }
        public IReadOnlyList<RewardData> Premium { get; }

        public BattlePassStageRewards(IReadOnlyList<RewardData> free, IReadOnlyList<RewardData> premium)
        {
            Free = free ?? None;
            Premium = premium ?? None;
        }

        public bool IsEmpty => Free.Count == 0 && Premium.Count == 0;

        public IReadOnlyList<RewardData> Get(BattlePassTrack track) =>
            track == BattlePassTrack.Premium ? Premium : Free;
    }
}
