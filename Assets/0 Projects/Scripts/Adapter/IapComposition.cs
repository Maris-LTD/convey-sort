using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Iap;
using Games.Modules.Iap.UnityPurchasing;

namespace BallSort
{
    public class IapComposition
    {
        private const string CatalogRemoteKey = "SHOP";

        private const string DefaultCatalog =
            "H4sIAAAAAAAA/23Q0W7DIAwF0C/yhB1oxtcglqIqGqwV0D7x8QWbbss0IeXl5MK1t+v+5W5++3TorAV86x8FCNC2b1mHrCLmIKg5pGdKHZDsQLKCdEwaTpqZNMek5aS1r2uH5pCuj+D8ufzqg/CHUKZAQYIFWqk+15CdGqIE+LSSfIzyIreZZYgxhfN+T7MP1xHV3alFny9h7oAVJ7/3DZ16+OLnxaz6ZwlogHS7x7onX8N/854ULApWah++1jh+KcXd+pC9z6ujDJDDY++Dc3kSWAY8AaJgh4XVAQAA";

        private readonly IapProductHandlerRegistry _productHandlers = new();
        private IapStore _store;

        public void Register()
        {
            _store = new IapStore(CreateBackend(), new RemoteIapCatalog(CatalogRemoteKey, DefaultCatalog),
                new IapFulfillmentAdapter(_productHandlers), new IapPurchaseObserverAdapter());
            EjectService<IIapStore>.Register(_store);
            EjectService<IPurchaseRestorer>.Register(_store);
            EjectService<IIapProductHandlerRegistry>.Register(_productHandlers);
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
            EjectService<IIapProductHandlerRegistry>.Unregister();
        }
    }
}
