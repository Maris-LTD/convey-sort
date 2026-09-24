using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.Iap
{
    internal sealed class IapOrderProcessor
    {
        private readonly IIapBackend _backend;
        private readonly IIapCatalog _catalog;
        private readonly IIapFulfillment _fulfillment;
        private readonly IIapPurchaseObserver _observer;
        private readonly IapPurchaseUi _ui;
        private readonly IapRestorer _restorer;

        private readonly Dictionary<string, Action> _onPurchaseSuccess = new();

        // Nơi khởi luồng mua (PurchaseWhere.*) theo productId — để iap_purchase/failed ghi đúng 'where'
        // cho breakdown "by where" (Excel R28). Set ở BuyIAP, đọc lúc grant/fail.
        private readonly Dictionary<string, PurchaseWhere> _pendingWhere = new();

        // Product được bấm mua trong session này. Order KHÔNG nằm trong đây là order replay từ session
        // trước (transaction chưa finish) -> grant im lặng, không đè popup lên màn hình đang load.
        private readonly HashSet<string> _sessionPurchases = new();

        public IapOrderProcessor(IIapBackend backend, IIapCatalog catalog, IIapFulfillment fulfillment,
            IIapPurchaseObserver observer, IapPurchaseUi ui, IapRestorer restorer)
        {
            _backend = backend;
            _catalog = catalog;
            _fulfillment = fulfillment;
            _observer = observer;
            _ui = ui;
            _restorer = restorer;
        }

        public void Start()
        {
            _backend.PurchasePending += OnPurchasePending;
            _backend.PurchaseConfirmed += OnPurchaseConfirmed;
            _backend.PurchaseFailed += OnPurchaseFailed;
            _backend.PurchaseDeferred += OnPurchaseDeferred;
        }

        public void Stop()
        {
            _backend.PurchasePending -= OnPurchasePending;
            _backend.PurchaseConfirmed -= OnPurchaseConfirmed;
            _backend.PurchaseFailed -= OnPurchaseFailed;
            _backend.PurchaseDeferred -= OnPurchaseDeferred;
        }

        public void Begin(string productId, PurchaseWhere where, Action onSuccess)
        {
            if (onSuccess != null)
                _onPurchaseSuccess[productId] = onSuccess;

            _pendingWhere[productId] = where;
            _sessionPurchases.Add(productId);
        }

        private PurchaseWhere TakeWhere(string productId)
        {
            if (productId != null && _pendingWhere.Remove(productId, out PurchaseWhere where))
                return where;

            return PurchaseWhere.Shop;
        }

        private void OnPurchasePending(IapOrder order)
        {
            string productId = order.ProductId;

            // Order lạ (bundle bị xoá khỏi config) vẫn PHẢI confirm: transaction không finish thì iOS
            // replay nó mỗi lần mở app và chặn mọi lần mua sau bằng DuplicateTransaction.
            if (!_catalog.TryGetPack(productId, out IapPackInfo pack))
            {
                Debug.LogWarning($"[IAPManager] Purchase pending for unknown bundle '{productId}' " +
                    "- confirm without reward");
                _backend.Confirm(order);
                return;
            }

            bool fromThisSession = _sessionPurchases.Remove(productId);

            Debug.Log($"[IAPManager] Purchase pending - Product: '{productId}', " +
                $"Txn: {order.TransactionId}, FromThisSession: {fromThisSession}, Restoring: {_restorer.IsRestoring}");

            // Order về trong lúc restore là giao dịch cũ, không phải mua mới -> không grant lại
            // consumable, không ghi doanh thu lần hai.
            if (_restorer.IsRestoring && !fromThisSession)
            {
                _restorer.RestoreEntitlements(productId);
                _backend.Confirm(order);
                return;
            }

            // Store đã trừ tiền ở đây. Grant + confirm ngay, Adjust verify chỉ báo cáo về sau.
            Grant(order, pack, fromThisSession);
            _backend.Confirm(order);
            _observer?.PurchaseConfirmed(order);
        }

        private void Grant(IapOrder order, IapPackInfo pack, bool showPopup)
        {
            IReadOnlyList<RewardData> rewards = _catalog.GetRewards(order.ProductId);

            Debug.Log($"[IAPManager] Grant reward - Product: '{order.ProductId}', Rewards: {rewards?.Count ?? 0}, " +
                $"Price: {pack.Price}");

            _ui.HideProcessing();

            if (showPopup)
                _ui.ShowSuccess(rewards);

            _observer?.Purchased(order, TakeWhere(order.ProductId));

            _fulfillment.Grant(order.ProductId, rewards, order.Receipt,
                showPopup ? IapGrantReason.Purchase : IapGrantReason.Replay);
        }

        private void OnPurchaseConfirmed(string productId)
        {
            Debug.Log($"[IAPManager] Purchase confirmed - Product: '{productId}'");

            if (productId != null && _onPurchaseSuccess.Remove(productId, out Action callback))
                callback?.Invoke();
        }

        private void OnPurchaseFailed(IapFailure failure)
        {
            string productId = failure.ProductId;
            if (productId != null)
            {
                _onPurchaseSuccess.Remove(productId);
                _sessionPurchases.Remove(productId);
            }

            _ui.HideProcessing();

            // User tự đóng sheet thanh toán không phải lỗi -> đừng dí popup fail vào mặt họ.
            if (failure.Reason != IapFailReason.UserCancelled)
                _ui.ShowFailed();

            Debug.LogWarning($"[IAPManager] Purchase failed - Product: '{productId}', " +
                $"Reason: {failure.BackendReason}, Details: {failure.Details}");

            _observer?.PurchaseFailed(failure, TakeWhere(productId));
        }

        private void OnPurchaseDeferred()
        {
            _ui.HideProcessing();
            Debug.Log("[IAPManager] Purchase deferred");
        }
    }
}
