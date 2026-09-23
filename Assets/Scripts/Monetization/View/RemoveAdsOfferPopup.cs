using PurchaseWhere = BallSort.Analytics.PurchaseWhere;
using Games.Core.Ui;

namespace MNV.Monetization
{
    [PopupPath("UI/Popups/RemoveAdsOffer")]
    public class RemoveAdsOfferPopup : OfferPopupBase
    {
        protected override PurchaseWhere OfferWhere => PurchaseWhere.RemoveAdsOffer;

        protected override void BuildLayout()
        {
            for (int i = 0; i < shopItems.Count; i++)
            {
                if (i < Offer.ProductIds.Count)
                    Bind(shopItems[i], Offer.ProductIds[i]);
                else
                    shopItems[i].gameObject.SetActive(false);
            }
        }
    }
}
