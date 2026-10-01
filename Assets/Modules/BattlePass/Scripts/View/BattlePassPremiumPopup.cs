using System;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [PopupPath("BattlePass/BattlePassPremiumPopup")]
    public class BattlePassPremiumPopup : PopupBase
    {
        private const PurchaseWhere Where = PurchaseWhere.Shop;

        [SerializeField] private Button _buyButton;
        [SerializeField] private TextMeshProUGUI _priceText;

        [Inject] private readonly BattlePassService _service;

        private string _defaultPriceText;
        private Action _onPurchased;

        public override void Init()
        {
            _buyButton.onClick.AddListener(Buy);
            if (_priceText != null)
                _defaultPriceText = _priceText.text;
        }

        public void SetOnPurchased(Action onPurchased) => _onPurchased = onPurchased;

        public override void Show()
        {
            bool wasShowing = IsShowing;
            base.Show();
            if (!wasShowing)
                _service?.ReportPremiumShown(Where);
        }

        public override void Refresh()
        {
            if (_service == null)
                return;

            _buyButton.interactable = _service.CanPurchasePremium;
            if (_priceText != null)
                _priceText.text = _service.TryGetPremiumPrice(out string price) ? price : _defaultPriceText;
        }

        private void Buy()
        {
            _service?.PurchasePremium(Where, OnPurchased);
        }

        private void OnPurchased()
        {
            Action callback = _onPurchased;
            _onPurchased = null;
            Hide();
            callback?.Invoke();
        }
    }
}
