using Electron.Eject;
using Games.Modules.Ads;

namespace BallSort
{
    public class AdsEntitlementAdapter : IAdsEntitlement
    {
        [Inject] private readonly IGamePurchasedData _purchasedData;

        public bool IsAdsRemoved => _purchasedData.IsRemoveAdsPurchased();
    }
}
