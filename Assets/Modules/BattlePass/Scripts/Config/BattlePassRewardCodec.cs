using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public static class BattlePassRewardCodec
    {
        public const char StageSeparator = '|';
        public const char TrackSeparator = '/';

        private static readonly ItemType[] Columns =
        {
            ItemType.Coin,
            ItemType.Live,
            ItemType.Booster1,
            ItemType.Booster2,
            ItemType.Booster3,
            ItemType.Booster4
        };

        public static int ColumnCount => Columns.Length;

        public static bool TryDecode(string raw, out BattlePassStageRewards[] stages)
        {
            stages = null;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            string[] stageTokens = raw.Split(StageSeparator);
            var result = new BattlePassStageRewards[stageTokens.Length];
            for (int i = 0; i < stageTokens.Length; i++)
            {
                if (!TryDecodeStage(stageTokens[i], out result[i]))
                    return false;
            }

            stages = result;
            return true;
        }

        private static bool TryDecodeStage(string token, out BattlePassStageRewards stage)
        {
            stage = null;
            string[] tracks = token.Split(TrackSeparator);
            if (tracks.Length > 2)
                return false;

            if (!TryDecodeTrack(tracks[0], out RewardData[] free))
                return false;

            RewardData[] premium = Array.Empty<RewardData>();
            if (tracks.Length == 2 && !TryDecodeTrack(tracks[1], out premium))
                return false;

            stage = free.Length == 0 && premium.Length == 0
                ? BattlePassStageRewards.Empty
                : new BattlePassStageRewards(free, premium);
            return true;
        }

        private static bool TryDecodeTrack(string token, out RewardData[] rewards)
        {
            rewards = null;
            string[] cells = token.Split(CsvIntParser.Separator);
            int count = Math.Min(cells.Length, Columns.Length);
            var result = new List<RewardData>(count);
            for (int i = 0; i < count; i++)
            {
                if (!CsvIntParser.TryParseCell(cells[i], out int? amount))
                    return false;

                if (amount > 0)
                    result.Add(new RewardData(Columns[i], amount.Value));
            }

            rewards = result.ToArray();
            return true;
        }
    }
}
