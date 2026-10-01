using Electron.Eject;
using Games.Core.Services;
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

        // ── Economy ───────────────────────────────────────────────────────────


        public static void CoinEarn(int amount, string liveOpsSource)
        {
            if (!AmoreCoreBridge.IsInitialized) return;

            if (liveOpsSource == LoaGame.Source.RewardedAd)
                AmoreAdsTracker.ReportRewardCoin(amount);

            if (amount > 0)
                AmoreCoreLog.GoldEarned(amount);

            Coin(amount, CoinEarnSource(liveOpsSource));
        }

        public static void CoinSpend(int amount, string liveOpsSink) =>
            Coin(-amount, CoinSpendSource(liveOpsSink));

        public static void LifeEarn(int gained, string liveOpsSource) =>
            Life(gained, LifeEarnSource(liveOpsSource));

        /// <param name="amount">DƯƠNG nếu nhận coin, ÂM nếu tiêu coin (theo sheet Event).</param>
        public static void Coin(int amount, string source)
        {
            if (!AmoreCoreBridge.IsInitialized) return;
            if (amount == 0 || string.IsNullOrEmpty(source)) return;
            var balance = Eject.GetService<IGameCoinData>()?.Coin ?? 0;   // gọi SAU khi số dư đã đổi
            AmoreDebug.Event("CoinTransaction",
                ("amount", amount), ("balance", balance), ("source", source));
            AmoreCoreLog.CoinTransaction(amount, balance, source);
            AmoreCoreLog.ProfileCoin();
        }

        /// <param name="amount">Số life thay đổi (dương khi được tăng).</param>
        public static void Life(int amount, string source)
        {
            if (!AmoreCoreBridge.IsInitialized) return;
            if (amount == 0 || string.IsNullOrEmpty(source)) return;
            IGameLiveData liveData = Eject.GetService<IGameLiveData>();
            var infinity = liveData?.IsUnlimitedLive ?? false;
            var balance = infinity ? -1 : liveData?.Life ?? 0;   // infinity -> gửi -1 (theo sheet)
            AmoreDebug.Event("LifeTransaction",
                ("amount", amount), ("balance", balance),
                ("is_life_infinity", infinity), ("source", source));
            AmoreCoreLog.LifeTransaction(amount, balance, infinity, source);
            AmoreCoreLog.ProfileHeart();
        }
    }
}
