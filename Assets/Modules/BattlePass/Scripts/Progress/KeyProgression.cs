using System;

namespace Games.Modules.BattlePass
{
    public static class KeyProgression
    {
        public static KeyProgressResult AddKeys(BattlePassSaveData save, BattlePassConfig config, int keys)
        {
            if (keys <= 0)
                return Reconcile(save, config);

            ClampAnchor(save, config);
            save.keysSinceAnchor = SaturatingAdd(save.keysSinceAnchor, keys);
            return Advance(save, config);
        }

        public static KeyProgressResult Reconcile(BattlePassSaveData save, BattlePassConfig config)
        {
            ClampAnchor(save, config);
            return Advance(save, config);
        }

        public static bool IsCompleted(BattlePassSaveData save, BattlePassConfig config) =>
            save.anchorStage >= config.StageCount;

        public static int CurrentStage(BattlePassSaveData save, BattlePassConfig config) =>
            Math.Min(Math.Max(0, save.anchorStage), config.StageCount);

        public static bool IsReached(BattlePassSaveData save, BattlePassConfig config, int stage) =>
            stage >= 0 && stage < CurrentStage(save, config);

        public static int KeysInStage(BattlePassSaveData save, BattlePassConfig config) =>
            IsCompleted(save, config) ? 0 : Math.Min(save.keysSinceAnchor, KeysNeeded(save, config));

        public static int KeysNeeded(BattlePassSaveData save, BattlePassConfig config) =>
            IsCompleted(save, config) ? 0 : config.GetStageCost(CurrentStage(save, config));

        public static int KeysToNextStage(BattlePassSaveData save, BattlePassConfig config) =>
            Math.Max(0, KeysNeeded(save, config) - KeysInStage(save, config));

        private static void ClampAnchor(BattlePassSaveData save, BattlePassConfig config)
        {
            save.anchorStage = Math.Min(Math.Max(0, save.anchorStage), config.StageCount);
            save.keysSinceAnchor = Math.Max(0, save.keysSinceAnchor);
            save.bankKeys = Math.Max(0, save.bankKeys);
        }

        private static KeyProgressResult Advance(BattlePassSaveData save, BattlePassConfig config)
        {
            int reached = 0;
            while (save.anchorStage < config.StageCount)
            {
                int cost = config.GetStageCost(save.anchorStage);
                if (save.keysSinceAnchor < cost)
                    break;

                save.keysSinceAnchor -= cost;
                save.anchorStage++;
                reached++;
            }

            if (save.anchorStage < config.StageCount || save.keysSinceAnchor == 0)
                return new KeyProgressResult(reached, 0, 0);

            int overflow = save.keysSinceAnchor;
            save.keysSinceAnchor = 0;
            if (!save.premium)
                return new KeyProgressResult(reached, 0, overflow);

            save.bankKeys = SaturatingAdd(save.bankKeys, overflow);
            return new KeyProgressResult(reached, overflow, 0);
        }

        private static int SaturatingAdd(int a, int b) => (int)Math.Min((long)a + b, int.MaxValue);
    }
}
