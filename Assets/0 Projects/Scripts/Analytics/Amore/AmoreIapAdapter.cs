using Electron.Eject;
using Games.Core.Services;
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics.Amore
{
    public static class AmoreIapAdapter
    {
        public static void OfferShown(string purchaseWhere, string productId)
        {
            if (string.IsNullOrEmpty(productId)) return;

            if (purchaseWhere == LoaGame.PurchaseWhere.Shop) return;

            var position = AmorePosition.Current;   // IapOpen chỉ có home | in_game
            AmoreDebug.Event("IapOpen",
                ("position", position), ("pack_id", productId), ("where_liveops", purchaseWhere));
            AmoreCoreLog.IapOpen(position, productId);
        }

        public static void Purchased(string purchaseWhere, string productId, float revenue, string currencyCode)
        {
            if (string.IsNullOrEmpty(productId)) return;

            var position = AmorePosition.ForPurchase(purchaseWhere);   // thêm giá trị shop
            var isFirst = AmoreAdsCounters.BuyIapCount <= 0;
            var coinBefore = Eject.GetService<IGameCoinData>()?.Coin ?? 0;

            AmoreDebug.Event("IapSuccess",
                ("position", position), ("pack_id", productId), ("is_first", isFirst),
                ("coin_before", coinBefore), ("amount", revenue), ("currency_code", currencyCode));
            AmoreCoreLog.IapSuccess(position, productId, isFirst, coinBefore, revenue, currencyCode);

            AmoreAdsCounters.BuyIapCount += 1;
            AmoreAdsCounters.Flush();
        }
    }
}
