using System;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Iap
{
    public sealed class IapStore : IIapStore, IPurchaseRestorer
    {
        private const string BtnPurchase = "btn_purchase";

        [Inject] private readonly IUiAnalytics _uiAnalytics;

        private readonly IIapBackend _backend;
        private readonly IIapCatalog _catalog;
        private readonly IIapPurchaseObserver _observer;
        private readonly IapPriceBook _prices = new();
        private readonly IapPurchaseUi _ui = new();
        private readonly IapCatalogSync _catalogSync;
        private readonly IapRestorer _restorer;
        private readonly IapOrderProcessor _orders;
        private bool _started;

        public IapStore(IIapBackend backend, IIapCatalog catalog, IIapFulfillment fulfillment,
            IIapPurchaseObserver observer)
        {
            _backend = backend;
            _catalog = catalog;
            _observer = observer;
            _catalogSync = new IapCatalogSync(backend, catalog);
            _restorer = new IapRestorer(backend, catalog, fulfillment);
            _orders = new IapOrderProcessor(backend, catalog, fulfillment, observer, _ui, _restorer);
        }

        public event Action PricesUpdated
        {
            add => _prices.Updated += value;
            remove => _prices.Updated -= value;
        }

        public bool IsReady => _started && _backend.IsReady;

        public void Start()
        {
            if (_started)
                return;

            _started = true;
            _catalogSync.Start();
            _restorer.Start();
            _orders.Start();
            _backend.ProductsFetched += OnProductsFetched;
            _backend.Connect();
        }

        public void Stop()
        {
            if (!_started)
                return;

            _started = false;
            _backend.ProductsFetched -= OnProductsFetched;
            _orders.Stop();
            _restorer.Stop();
            _catalogSync.Stop();
        }

        public bool TryGetPack(string productId, out IapPackInfo pack)
        {
            pack = default;
            return !string.IsNullOrEmpty(productId) && _catalog.TryGetPack(productId, out pack);
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
            return _prices.TryGet(productId, out price);
        }

        public void Purchase(string productId, PurchaseWhere where, Action onPurchased)
        {
            if (!TryGetPack(productId, out IapPackInfo pack))
                return;

            _uiAnalytics?.Click(BtnPurchase);

            // m_StoreController không bao giờ null sau UnityIAPServices.StoreController() -> phải check
            // cờ fetch, không thì PurchaseProduct tạo "unknown product" và fail ProductUnavailable.
            if (!IsReady)
            {
                Debug.LogWarning($"[IAPManager] Store not ready, cannot buy {productId}");
                _ui.ShowFailed();
                return;
            }

            if (!_backend.HasProduct(productId))
            {
                Debug.LogError($"[IAPManager] Product '{productId}' missing from store catalog - " +
                    "check Google Play Console / App Store Connect product id and state");
                _ui.ShowFailed();
                return;
            }

            _orders.Begin(productId, where, onPurchased);

            Debug.Log($"[IAPManager] BuyIAP requested - Product: '{productId}', Price: {pack.Price}, " +
                $"OneTime: {pack.OneTime}, Where: {where}");

            _ui.ShowProcessing();
            _backend.Purchase(productId, where);
        }

        public void ReportOfferShown(string productId, PurchaseWhere where)
        {
            if (string.IsNullOrEmpty(productId))
                return;

            bool oneTime = _catalog.TryGetPack(productId, out IapPackInfo pack) && pack.OneTime;
            _observer?.OfferShown(productId, oneTime, where);
        }

        public bool RestorePurchases(Action<bool> onFinished)
        {
            return _started && _restorer.RestoreNow(onFinished);
        }

        private void OnProductsFetched()
        {
            _prices.Rebuild(_backend, _catalog.ProductIds);
        }
    }
}
