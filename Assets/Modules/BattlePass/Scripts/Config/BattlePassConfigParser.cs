using System;

namespace Games.Modules.BattlePass
{
    public static class BattlePassConfigParser
    {
        public const int DifficultyCount = 3;

        public static BattlePassConfig Parse(int unlockLevel, string levelKeys, string stageCosts, string coinBank,
            string rewards)
        {
            return new BattlePassConfig(
                ParseUnlockLevel(unlockLevel),
                ParseLevelKeys(levelKeys),
                ParseStageCosts(stageCosts),
                ParseCoinBank(coinBank),
                ParseRewards(rewards));
        }

        public static BattlePassConfig CreateDefault()
        {
            return Parse(
                BattlePassConfigDefaults.UnlockLevel,
                BattlePassConfigDefaults.LevelKeys,
                BattlePassConfigDefaults.StageCosts,
                BattlePassConfigDefaults.CoinBank,
                BattlePassConfigDefaults.Rewards);
        }

        public static int ParseUnlockLevel(int raw) => raw > 0 ? raw : BattlePassConfigDefaults.UnlockLevel;

        public static int[] ParseLevelKeys(string raw) =>
            TryParseLevelKeys(raw, out int[] keys)
                ? keys
                : ParseDefault<int[]>(BattlePassConfigDefaults.LevelKeys, TryParseLevelKeys);

        public static int[] ParseStageCosts(string raw) =>
            TryParseStageCosts(raw, out int[] costs)
                ? costs
                : ParseDefault<int[]>(BattlePassConfigDefaults.StageCosts, TryParseStageCosts);

        public static BattlePassCoinBank ParseCoinBank(string raw) =>
            TryParseCoinBank(raw, out BattlePassCoinBank bank)
                ? bank
                : ParseDefault<BattlePassCoinBank>(BattlePassConfigDefaults.CoinBank, TryParseCoinBank);

        public static BattlePassStageRewards[] ParseRewards(string raw) =>
            BattlePassRewardCodec.TryDecode(raw, out BattlePassStageRewards[] stages)
                ? stages
                : ParseDefault<BattlePassStageRewards[]>(BattlePassConfigDefaults.Rewards, BattlePassRewardCodec.TryDecode);

        public static bool TryParseLevelKeys(string raw, out int[] keys)
        {
            keys = null;
            if (!CsvIntParser.TryParseRequired(raw, out int[] values) || values.Length < DifficultyCount)
                return false;

            keys = new int[DifficultyCount];
            Array.Copy(values, keys, DifficultyCount);
            return true;
        }

        public static bool TryParseStageCosts(string raw, out int[] costs)
        {
            costs = null;
            if (!CsvIntParser.TryParseRequired(raw, out int[] values))
                return false;

            for (int stage = 0; stage < values.Length; stage++)
            {
                if (values[stage] < MinStageCost(stage))
                    return false;
            }

            costs = values;
            return true;
        }

        private static int MinStageCost(int stage) => stage == SpecialReward.Stage ? 0 : 1;

        public static bool TryParseCoinBank(string raw, out BattlePassCoinBank bank)
        {
            bank = default;
            if (!CsvIntParser.TryParseRequired(raw, out int[] values) || values.Length < 2)
                return false;

            var parsed = new BattlePassCoinBank(values[0], values[1]);
            if (!parsed.IsValid)
                return false;

            bank = parsed;
            return true;
        }

        private delegate bool TryParser<T>(string raw, out T value);

        private static T ParseDefault<T>(string defaultRaw, TryParser<T> parser)
        {
            parser(defaultRaw, out T value);
            return value;
        }
    }
}
