using Amobear.Core;
using MNV;
using AmoreData = global::GameData;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Facade Amore cho các event Status = 1 phải gọi từ call-site (vì cần biết ngữ cảnh):
    /// IapOpen, IapSuccess, CoinTransaction, LifeTransaction.
    ///
    /// ĐỘC LẬP với log LiveOps: call-site chỉ THÊM 1 dòng gọi hàm ở đây, không sửa/không xoá
    /// dòng nào của hệ LiveOps. Prefix log là [Amore].
    /// </summary>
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

        public static class Position
        {
            public const string Home = "home";
            public const string InGame = "in_game";
            public const string Shop = "shop";
        }

        // ── IAP ───────────────────────────────────────────────────────────────

        public static void IapOpen(string position, string productId)
        {
            if (string.IsNullOrEmpty(productId)) return;
            AmoreDebug.Log($"IapOpen pos={position} pack_id={productId}");
            AnalyticManager.Instance?.LogIAPOpen(position, productId);
        }

        public static void IapSuccess(string position, string productId, float revenue, string currencyCode)
        {
            if (string.IsNullOrEmpty(productId)) return;

            var isFirst = AmoreData.buyIapCount <= 0;   // lần mua IAP đầu tiên
            var coinBefore = UserData.Data.coin;        // coin TRƯỚC khi cấp thưởng

            AmoreDebug.Log($"IapSuccess pos={position} pack_id={productId} isFirst={isFirst} coinBefore={coinBefore} rev={revenue} {currencyCode}");
            AnalyticManager.Instance?.LogIAPSuccess(position, productId, isFirst, coinBefore, revenue, currencyCode);

            // Cập nhật counter để is_first/iap_amount lần sau đúng (GameData không tự persist).
            AmoreData.buyIapCount += 1;
            AmoreData.iapAmount += revenue;
            AmoreData.iapCurrency = currencyCode;
            AmoreCounters.Save();
        }

        // ── Economy ───────────────────────────────────────────────────────────

        /// <param name="amount">DƯƠNG nếu nhận coin, ÂM nếu tiêu coin (theo sheet Event).</param>
        public static void Coin(int amount, string source)
        {
            if (amount == 0) return;
            var balance = UserData.Data.coin;   // gọi SAU khi số dư đã đổi
            AmoreDebug.Log($"CoinTransaction amount={amount} balance={balance} source={source}");
            AnalyticManager.Instance?.LogCoinTransaction(amount, balance, source);
        }

        /// <param name="amount">Số life thay đổi (dương khi được tăng).</param>
        public static void Life(int amount, string source)
        {
            if (amount == 0) return;
            var infinity = UserData.IsUnlimitedLife;
            var balance = infinity ? -1 : UserData.Data.life;   // infinity -> gửi -1 (theo sheet)
            AmoreDebug.Log($"LifeTransaction amount={amount} balance={balance} infinity={infinity} source={source}");
            AnalyticManager.Instance?.LogLifeTransaction(amount, balance, infinity, source);
        }
    }
}
