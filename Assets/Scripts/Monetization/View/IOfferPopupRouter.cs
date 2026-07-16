using System;

namespace MNV.Monetization
{
    public interface IOfferPopupRouter
    {
        IOfferPopup Present(OfferPopupKind kind, Action<IOfferPopup> configure);
    }
}
