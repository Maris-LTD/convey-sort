namespace Games.Modules.BattlePass
{
    public interface IBattlePassProductEffect
    {
        string ProductId { get; }
        bool CanApply(BattlePassSaveData save, BattlePassConfig config);
        bool Apply(BattlePassSaveData save, BattlePassConfig config);
    }
}
