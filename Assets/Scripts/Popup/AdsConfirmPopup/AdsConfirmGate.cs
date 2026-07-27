using System.Linq;

namespace MNV
{
    public static class AdsConfirmGate
    {
        private const int MinLevel = 15;
        private const string RemoveAdsKey = "removeAds";

        private static bool _shownThisSession;

        public static bool ShouldShow(int level)
        {
            return !_shownThisSession
                   && level >= MinLevel
                   && !IsRemoveAdsPurchased();
        }

        public static void MarkShown()
        {
            _shownThisSession = true;
        }

        private static bool IsRemoveAdsPurchased()
        {
            var bought = UserData.Data?.productBuyeds;
            return bought != null && bought.Any(x => x.productId.Contains(RemoveAdsKey));
        }
    }
}
