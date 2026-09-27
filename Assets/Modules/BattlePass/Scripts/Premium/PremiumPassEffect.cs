using System;

namespace Games.Modules.BattlePass
{
    public sealed class PremiumPassEffect : IBattlePassProductEffect
    {
        private readonly BattlePassLifecycle _lifecycle;
        private readonly BattlePassPerks _perks;

        public PremiumPassEffect(BattlePassLifecycle lifecycle, BattlePassPerks perks)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
            _perks = perks ?? throw new ArgumentNullException(nameof(perks));
        }

        public string ProductId => BattlePassIds.PremiumProductId;

        public bool CanApply(BattlePassSaveData save, BattlePassConfig config) =>
            _lifecycle.IsActive(save) && !save.premium;

        public bool Apply(BattlePassSaveData save, BattlePassConfig config)
        {
            if (!CanApply(save, config))
                return false;

            save.premium = true;
            _perks.Sync(save);
            return true;
        }
    }
}
