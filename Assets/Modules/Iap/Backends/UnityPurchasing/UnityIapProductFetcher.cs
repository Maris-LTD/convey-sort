using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Games.Modules.Iap.UnityPurchasing
{
    // Register + fetch product catalog kèm retry. Đây là mắt chết người nhất của luồng mua: fetch fail
    // là cả session không mua được, mà shop vẫn hiện giá fallback nên nhìn UI không thấy gì sai.
    internal sealed class UnityIapProductFetcher
    {
        private const int MaxRetries = 3;

        private readonly StoreController _store;
        private List<ProductDefinition> _definitions;
        private int _retries;
        private HashSet<string> _lastFailedIds;

        public bool Fetched { get; private set; }

        public event Action Succeeded;

        public UnityIapProductFetcher(StoreController store)
        {
            _store = store;
        }

        public void Fetch(IReadOnlyList<IapProductDefinition> products)
        {
            _definitions = products
                .Select(product => new ProductDefinition(
                    product.Id,
                    product.OneTime ? ProductType.NonConsumable : ProductType.Consumable))
                .ToList();

            _store.FetchProducts(_definitions);
        }

        public void OnFetched(List<Product> products)
        {
            Fetched = true;
            _retries = 0;

            Debug.Log($"[IAPManager] Products fetched: {products.Count}");
            Succeeded?.Invoke();
        }

        public void OnFailed(ProductFetchFailed failure)
        {
            var missing = failure.FailedFetchProducts;

            Debug.LogWarning($"[IAPManager] Products fetch failed: {failure.FailureReason} " +
                $"(retry {_retries}/{MaxRetries}) missing: [{FormatMissing(missing)}]");

            if (IsRepeatedFailure(missing) || _retries++ >= MaxRetries)
                return;

            RetryAfter(2f * _retries).Forget();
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

        private async UniTaskVoid RetryAfter(float delay)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(delay), DelayType.Realtime);

            if (_definitions != null)
                _store.FetchProducts(_definitions);
        }
    }
}
