using System;
using UnityEngine;

namespace MNV.Monetization
{
    public class OfferContext : IOfferContext
    {
        private readonly IInterstitialWatchTracker _interstitial;

        public OfferContext(
            IOfferHistory history,
            IOfferSessionTracker session,
            IInterstitialWatchTracker interstitial)
        {
            History = history;
            Session = session;
            _interstitial = interstitial;
        }

        public int Level => UserData.Level;

        public int DaysSinceInstall
        {
            get
            {
                DateTime install = History.InstallDateUtc;
                if (install == default)
                    return 0;
                return Mathf.Max(0, (int)(NowUtc.Date - install.Date).TotalDays);
            }
        }

        public bool InterstitialWatchedThisSession => _interstitial.WatchedThisSession;

        public bool IsProductPurchased(string productId)
        {
            var purchases = UserData.Data?.productBuyeds;
            if (purchases == null)
                return false;

            for (int i = 0; i < purchases.Count; i++)
            {
                if (purchases[i].productId == productId)
                    return true;
            }

            return false;
        }

        public DateTime NowUtc => DateTime.UtcNow;
        public IOfferHistory History { get; }
        public IOfferSessionTracker Session { get; }
    }
}
