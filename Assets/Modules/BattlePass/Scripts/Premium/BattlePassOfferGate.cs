using System;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassOfferGate : IBattlePassOfferGate
    {
        private readonly BattlePassSession _session;
        private readonly BattlePassProductRouter _router;

        public BattlePassOfferGate(BattlePassSession session, BattlePassProductRouter router)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _router = router ?? throw new ArgumentNullException(nameof(router));
        }

        public bool CanOfferPremium => _router.CanPurchase(BattlePassIds.PremiumProductId);

        public event Action Changed
        {
            add => _session.Changed += value;
            remove => _session.Changed -= value;
        }
    }
}
