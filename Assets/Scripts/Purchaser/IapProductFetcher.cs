using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine;
using UnityEngine.Purchasing;

namespace MNV
{
    // Register + fetch product catalog kèm retry. Đây là mắt chết người nhất của luồng mua: fetch fail
    // là cả session không mua được, mà shop vẫn hiện giá fallback nên nhìn UI không thấy gì sai.
    public class IapProductFetcher
    {
        private const int MaxRetries = 3;
        private const int ServiceWaitFrames = 300;

        private readonly MonoBehaviour _runner;
        private readonly StoreController _store;
        private int _retries;
        private HashSet<string> _lastFailedIds;

        public bool Fetched { get; private set; }

        public IapProductFetcher(MonoBehaviour runner, StoreController store)
        {
            _runner = runner;
            _store = store;
        }

        public void Fetch() => _runner.StartCoroutine(FetchRoutine());

        private IEnumerator FetchRoutine()
        {
            // iOS bắn OnStoreConnected ĐỒNG BỘ ngay trong Connect() (AppleStoreImpl.Connect), sớm hơn
            // Android rất nhiều — IIapService có thể còn chưa register. Đọc bundle thẳng trong callback
            // thì NRE bị catch của InitializePurchasing nuốt và FetchProducts không bao giờ chạy.
            var waited = 0;
            while (GetBundles() == null && waited++ < ServiceWaitFrames)
                yield return null;

            var bundles = GetBundles();
            if (bundles == null)
            {
                Debug.LogError("[IAPManager] IIapService has no bundle after wait - shop disabled");
                yield break;
            }

            // Cờ oneTime của config SHOP là nguồn sự thật cho product type: đổi cờ ở remote config là
            // đổi cả cách store xử lý. Register sai thành Consumable thì ConfirmPurchase consume token
            // -> store thôi báo owned -> quyền remove_ads/starter chết theo PlayerPrefs.
            var definitions = bundles
                .Select(bundle => new ProductDefinition(
                    bundle.productId,
                    bundle.oneTime ? ProductType.NonConsumable : ProductType.Consumable))
                .ToList();

            Debug.Log($"[IAPManager] Fetching {definitions.Count} products");
            _store.FetchProducts(definitions);
        }

        public void OnFetched(List<Product> products)
        {
            Fetched = true;
            _retries = 0;

            Debug.Log($"[IAPManager] Products fetched: {products.Count}");
            ApplyPrices(products);
        }

        public void OnFailed(ProductFetchFailed failure)
        {
            var missing = failure.FailedFetchProducts;

            Debug.LogWarning($"[IAPManager] Products fetch failed: {failure.FailureReason} " +
                $"(retry {_retries}/{MaxRetries}) missing: [{FormatMissing(missing)}]");

            if (IsRepeatedFailure(missing) || _retries++ >= MaxRetries)
                return;

            _runner.StartCoroutine(RetryAfter(2f * _retries));
        }

        private static string FormatMissing(List<ProductDefinition> missing)
        {
            return missing == null || missing.Count == 0
                ? "none"
                : string.Join(", ", missing.Select(definition => definition.id));
        }

        private bool IsRepeatedFailure(List<ProductDefinition> missing)
        {
            var ids = new HashSet<string>();
            if (missing != null)
            {
                foreach (var definition in missing)
                    ids.Add(definition.id);
            }

            var repeated = _lastFailedIds != null && _lastFailedIds.SetEquals(ids);
            _lastFailedIds = ids;
            return repeated;
        }

        private IEnumerator RetryAfter(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            yield return FetchRoutine();
        }

        private static IReadOnlyList<BundleDetail> GetBundles()
        {
            var bundles = Eject.GetService<IIapService>()?.GetBundles();
            return bundles != null && bundles.Count > 0 ? bundles : null;
        }

        private static void ApplyPrices(List<Product> products)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // FakeStore tra "$0.01" cho moi product -> bo qua de ShopItem dung gia trong config.
            IapPriceCatalog.SetPrices(null);
#else
            var prices = new Dictionary<string, string>(products.Count);
            foreach (var product in products)
            {
                var localizedPrice = product?.metadata?.localizedPriceString;
                if (!string.IsNullOrEmpty(localizedPrice))
                    prices[product.definition.id] = localizedPrice;
            }

            IapPriceCatalog.SetPrices(prices);
#endif
        }
    }
}
