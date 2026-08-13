using Amobear.Core;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using BallSort.OutGame;
using Electron.Eject;
using LiveOpsSdk = VCGames.LiveOps.Analytics;          // alias: tránh đụng UnityEngine.Purchasing.ProductType
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace MNV
{
    public class IAPManager : Singleton<IAPManager>
    {
        private StoreController m_StoreController;
        private Dictionary<string, (BundleDetail bundle, PendingOrder order)> _pendingValidation = new();

        private readonly Dictionary<string, Action> _onPurchaseSuccess = new();

        // Nơi khởi luồng mua (PurchaseWhere.*) theo productId — để iap_purchase/failed ghi đúng 'where'
        // cho breakdown "by where" (Excel R28). Set ở BuyIAP, đọc lúc grant/fail.
        private readonly Dictionary<string, string> _pendingWhere = new();

        // Chặn dispatch event verify của Amobear hai lần cho cùng một giao dịch.
        private readonly HashSet<string> _adjustVerifyDispatched = new();

        private static IIapService Service => Eject.GetService<IIapService>();

        void Start()
        {
            InitializePurchasing();
        }

        async void InitializePurchasing()
        {
            try
            {
                m_StoreController = UnityIAPServices.StoreController();

                m_StoreController.OnStoreConnected += OnStoreConnected;
                m_StoreController.OnStoreDisconnected += OnStoreDisconnected;
                m_StoreController.OnProductsFetched += OnProductsFetched;
                m_StoreController.OnProductsFetchFailed += OnProductsFetchFailed;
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
            // Cờ oneTime của config SHOP là nguồn sự thật cho product type: đổi cờ ở remote config
            // là đổi cả cách store xử lý. Register sai thành Consumable thì ConfirmPurchase consume
            // token -> store thôi báo owned -> quyền remove_ads/starter chết theo PlayerPrefs.
            var productDefinitions = Service.GetBundles()
                .Select(bundle => new ProductDefinition(
                    bundle.productId,
                    bundle.oneTime ? ProductType.NonConsumable : ProductType.Consumable))
                .ToList();

            m_StoreController.FetchProducts(productDefinitions);
        }

        public void BuyIAP(BundleDetail bundle, Action onSuccess = null, string where = null)
        {
            if (m_StoreController == null)
            {
                Debug.LogWarning($"[IAPManager] Store not ready, cannot buy {bundle?.productId}");
                return;
            }

            if (onSuccess != null)
                _onPurchaseSuccess[bundle.productId] = onSuccess;

            if (!string.IsNullOrEmpty(where))
                _pendingWhere[bundle.productId] = where;

            Debug.Log($"[IAPManager] BuyIAP requested - Product: '{bundle.productId}', Price: {bundle.price}, " +
                $"OneTime: {bundle.oneTime}, Where: {where ?? "(null)"}");

            m_StoreController.PurchaseProduct(bundle.productId);
        }

        private string TakeWhere(string productId)
        {
            if (productId != null && _pendingWhere.TryGetValue(productId, out var w))
            {
                _pendingWhere.Remove(productId);
                return w;
            }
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
            var bundle = Service.GetBundle(productId);

            if (bundle == null)
            {
                Debug.LogWarning($"[IAPManager] Purchase pending for unknown bundle '{productId}' - skip validation");
                return;
            }

            Debug.Log($"[IAPManager] Purchase pending - Product: '{productId}', Txn: {order.Info?.TransactionID}, start validation");

            PopupManager.Instance.Show<PurchaseProcessingPopup>();
            _pendingValidation[productId] = (bundle, order);
            ValidatePurchase(productId, bundle, order);
        }

        private void InvokePurchaseSuccess(string productId)
        {
            if (_onPurchaseSuccess.Remove(productId, out var callback))
                callback?.Invoke();
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product != null)
            {
                _onPurchaseSuccess.Remove(product.definition.id);
                _pendingValidation.Remove(product.definition.id);
            }

            ShowPurchaseFailed();

            Debug.LogWarning($"[IAPManager] Purchase failed - Product: '{product?.definition.id}', " +
                $"Reason: {order.FailureReason}, Details: {order.Details}");

            // Chỉ log fail sau khi luồng thanh toán đã khởi động (đúng chỗ này), không log khi đóng popup.
            var failReason = MapFailReason(order.FailureReason);
            BallSort.Analytics.AnalyticsDebug.Log(
                $"iap_purchase_failed product={product?.definition.id} reason={failReason} (unity={order.FailureReason})");
            LiveOpsSdk.LiveOpsAnalytics.Iap.PurchaseFailed(
                product?.definition.id, TakeWhere(product?.definition.id), failReason);
        }


        private static string MapFailReason(PurchaseFailureReason reason)
        {
            switch (reason)
            {
                case PurchaseFailureReason.UserCancelled:
                    return LiveOpsSdk.IapFailReason.UserCancel;
                case PurchaseFailureReason.PaymentDeclined:
                    return LiveOpsSdk.IapFailReason.PaymentDeclined;

                // Store báo đã có giao dịch thành công cho đúng product này.
                case PurchaseFailureReason.DuplicateTransaction:
                    return LiveOpsSdk.IapFailReason.AlreadyOwned;


                case PurchaseFailureReason.PurchasingUnavailable:
                case PurchaseFailureReason.ProductUnavailable:
                case PurchaseFailureReason.StoreNotConnected:
                    return LiveOpsSdk.IapFailReason.StoreUnavailable;

                // ExistingPurchasePending / SignatureInvalid / ValidationFailure / PurchaseMissing:
                default:
                    return LiveOpsSdk.IapFailReason.Unknown;
            }
        }

        private void OnPurchaseConfirmed(Order order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product != null)
            {
                Debug.Log($"[IAPManager] Purchase confirmed - Product: '{product.definition.id}', Txn: {order.Info?.TransactionID}");
                InvokePurchaseSuccess(product.definition.id);
                _pendingValidation.Remove(product.definition.id);
            }
            else
            {
                Debug.LogWarning("[IAPManager] Purchase confirmed but order has no product");
            }
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            HidePurchaseProcessing();
            Debug.Log("[IAPManager] Purchase deferred");
        }

        private void HidePurchaseProcessing()
        {
            PopupManager.Instance.Hide<PurchaseProcessingPopup>();
        }

        private void ShowPurchaseFailed()
        {
            HidePurchaseProcessing();
            PopupManager.Instance.Get<PurchaseFailedPopup>().Setup();
            PopupManager.Instance.Show<PurchaseFailedPopup>();
        }

        private void OnProductsFetched(List<Product> products)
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

        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Debug.LogWarning($"[IAPManager] Products fetch failed: {failure.FailureReason}");
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            Debug.LogWarning($"[IAPManager] Store disconnected: {description.message}");
        }

        // Amobear Core tự verify + track revenue qua AmbAdjust khi nhận event (chỉ để log).
        private void DispatchAdjustVerify(string productId, string purchaseToken, PendingOrder order)
        {
            var transactionId = order.Info.TransactionID;
            if (!string.IsNullOrEmpty(transactionId) && !_adjustVerifyDispatched.Add(transactionId))
                return;

            var currency = CurrencyOf(order);
#if UNITY_IOS
            BallSort.Analytics.Amore.AmoreDebug.Log(
                $"dispatch OnAdjustVerifyIOS appleStoreId={productId} transactionId={transactionId} currency={currency}");
            Server.Get<OnAdjustVerifyIOS>().Dispatch(productId, transactionId, currency);
#else
            BallSort.Analytics.Amore.AmoreDebug.Log(
                $"dispatch OnAdjustVerifyAndroid googleStoreId={productId} purchaseToken={purchaseToken} currency={currency}");
            Server.Get<OnAdjustVerifyAndroid>().Dispatch(productId, purchaseToken, currency);
#endif
        }

        // Adjust cần purchaseToken THÔ của Google, còn order.Info.Receipt là JSON bọc của Unity IAP
        // ({"Store":…,"Payload":"{\"json\":…}"}). Truyền thẳng Receipt vào là verify luôn fail =>
        // user trả tiền mà không được grant. Parse lỗi thì trả null và caller grant bình thường.
        private static string ExtractGooglePurchaseToken(string unifiedReceipt)
        {
            if (string.IsNullOrEmpty(unifiedReceipt)) return null;

            try
            {
                var payload = JObject.Parse(unifiedReceipt)["Payload"]?.ToString();
                if (string.IsNullOrEmpty(payload)) return null;

                // Payload là JSON lồng (chuỗi) chứ không phải object.
                return JObject.Parse(payload)["json"] is { } json
                    ? JObject.Parse(json.ToString())["purchaseToken"]?.ToString()
                    : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[IAPManager] Không bóc được purchaseToken: {e.Message}");
                return null;
            }
        }

        private static string CurrencyOf(PendingOrder order) =>
            order.CartOrdered.Items().FirstOrDefault()?.Product?.metadata?.isoCurrencyCode ?? "USD";
        
        private void ValidatePurchase(string productId, BundleDetail bundle, PendingOrder order)
        {
#if UNITY_EDITOR
            Debug.Log($"[IAPManager] Validate skipped in editor - Product: '{productId}', auto-grant");
#elif UNITY_IOS
            DispatchAdjustVerify(productId, null, order);
#else
            DispatchAdjustVerify(productId, ExtractGooglePurchaseToken(order.Info.Receipt), order);
#endif
            GrantPurchaseReward(bundle, productId, order);
            m_StoreController.ConfirmPurchase(order);
        }

        private void GrantPurchaseReward(BundleDetail bundle, string productId, PendingOrder order)
        {
            Debug.Log($"[IAPManager] Grant reward - Product: '{productId}', Rewards: {bundle.Rewards?.Count ?? 0}, " +
                $"Price: {bundle.price}, EV: {bundle.GetEV()}");

            HidePurchaseProcessing();
            PopupManager.Instance.Show<RewardPopup>().Setup("Purchase Success!",100f,bundle.Rewards.ToArray());

          
            var where = TakeWhere(productId);

         
            var amoreMeta = order.CartOrdered.Items().FirstOrDefault()?.Product?.metadata;
            BallSort.Analytics.Amore.AmoreLogger.IapSuccess(where, productId,
                amoreMeta != null ? (float)amoreMeta.localizedPrice : bundle.price,
                amoreMeta?.isoCurrencyCode ?? "USD");

           
            RewardGranter.GrantAll(bundle.Rewards, LoaGame.Source.Iap);
            UserData.AddProductBuyed(productId, bundle.price, 1, order.Info.Receipt, bundle.GetEV());

            
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            var meta = product?.metadata;
            BallSort.Analytics.AnalyticsDebug.Log($"iap_purchase product={productId} price={meta?.localizedPrice} {meta?.isoCurrencyCode} txn={order.Info.TransactionID}");
            LiveOpsSdk.LiveOpsAnalytics.Iap.Purchase(new LiveOpsSdk.IapTransaction
            {
                TransactionId = order.Info.TransactionID,
                ProductId = productId,
                ProductType = product != null && product.definition.type == ProductType.NonConsumable
                    ? LiveOpsSdk.ProductType.NonConsumable
                    : LiveOpsSdk.ProductType.Consumable,
                PriceLocalMicros = meta != null ? LiveOpsSdk.IapAnalytics.Micros(meta.localizedPrice) : 0,
                CurrencyLocal = meta?.isoCurrencyCode,
                Quantity = 1,
                Where = where, 
            });
        }
    }
}
