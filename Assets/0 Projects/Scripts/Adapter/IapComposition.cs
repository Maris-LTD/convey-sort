using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Iap;
using Games.Modules.Iap.UnityPurchasing;

namespace BallSort
{
    public class IapComposition
    {
        private IapStore _store;

        public void Register(IShopData shopData, IIapService iapService)
        {
            _store = new IapStore(CreateBackend(), new IapCatalogAdapter(shopData, iapService),
                new IapFulfillmentAdapter(), new IapPurchaseObserverAdapter());
            EjectService<IIapStore>.Register(_store);
            EjectService<IPurchaseRestorer>.Register(_store);
        }

        private static IIapBackend CreateBackend()
        {
            return new UnityIapBackend();
        }

        public void Start()
        {
            if (Global.AppBuildVariant.IapEnabled)
                _store?.Start();
        }

        public void Unregister()
        {
            _store?.Stop();
            _store = null;
            EjectService<IIapStore>.Unregister();
            EjectService<IPurchaseRestorer>.Unregister();
        }
    }
}
