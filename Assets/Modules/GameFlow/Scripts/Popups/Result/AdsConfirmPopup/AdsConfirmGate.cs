using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    public static class AdsConfirmGate
    {
        private const int MinLevel = 15;
        private const string RemoveAdsKey = "removeAds";

        private static bool _shownThisSession;

        public static bool ShouldShow(int level)
        {
            return !_shownThisSession
                   && level == MinLevel
                   && !IsRemoveAdsPurchased();
        }

        public static void MarkShown()
        {
            _shownThisSession = true;
        }

        private static bool IsRemoveAdsPurchased()
        {
            IGamePurchaseHistory purchases = Eject.GetService<IGamePurchaseHistory>();
            return purchases != null && purchases.HasPurchasedMatching(RemoveAdsKey);
        }
    }
}
