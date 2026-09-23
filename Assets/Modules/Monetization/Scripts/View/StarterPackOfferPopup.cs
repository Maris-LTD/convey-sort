using PurchaseWhere = Games.Core.Economy.PurchaseWhere;
using Games.Core.Ui;

namespace Games.Modules.Monetization
{
    [PopupPath("Monetization/Popups/StarterPackOffer")]
    public class StarterPackOfferPopup : OfferPopupBase
    {
        protected override PurchaseWhere OfferWhere => PurchaseWhere.StarterPack;

        protected override void BuildLayout()
        {
            foreach (var item in shopItems)
                item.gameObject.SetActive(false);

            if (shopItems.Count > 0 && Offer.ProductIds.Count > 0)
                Bind(shopItems[0], Offer.ProductIds[0]);
        }
    }
}
