namespace Games.Modules.BattlePass
{
    public static class SpecialReward
    {
        public const int Stage = 0;

        public static bool IsShownAt(BattlePassConfig config, int stage) =>
            stage == Stage && config.IsValidStage(stage) && config.GetRewards(stage, BattlePassTrack.Premium).Count == 0;

        public static StageState GetState(BattlePassSaveData save) =>
            save.premium ? StageState.Claimed : StageState.RequiresPremium;
    }
}
