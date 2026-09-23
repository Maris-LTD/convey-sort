using System;

namespace Games.Modules.Monetization
{
    public interface IOfferPopup
    {
        event Action OnClosed;
        event Action<string> ProductPurchased;
        void Setup(IapOfferConfig offer);
    }
}
