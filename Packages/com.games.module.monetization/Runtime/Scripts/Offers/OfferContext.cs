using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Monetization
{
    public class OfferContext : IOfferContext
    {
        private readonly IInterstitialWatchTracker _interstitial;

        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGamePurchaseHistory _purchases;

        public OfferContext(
            IOfferHistory history,
            IOfferSessionTracker session,
            IInterstitialWatchTracker interstitial)
        {
            History = history;
            Session = session;
            _interstitial = interstitial;
        }

        public int Level => _userData.Level;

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
            return _purchases.HasPurchased(productId);
        }

        public DateTime NowUtc => DateTime.UtcNow;
        public IOfferHistory History { get; }
        public IOfferSessionTracker Session { get; }
    }
}
