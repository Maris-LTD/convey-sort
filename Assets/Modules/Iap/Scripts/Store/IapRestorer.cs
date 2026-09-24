using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Iap
{
    internal sealed class IapRestorer
    {
        private const float ManualRestoreTimeout = 15f;
        private const float FetchRetryDelay = 3f;
        private const int MaxFetchRetries = 2;
        private const string SyntheticReceiptPrefix = "restored:";

        [Inject] private readonly IGamePurchaseHistory _history;

        private readonly IIapBackend _backend;
        private readonly IIapCatalog _catalog;
        private readonly IIapFulfillment _fulfillment;

        private bool _available;
        private Action<bool> _manualDone;
        private CancellationTokenSource _manualTimeout;
        private int _retries;

        public bool IsRestoring { get; private set; }

        public IapRestorer(IIapBackend backend, IIapCatalog catalog, IIapFulfillment fulfillment)
        {
            _backend = backend;
            _catalog = catalog;
            _fulfillment = fulfillment;
        }

        public void Start()
        {
            _backend.ProductsFetched += OnProductsFetched;
            _backend.OwnedProductsFetched += OnOwnedProductsFetched;
            _backend.OwnedProductsFetchFailed += OnOwnedProductsFetchFailed;
        }

        public void Stop()
        {
            _backend.ProductsFetched -= OnProductsFetched;
            _backend.OwnedProductsFetched -= OnOwnedProductsFetched;
            _backend.OwnedProductsFetchFailed -= OnOwnedProductsFetchFailed;
            CancelManualTimeout();
        }

        public bool RestoreNow(Action<bool> onDone)
        {
            if (!_available || _manualDone != null)
                return false;

            _manualDone = onDone ?? (_ => { });
            _manualTimeout = new CancellationTokenSource();
            ManualTimeout(_manualTimeout.Token).Forget();

            RestoreTransactions(success =>
            {
                if (!success)
                    CompleteManual(false);
            });
            return true;
        }

        // Restore chỉ khôi phục quyền vĩnh viễn. Grant cả bundle sẽ thành lỗ farm: starter pack là
        // oneTime nhưng reward có coin/booster/life, xoá app rồi restore là được thêm một lượt.
        public void RestoreEntitlements(string productId)
        {
            var entitlements = new List<RewardData>();
            foreach (RewardData reward in _catalog.GetRewards(productId))
            {
                if (reward.itemType == ItemType.RemoveAds)
                    entitlements.Add(reward);
            }

            Debug.Log($"[IAPManager] Restore entitlements - Product: '{productId}', Count: {entitlements.Count}");

            if (entitlements.Count == 0)
                return;

            _fulfillment.Grant(productId, entitlements, null, IapGrantReason.Restore);
        }

        // iOS bắt buộc có Restore cho non-consumable (remove_ads, starter): thiếu là bị reject review,
        // và người chơi cài lại máy sẽ không lấy lại được quyền.
        private void RestoreTransactions(Action<bool> onDone)
        {
            if (!_backend.IsReady || IsRestoring)
            {
                onDone(false);
                return;
            }

            IsRestoring = true;
            _backend.RestoreTransactions(success =>
            {
                IsRestoring = false;
                onDone(success);
            });
        }

        private void OnProductsFetched()
        {
            if (_available)
                return;

            _available = true;
            _backend.FetchOwnedProducts();
        }

        private void OnOwnedProductsFetched(IReadOnlyList<IapOwnedProduct> owned)
        {
            _retries = 0;
            Record(owned);
            CompleteManual(HasAnyEntitlement());
        }

        private void OnOwnedProductsFetchFailed()
        {
            CompleteManual(false);

            if (_retries++ >= MaxFetchRetries)
                return;

            RetryFetch().Forget();
        }

        private async UniTaskVoid RetryFetch()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(FetchRetryDelay), DelayType.Realtime);
            _backend.FetchOwnedProducts();
        }

        private async UniTaskVoid ManualTimeout(CancellationToken token)
        {
            bool cancelled = await UniTask.Delay(TimeSpan.FromSeconds(ManualRestoreTimeout), DelayType.Realtime,
                cancellationToken: token).SuppressCancellationThrow();
            if (cancelled)
                return;

            CompleteManual(HasAnyEntitlement());
        }

        private void CompleteManual(bool success)
        {
            if (_manualDone == null)
                return;

            Action<bool> callback = _manualDone;
            _manualDone = null;
            CancelManualTimeout();
            callback(success);
        }

        private void CancelManualTimeout()
        {
            if (_manualTimeout == null)
                return;

            _manualTimeout.Cancel();
            _manualTimeout.Dispose();
            _manualTimeout = null;
        }

        private void Record(IReadOnlyList<IapOwnedProduct> owned)
        {
            if (owned == null)
                return;

            foreach (IapOwnedProduct product in owned)
            {
                if (string.IsNullOrEmpty(product.ProductId) || _history.HasPurchased(product.ProductId))
                    continue;

                if (!_catalog.TryGetPack(product.ProductId, out IapPackInfo pack) || !pack.OneTime)
                    continue;

                string receipt = string.IsNullOrEmpty(product.Receipt)
                    ? SyntheticReceiptPrefix + product.ProductId
                    : product.Receipt;
                _fulfillment.Grant(product.ProductId, Array.Empty<RewardData>(), receipt, IapGrantReason.OwnedSync);
            }
        }

        private bool HasAnyEntitlement()
        {
            IReadOnlyList<string> ids = _catalog.ProductIds;
            if (ids == null)
                return false;

            foreach (string productId in ids)
            {
                if (_catalog.TryGetPack(productId, out IapPackInfo pack) && pack.OneTime
                    && _history.HasPurchased(productId))
                    return true;
            }

            return false;
        }
    }
}
