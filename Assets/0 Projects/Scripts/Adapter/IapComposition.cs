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
            "H4sIAAAAAAAA/23QWwrDIBAF0BVNcSaa1NWIJBJCY1Py+nLx1dE+LEXw53D1zvTLdDcP298MGq0BL/ESgAChf0uXpMuiKkHJIVlSokLSCUlnpDqpOKlKUtVJzUmtX88mXZ1fTmfssH31QfghzFNgRoIGwrbbdXerEUlEBj5h83ae84/cppQhRu+G6fClD9fJKqNTmO06urIDVix8jRtqY3i05WFW+VkCKiAZjnmfvN3dv3lbAY2AjuJc5xTn4m6UrUndnm2Sa9S0AQAA";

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
