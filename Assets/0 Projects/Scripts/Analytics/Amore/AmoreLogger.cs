using Amobear.Core;
using MNV;
using AmoreData = global::GameData;
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics.Amore
{

    public static class AmoreLogger
    {
        // ── Source hằng (theo sheet Event) ────────────────────────────────────
        public static class CoinSource
        {
            public const string Iap = "iap";
            public const string RefillLife = "refill_life";
            public const string BuyBooster = "buy_booster";
            public const string Revive = "revive";
        }

        public static class LifeSource
        {
            public const string Coin = "coin";
            public const string AdsBar = "ads_bar";
            public const string AdsMoreLife = "ads_more_life";
            public const string Iap = "iap";
            public const string CountDown = "count_down";
        }

        private static string CoinEarnSource(string source) => source switch
        {
            LoaGame.Source.Iap => CoinSource.Iap,
            _ => null,
        };

        private static string CoinSpendSource(string sink) => sink switch
        {
            LoaGame.Sink.RefillLife => CoinSource.RefillLife,
            LoaGame.Sink.BuyBooster => CoinSource.BuyBooster,
            LoaGame.Sink.Revive => CoinSource.Revive,
            _ => null,
        };

        private static string LifeEarnSource(string source) => source switch
        {
            LoaGame.Source.Coin => LifeSource.Coin,
            // Life từ rewarded ads chỉ đến từ MoreLivesPopup => ads_more_life (ballsort không có ads_bar cho life).
            LoaGame.Source.RewardedAd => LifeSource.AdsMoreLife,
            LoaGame.Source.Iap => LifeSource.Iap,
            LoaGame.Source.LifeRegen => LifeSource.CountDown,
            _ => null,
        };

        // ── IAP ───────────────────────────────────────────────────────────────

        public static void IapOpen(string purchaseWhere, string productId)
        {
            if (string.IsNullOrEmpty(productId)) return;

            if (purchaseWhere == LoaGame.PurchaseWhere.Shop) return;

            var position = AmorePosition.Current;   // IapOpen chỉ có home | in_game
            var ctx = AmoreContext.Current;
            AmoreDebug.Event("IapOpen", ctx,
                ("position", position), ("pack_id", productId), ("where_liveops", purchaseWhere));
            AnalyticManager.Instance?.LogIAPOpen(ctx, position, productId);
        }

        public static void IapSuccess(string purchaseWhere, string productId, float revenue, string currencyCode)
        {
            if (string.IsNullOrEmpty(productId)) return;

            var position = AmorePosition.ForPurchase(purchaseWhere);   // thêm giá trị shop
            var isFirst = AmoreData.buyIapCount <= 0;   // lần mua IAP đầu tiên
            var coinBefore = UserData.Data.coin;        // coin TRƯỚC khi cấp thưởng
            var ctx = AmoreContext.Current;

            AmoreDebug.Event("IapSuccess", ctx,
                ("position", position), ("pack_id", productId), ("is_first", isFirst),
                ("coin_before", coinBefore), ("amount", revenue), ("currency_code", currencyCode));
            AnalyticManager.Instance?.LogIAPSuccess(ctx, position, productId, isFirst,
                coinBefore, revenue, currencyCode);

            // Cập nhật counter để is_first/iap_amount lần sau đúng (GameData không tự persist).
            AmoreData.buyIapCount += 1;
            AmoreData.iapAmount += revenue;
            AmoreData.iapCurrency = currencyCode;
            AmoreCounters.Flush();   // tiền thật -> ghi disk ngay
        }

        // ── Economy ───────────────────────────────────────────────────────────


        public static void CoinEarn(int amount, string liveOpsSource)
        {

            if (liveOpsSource == LoaGame.Source.RewardedAd)
                AmoreAdsTracker.ReportRewardCoin(amount);

            Coin(amount, CoinEarnSource(liveOpsSource));
        }

        public static void CoinSpend(int amount, string liveOpsSink) =>
            Coin(-amount, CoinSpendSource(liveOpsSink));

        public static void LifeEarn(int gained, string liveOpsSource) =>
            Life(gained, LifeEarnSource(liveOpsSource));

        /// <param name="amount">DƯƠNG nếu nhận coin, ÂM nếu tiêu coin (theo sheet Event).</param>
        public static void Coin(int amount, string source)
        {
            if (amount == 0 || string.IsNullOrEmpty(source)) return;
            var balance = UserData.Data.coin;   // gọi SAU khi số dư đã đổi
            var ctx = AmoreContext.Current;
            AmoreDebug.Event("CoinTransaction", ctx,
                ("amount", amount), ("balance", balance), ("source", source));
            AnalyticManager.Instance?.LogCoinTransaction(ctx, amount, balance, source);
        }

        /// <param name="amount">Số life thay đổi (dương khi được tăng).</param>
        public static void Life(int amount, string source)
        {
            if (amount == 0 || string.IsNullOrEmpty(source)) return;
            var infinity = UserData.IsUnlimitedLife;
            var balance = infinity ? -1 : UserData.Data.life;   // infinity -> gửi -1 (theo sheet)
            var ctx = AmoreContext.Current;
            AmoreDebug.Event("LifeTransaction", ctx,
                ("amount", amount), ("balance", balance),
                ("is_life_infinity", infinity), ("source", source));
            AnalyticManager.Instance?.LogLifeTransaction(ctx, amount, balance, infinity, source);
        }
    }
}
