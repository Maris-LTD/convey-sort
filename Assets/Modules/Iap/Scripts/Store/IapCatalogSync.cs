using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.Iap
{
    internal sealed class IapCatalogSync
    {
        private const int CatalogWaitFrames = 300;

        private readonly IIapBackend _backend;
        private readonly IIapCatalog _catalog;
        private int _fetchedVersion = -1;

        public IapCatalogSync(IIapBackend backend, IIapCatalog catalog)
        {
            _backend = backend;
            _catalog = catalog;
        }

        public void Start()
        {
            _backend.Connected += OnConnected;
            _catalog.Changed += OnCatalogChanged;
        }

        public void Stop()
        {
            _backend.Connected -= OnConnected;
            _catalog.Changed -= OnCatalogChanged;
        }

        private void OnConnected()
        {
            _fetchedVersion = _catalog.Version;
            FetchAsync().Forget();
        }

        private void OnCatalogChanged()
        {
            if (_fetchedVersion < 0)
                return;

            int version = _catalog.Version;
            if (version == _fetchedVersion)
                return;

            _fetchedVersion = version;
            FetchAsync().Forget();
        }

        private async UniTaskVoid FetchAsync()
        {
            // iOS bắn OnStoreConnected ĐỒNG BỘ ngay trong Connect() (AppleStoreImpl.Connect), sớm hơn
            // Android rất nhiều — IIapService có thể còn chưa register. Đọc bundle thẳng trong callback
            // thì NRE bị catch của InitializePurchasing nuốt và FetchProducts không bao giờ chạy.
            int waited = 0;
            while (!HasProducts() && waited++ < CatalogWaitFrames)
                await UniTask.Yield();

            if (!HasProducts())
            {
                Debug.LogError("[IAPManager] IIapCatalog has no product after wait - shop disabled");
                return;
            }

            List<IapProductDefinition> definitions = BuildDefinitions();
            Debug.Log($"[IAPManager] Fetching {definitions.Count} products");
            _backend.FetchProducts(definitions);
        }

        private bool HasProducts()
        {
            IReadOnlyList<string> ids = _catalog.ProductIds;
            return ids != null && ids.Count > 0;
        }

        // Cờ oneTime của config SHOP là nguồn sự thật cho product type: đổi cờ ở remote config là
        // đổi cả cách store xử lý. Register sai thành Consumable thì ConfirmPurchase consume token
        // -> store thôi báo owned -> quyền remove_ads/starter chết theo PlayerPrefs.
        private List<IapProductDefinition> BuildDefinitions()
        {
            IReadOnlyList<string> ids = _catalog.ProductIds;
            var definitions = new List<IapProductDefinition>(ids.Count);
            foreach (string productId in ids)
            {
                bool oneTime = _catalog.TryGetPack(productId, out IapPackInfo pack) && pack.OneTime;
                definitions.Add(new IapProductDefinition(productId, oneTime));
            }

            return definitions;
        }
    }
}
