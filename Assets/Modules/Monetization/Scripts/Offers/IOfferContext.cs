using System;

namespace Games.Modules.Monetization
{
    public interface IOfferContext
    {
        int Level { get; }
        int DaysSinceInstall { get; }
        bool InterstitialWatchedThisSession { get; }
        DateTime NowUtc { get; }
        IOfferHistory History { get; }
        IOfferSessionTracker Session { get; }
        bool IsProductPurchased(string productId);
    }
}
