using System;

namespace Games.Modules.Monetization
{
    public interface IOfferService
    {
        event Action Changed;
        bool IsAvailable(string offerId);
        void Show(string offerId);
        void NotifyChanged();
    }
}
