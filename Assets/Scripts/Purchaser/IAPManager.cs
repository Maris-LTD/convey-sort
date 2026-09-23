using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.GameFlow;
using Games.Core.Economy;
using Games.Core.Singletons;
using UnityEngine;
using UnityEngine.Purchasing;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.GameFlow;
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace MNV
{
    public class IAPManager : MonoSingleton<IAPManager>
    {
        private const float ProcessingTimeout = 60f;

        private StoreController m_StoreController;

        private readonly Dictionary<string, Action> _onPurchaseSuccess = new();

        // Nơi khởi luồng mua (PurchaseWhere.*) theo productId — để iap_purchase/failed ghi đúng 'where'
        // cho breakdown "by where" (Excel R28). Set ở BuyIAP, đọc lúc grant/fail.
        private readonly Dictionary<string, string> _pendingWhere = new();

        // Product được bấm mua trong session này. Order KHÔNG nằm trong đây là order replay từ session
        // trước (transaction chưa finish) -> grant im lặng, không đè popup lên màn hình đang load.
        private readonly HashSet<string> _sessionPurchases = new();

        private IGameContextService _context;
        private IapProcessingGate _gate;
        private IapProductFetcher _fetcher;
        private bool _restoring;
        private int _fetchedShopVersion = -1;

        public bool IsReady => _fetcher != null && _fetcher.Fetched;

        private static IIapService Service => Eject.GetService<IIapService>();

        void Start()
        {
            if (!BallSort.Global.AppBuildVariant.IapEnabled)
            {
                return;
            }

            _gate = new IapProcessingGate(this);
            _context = Eject.GetService<IGameContextService>();

            RemoteConfigManager.OnFetchSuccess += OnRemoteConfigFetched;

            InitializePurchasing();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            RemoteConfigManager.OnFetchSuccess -= OnRemoteConfigFetched;
        }

        private void OnRemoteConfigFetched()
        {
            if (_fetcher == null || _fetchedShopVersion < 0)
                return;

            int version = ShopVersion;

            if (version == _fetchedShopVersion)
                return;

            _fetchedShopVersion = version;
            _fetcher.Fetch();
        }

        private static int ShopVersion => Eject.GetService<IShopData>()?.Version ?? 0;

        async void InitializePurchasing()
        {
            try
            {
                m_StoreController = UnityIAPServices.StoreController();
                _fetcher = new IapProductFetcher(this, m_StoreController);

                m_StoreController.OnStoreConnected += OnStoreConnected;
                m_StoreController.OnStoreDisconnected += OnStoreDisconnected;
                m_StoreController.OnProductsFetched += _fetcher.OnFetched;
                m_StoreController.OnProductsFetchFailed += _fetcher.OnFailed;
                m_StoreController.OnPurchasePending += OnPurchasePending;
                m_StoreController.OnPurchaseFailed += OnPurchaseFailed;
                m_StoreController.OnPurchaseConfirmed += OnPurchaseConfirmed;
                m_StoreController.OnPurchaseDeferred += OnPurchaseDeferred;

                await m_StoreController.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message + "\n" + e.StackTrace);
            }
        }

        private void OnStoreConnected()
        {
            _fetchedShopVersion = ShopVersion;
            _fetcher.Fetch();
        }

        public void BuyIAP(BundleDetail bundle, Action onSuccess = null, string where = null)
        {
            if (bundle == null)
                return;

            // m_StoreController không bao giờ null sau UnityIAPServices.StoreController() -> phải check
            // cờ fetch, không thì PurchaseProduct tạo "unknown product" và fail ProductUnavailable.
            if (!IsReady)
            {
                Debug.LogWarning($"[IAPManager] Store not ready, cannot buy {bundle.productId}");
                ShowPurchaseFailed();
                return;
            }

            if (m_StoreController.GetProductById(bundle.productId) == null)
            {
                Debug.LogError($"[IAPManager] Product '{bundle.productId}' missing from store catalog - " +
                    "check Google Play Console / App Store Connect product id and state");
                ShowPurchaseFailed();
                return;
            }

            if (onSuccess != null)
                _onPurchaseSuccess[bundle.productId] = onSuccess;

            if (!string.IsNullOrEmpty(where))
                _pendingWhere[bundle.productId] = where;

            _sessionPurchases.Add(bundle.productId);

            Debug.Log($"[IAPManager] BuyIAP requested - Product: '{bundle.productId}', Price: {bundle.price}, " +
                $"OneTime: {bundle.oneTime}, Where: {where ?? "(null)"}");

            _gate.Show(ProcessingTimeout);
            m_StoreController.PurchaseProduct(bundle.productId);
        }

        // iOS bắt buộc có Restore cho non-consumable (remove_ads, starter): thiếu là bị reject review,
        // và người chơi cài lại máy sẽ không lấy lại được quyền.
        public void RestorePurchases(Action<bool> onDone = null)
        {
            if (!IsReady || _restoring)
            {
                onDone?.Invoke(false);
                return;
            }

            _restoring = true;

            m_StoreController.RestoreTransactions((success, error) =>
            {
                _restoring = false;
                Debug.Log($"[IAPManager] Restore done - Success: {success}, Error: {error}");
                onDone?.Invoke(success);
            });
        }

        // Restore chỉ khôi phục quyền vĩnh viễn. Grant cả bundle sẽ thành lỗ farm: starter pack là
        // oneTime nhưng reward có coin/booster/life, xoá app rồi restore là được thêm một lượt.
        private void RestoreEntitlements(BundleDetail bundle, string productId)
        {
            var entitlements = bundle.Rewards
                .Where(reward => reward.itemType == ItemType.RemoveAds)
                .ToList();

            Debug.Log($"[IAPManager] Restore entitlements - Product: '{productId}', Count: {entitlements.Count}");

            if (entitlements.Count == 0)
                return;

            RewardGranter.GrantAll(entitlements, LoaGame.Source.Iap, addToCache: false);
            UserData.AddProductBuyed(productId, bundle.price, 1, null, bundle.GetEV());
        }

        private string TakeWhere(string productId)
        {
            if (productId != null && _pendingWhere.Remove(productId, out var where))
                return where;

            return LoaGame.PurchaseWhere.Shop; // fallback
        }

        private void OnPurchasePending(PendingOrder order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product == null)
            {
                Debug.LogWarning("[IAPManager] Purchase pending but order has no product");
                return;
            }

            var productId = product.definition.id;
            var bundle = Service?.GetBundle(productId);

            // Order lạ (bundle bị xoá khỏi config) vẫn PHẢI confirm: transaction không finish thì iOS
            // replay nó mỗi lần mở app và chặn mọi lần mua sau bằng DuplicateTransaction.
            if (bundle == null)
            {
                Debug.LogWarning($"[IAPManager] Purchase pending for unknown bundle '{productId}' " +
                    "- confirm without reward");
                m_StoreController.ConfirmPurchase(order);
                return;
            }

            var fromThisSession = _sessionPurchases.Remove(productId);

            Debug.Log($"[IAPManager] Purchase pending - Product: '{productId}', " +
                $"Txn: {order.Info?.TransactionID}, FromThisSession: {fromThisSession}, Restoring: {_restoring}");

            // Order về trong lúc restore là giao dịch cũ, không phải mua mới -> không grant lại
            // consumable, không ghi doanh thu lần hai.
            if (_restoring && !fromThisSession)
            {
                RestoreEntitlements(bundle, productId);
                m_StoreController.ConfirmPurchase(order);
                return;
            }

            // Store đã trừ tiền ở đây. Grant + confirm ngay, Adjust verify chỉ báo cáo về sau.
            GrantPurchaseReward(bundle, productId, order, fromThisSession);
            m_StoreController.ConfirmPurchase(order);

            var meta = product.metadata;
            IapVerificationReporter.Report(productId, order.Info?.TransactionID,
                meta != null ? (double)meta.localizedPrice : 0d, meta?.isoCurrencyCode);
        }

        private void GrantPurchaseReward(BundleDetail bundle, string productId, PendingOrder order, bool showPopup)
        {
            Debug.Log($"[IAPManager] Grant reward - Product: '{productId}', Rewards: {bundle.Rewards?.Count ?? 0}, " +
                $"Price: {bundle.price}, EV: {bundle.GetEV()}");

            _gate.Hide();

            if (showPopup)
                PopupManager.Instance.Show<RewardPopup>().Setup("Purchase Success!", 100, bundle.Rewards.ToArray());

            IapPurchaseAnalytics.Purchase(productId, TakeWhere(productId), order);

            RewardGranter.GrantAll(bundle.Rewards, LoaGame.Source.Iap, addToCache: !_context?.IsInGame ?? false);
            UserData.AddProductBuyed(productId, bundle.price, 1, order.Info.Receipt, bundle.GetEV());
        }

        private void OnPurchaseConfirmed(Order order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product == null)
            {
                Debug.LogWarning("[IAPManager] Purchase confirmed but order has no product");
                return;
            }

            Debug.Log($"[IAPManager] Purchase confirmed - Product: '{product.definition.id}', " +
                $"Txn: {order.Info?.TransactionID}");

            if (_onPurchaseSuccess.Remove(product.definition.id, out var callback))
                callback?.Invoke();
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            var productId = order.CartOrdered.Items().FirstOrDefault()?.Product?.definition.id;
            if (productId != null)
            {
                _onPurchaseSuccess.Remove(productId);
                _sessionPurchases.Remove(productId);
            }

            _gate.Hide();

            // User tự đóng sheet thanh toán không phải lỗi -> đừng dí popup fail vào mặt họ.
            if (order.FailureReason != PurchaseFailureReason.UserCancelled)
                ShowPurchaseFailed();

            Debug.LogWarning($"[IAPManager] Purchase failed - Product: '{productId}', " +
                $"Reason: {order.FailureReason}, Details: {order.Details}");

            IapPurchaseAnalytics.Failed(productId, TakeWhere(productId), order.FailureReason);
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            _gate.Hide();
            Debug.Log("[IAPManager] Purchase deferred");
        }

        private void ShowPurchaseFailed()
        {
            _gate.Hide();
            PopupManager.Instance.Get<PurchaseFailedPopup>().Setup();
            PopupManager.Instance.Show<PurchaseFailedPopup>();
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            Debug.LogWarning($"[IAPManager] Store disconnected: {description.message}");
        }

    }
}
