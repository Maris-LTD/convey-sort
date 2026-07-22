using System;

namespace MNV.Monetization
{
    public interface IOfferService
    {
        event Action Changed;
        bool IsAvailable(string offerId);
        void Show(string offerId);
        void NotifyChanged();
    }
}
