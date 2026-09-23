using System;

namespace Games.Modules.Monetization
{
    public interface IOfferHistory
    {
        DateTime InstallDateUtc { get; }
        int GetShownCount(string offerId);
        DateTime GetLastShownUtc(string offerId);
        bool IsPurchased(string offerId);
        void MarkShown(string offerId);
        void MarkPurchased(string offerId);
    }
}
