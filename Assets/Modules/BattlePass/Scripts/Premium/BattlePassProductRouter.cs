using System;
using System.Collections.Generic;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassProductRouter : IIapProductHandler
    {
        private readonly BattlePassSession _session;
        private readonly Dictionary<string, IBattlePassProductEffect> _effects = new();

        public BattlePassProductRouter(BattlePassSession session, params IBattlePassProductEffect[] effects)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            foreach (IBattlePassProductEffect effect in effects ?? Array.Empty<IBattlePassProductEffect>())
            {
                if (effect != null)
                    _effects.Add(effect.ProductId, effect);
            }
        }

        public bool Handles(string productId) => productId != null && _effects.ContainsKey(productId);

        public bool CanPurchase(string productId) =>
            TryGetEffect(productId, out IBattlePassProductEffect effect) &&
            effect.CanApply(_session.Save, _session.Config);

        public void OnPurchased(string productId)
        {
            if (!TryGetEffect(productId, out IBattlePassProductEffect effect))
                return;

            if (effect.Apply(_session.Save, _session.Config))
                _session.Commit();
        }

        private bool TryGetEffect(string productId, out IBattlePassProductEffect effect)
        {
            effect = null;
            return productId != null && _effects.TryGetValue(productId, out effect);
        }
    }
}
