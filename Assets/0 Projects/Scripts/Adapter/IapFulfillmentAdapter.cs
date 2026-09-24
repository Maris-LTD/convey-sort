using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Modules.Iap;
using MNV;
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort
{
    public class IapFulfillmentAdapter : IIapFulfillment
    {
        [Inject] private readonly IIapStore _store;
        [Inject] private readonly IGameContextService _context;
        [Inject] private readonly IGamePurchasedData _purchases;

        public void Grant(string productId, IReadOnlyList<RewardData> rewards, string receipt, IapGrantReason reason)
        {
            if (_store == null || !_store.TryGetPack(productId, out IapPackInfo pack))
                return;

            if (rewards != null && rewards.Count > 0)
                RewardGranter.GrantAll(rewards, LoaGame.Source.Iap, addToCache: AddToCache(reason));

            _purchases?.RecordPurchase(productId, pack.Price, receipt);
        }

        private bool AddToCache(IapGrantReason reason)
        {
            if (reason == IapGrantReason.Restore)
                return false;

            return !_context?.IsInGame ?? false;
        }
    }
}
