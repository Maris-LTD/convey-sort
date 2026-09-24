using System.Collections.Generic;
using BallSort.OutGame;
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
        [Inject] private readonly IIapService _iapService;
        [Inject] private readonly IGameContextService _context;

        public void Grant(string productId, IReadOnlyList<RewardData> rewards, string receipt, IapGrantReason reason)
        {
            BundleDetail bundle = _iapService.GetBundle(productId);
            if (bundle == null)
                return;

            if (reason == IapGrantReason.OwnedSync)
            {
                if (UserData.Data == null)
                    return;

                UserData.Data.productBuyeds ??= new List<ProductBuyed>();
            }

            if (rewards != null && rewards.Count > 0)
                RewardGranter.GrantAll(rewards, LoaGame.Source.Iap, addToCache: AddToCache(reason));

            UserData.AddProductBuyed(productId, bundle.price, 1, receipt, bundle.GetEV());
        }

        private bool AddToCache(IapGrantReason reason)
        {
            if (reason == IapGrantReason.Restore)
                return false;

            return !_context?.IsInGame ?? false;
        }
    }
}
