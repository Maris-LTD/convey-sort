namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakeProductEffect : IBattlePassProductEffect
    {
        public string ProductId { get; }
        public bool Allowed { get; set; } = true;
        public int Applied { get; private set; }

        public FakeProductEffect(string productId)
        {
            ProductId = productId;
        }

        public bool CanApply(BattlePassSaveData save, BattlePassConfig config) => Allowed;

        public bool Apply(BattlePassSaveData save, BattlePassConfig config)
        {
            if (!Allowed)
                return false;

            Applied++;
            return true;
        }
    }
}
