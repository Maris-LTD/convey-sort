using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    public static class AdsConfirmGate
    {
        private static bool _shownThisSession;

        public static bool ShouldShow(int level)
        {
            return !_shownThisSession
                   && level == GameFlowConfig.AdsConfirmLevel
                   && !IsRemoveAdsPurchased();
        }

        public static void MarkShown()
        {
            _shownThisSession = true;
        }

        private static bool IsRemoveAdsPurchased()
        {
            IGamePurchaseHistory purchases = Eject.GetService<IGamePurchaseHistory>();
            return purchases != null && purchases.HasPurchasedMatching(GameFlowConfig.RemoveAdsProductKey);
        }
    }
}
