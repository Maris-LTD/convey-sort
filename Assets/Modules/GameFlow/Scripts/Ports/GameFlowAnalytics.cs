using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    public static class GameFlowAnalytics
    {
        public const string BtnPlay = "btn_play";
        public const string BtnShop = "btn_shop";
        public const string BtnLeaderboard = "btn_leaderboard";
        public const string BtnSettings = "btn_settings";
        public const string BtnClose = "btn_close";
        public const string BtnRetry = "btn_retry";
        public const string BtnQuit = "btn_quit";
        public const string BtnNextLevel = "btn_next_level";
        public const string BtnContinue = "btn_continue";
        public const string BtnWatchAd = "btn_watch_ad";
        public const string BtnRefillLife = "btn_refill_life";
        public const string BtnRateUs = "btn_rate_us";

        public const string ScreenHome = "home";
        public const string ScreenInGame = "in_game";

        public const string EntryReplay = "replay";

        public const string SinkRefillLife = "refill_life";
        public const string SinkRevive = "revive";

        public const string SourceCoin = "coin";
        public const string SourceDailyBonus = "daily_bonus";
        public const string SourceRewardedAd = "rewarded_ad";

        public static void Click(string elementId)
        {
            Eject.GetService<IUiAnalytics>()?.Click(elementId);
        }
    }
}
