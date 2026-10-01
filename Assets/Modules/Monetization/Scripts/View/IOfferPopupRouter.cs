using System;

namespace Games.Modules.Monetization
{
    public interface IOfferPopupRouter
    {
        IOfferPopup Present(OfferPopupKind kind, Action<IOfferPopup> configure);
    }
}
