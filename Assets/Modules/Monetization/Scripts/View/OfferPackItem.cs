using System;
using System.Collections;
using System.Globalization;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Monetization
{
    public class OfferPackItem : MonoBehaviour, IShopItem
    {
        [SerializeField] private TextMeshProUGUI txtCoin;
        [SerializeField] private TextMeshProUGUI[] txtBoosters;
        [SerializeField] private TextMeshProUGUI txtLive;
        [SerializeField] private TextMeshProUGUI txtPrice;
        [SerializeField] private Button[] buttonsBuy;

        [Inject] private readonly IIapStore _store;

        private string _productId;
        private PurchaseWhere _where;
        private Action _onPurchased;
        private bool _shownReported;
        private Coroutine _shownRoutine;

        private void Awake()
        {
            foreach (Button button in buttonsBuy)
                button.onClick.AddListener(OnClickBuy);
        }

        private void OnEnable()
        {
            _store.PricesUpdated += RefreshPrice;
            ScheduleShownReport();
        }

        private void OnDisable()
        {
            _store.PricesUpdated -= RefreshPrice;
            _shownRoutine = null;
            _shownReported = false;
        }

        public void Bind(string productId, PurchaseWhere where, Action onPurchased)
        {
            _productId = productId;
            _where = where;
            _onPurchased = onPurchased;
            Refresh();
            ScheduleShownReport();
        }

        private void Refresh()
        {
            if (!_store.TryGetPack(_productId, out IapPackInfo pack))
                return;

            if (txtCoin != null)
                txtCoin.text = pack.Coin.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " ");

            foreach (TextMeshProUGUI txtBooster in txtBoosters)
                txtBooster.text = "x" + pack.Boosters;

            if (txtLive != null)
                txtLive.text = pack.LifeMinutes < 60 ? $"{pack.LifeMinutes}m" : $"{pack.LifeMinutes / 60}h";

            RefreshPrice();
        }

        private void RefreshPrice()
        {
            if (txtPrice == null || string.IsNullOrEmpty(_productId))
                return;

            if (_store.TryGetLocalizedPrice(_productId, out string localized))
                txtPrice.text = localized;
            else if (_store.TryGetPack(_productId, out IapPackInfo pack))
                txtPrice.text = pack.Price.ToString("0.##", CultureInfo.InvariantCulture) + "$";
        }

        private void ScheduleShownReport()
        {
            if (_shownReported || _shownRoutine != null || string.IsNullOrEmpty(_productId) || !gameObject.activeInHierarchy)
                return;

            _shownRoutine = StartCoroutine(ReportShownAfterLayout());
        }

        private IEnumerator ReportShownAfterLayout()
        {
            yield return null;

            _shownRoutine = null;
            if (_shownReported || !gameObject.activeInHierarchy)
                yield break;

            _shownReported = true;
            _store.ReportOfferShown(_productId, _where);
        }

        private void OnClickBuy()
        {
            if (!string.IsNullOrEmpty(_productId))
                _store.Purchase(_productId, _where, _onPurchased);
        }
    }
}
