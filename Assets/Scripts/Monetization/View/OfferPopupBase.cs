using System;
using System.Collections.Generic;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;
using PurchaseWhere = BallSort.Analytics.PurchaseWhere;

namespace MNV.Monetization
{
    public abstract class OfferPopupBase : PopupBase, IOfferPopup
    {
        [SerializeField] protected List<ShopItem> shopItems = new();
        [Inject] private readonly IIapService _iapService;

        protected IapOfferConfig Offer { get; private set; }

        /// <summary>Mỗi popup offer là một 'where' riêng trong analytics.</summary>
        protected abstract PurchaseWhere OfferWhere { get; }

        public event Action OnClosed;
        public event Action<string> ProductPurchased;

        private bool _closedRaised;

        public virtual void Setup(IapOfferConfig offer)
        {
            Offer = offer;
            _closedRaised = false;
            BuildLayout();
        }

        protected abstract void BuildLayout();

        protected void Bind(ShopItem item, string productId)
        {
            if (item == null || string.IsNullOrEmpty(productId))
                return;

            var bundle = _iapService.GetBundle(productId);
            item.SetOfferWhere(OfferWhere);
            item.SetUp(bundle, () => OnItemPurchased(productId));
            item.gameObject.SetActive(true);
        }

        private void OnItemPurchased(string productId)
        {
            ProductPurchased?.Invoke(productId);
            Hide();
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            _onHideComplete = RaiseClosed;
            _invokeCallbackOnHide = true;
            base.Hide();
        }

        private void RaiseClosed()
        {
            if (_closedRaised)
                return;

            _closedRaised = true;
            OnClosed?.Invoke();
        }
    }
}
