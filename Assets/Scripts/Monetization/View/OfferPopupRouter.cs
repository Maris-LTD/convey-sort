using System;
using Games.Core.Ui;

namespace MNV.Monetization
{
    public class OfferPopupRouter : IOfferPopupRouter
    {
        public IOfferPopup Present(OfferPopupKind kind, Action<IOfferPopup> configure)
        {
            switch (kind)
            {
                case OfferPopupKind.StarterPack:
                    return PresentTyped<StarterPackOfferPopup>(configure);
                case OfferPopupKind.RemoveAds:
                    return PresentTyped<RemoveAdsOfferPopup>(configure);
                default:
                    return null;
            }
        }

        private static IOfferPopup PresentTyped<T>(Action<IOfferPopup> configure)
            where T : PopupBase, IOfferPopup
        {
            T popup = PopupManager.Instance.Get<T>();
            if (popup == null)
                return null;

            configure?.Invoke(popup);
            PopupManager.Instance.Show<T>();
            return popup;
        }
    }
}
