namespace Games.Modules.BattlePass.Tests
{
    public sealed class FixedConfigSource : IBattlePassConfigSource
    {
        public BattlePassConfig Current { get; set; }

        public FixedConfigSource(BattlePassConfig current)
        {
            Current = current;
        }
    }
}
