using System;

namespace Games.Modules.BattlePass
{
    public sealed class PremiumPassEffect : IBattlePassProductEffect
    {
        private readonly BattlePassLifecycle _lifecycle;

        public PremiumPassEffect(BattlePassLifecycle lifecycle)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
        }

        public string ProductId => BattlePassIds.PremiumProductId;

        public bool CanApply(BattlePassSaveData save, BattlePassConfig config) =>
            _lifecycle.IsActive(save) && !save.premium;

        public bool Apply(BattlePassSaveData save, BattlePassConfig config)
        {
            if (!CanApply(save, config))
                return false;

            save.premium = true;
            return true;
        }
    }
}
