namespace VCGames.LiveOps.Analytics.Game
{
    public static class ElementId
    {
        public const string BtnPlay = "btn_play";
        public const string BtnShop = "btn_shop";
        public const string BtnLeaderboard = "btn_leaderboard";
        public const string BtnSettings = "btn_settings";
        public const string BtnClose = "btn_close";
        public const string BtnBack = "btn_back";
        public const string BtnRetry = "btn_retry";
        public const string BtnQuit = "btn_quit";
        public const string BtnNextLevel = "btn_next_level";
        public const string BtnContinue = "btn_continue";
        public const string BtnWatchAd = "btn_watch_ad";
        public const string BtnBuyBooster = "btn_buy_booster";
        public const string BtnUseBoosterUndo = "btn_use_booster_undo";
        public const string BtnUseBoosterShuffle = "btn_use_booster_shuffle";
        public const string BtnUseBoosterAddSlot = "btn_use_booster_add_slot";
        public const string BtnUseBoosterRemoveColor = "btn_use_booster_remove_color";
        public const string BtnRefillLife = "btn_refill_life";
        public const string BtnRateUs = "btn_rate_us";
        public const string BtnPurchase = "btn_purchase";
    }

    public static class Source
    {
        public const string Coin = "coin";
        public const string RewardedAd = "rewarded_ad";
        public const string Iap = "iap";
        public const string LevelWin = "level_win";
        public const string DailyBonus = "daily_bonus";
        public const string LifeRegen = "life_regen";
    }

    public static class Sink
    {
        public const string BuyBooster = "buy_booster";
        public const string BoosterUndo = "booster_undo";
        public const string BoosterShuffle = "booster_shuffle";
        public const string BoosterAddSlot = "booster_add_slot";
        public const string BoosterRemoveColor = "booster_remove_color";
        public const string PlayLevel = "play_level";
    }

    public static class ResourceType
    {
        public const string Coin = "coin";
        public const string Life = "life";
        public const string RemoveAds = "remove_ads";
        public const string BoosterUndo = "booster_undo";
        public const string BoosterShuffle = "booster_shuffle";
        public const string BoosterAddSlot = "booster_add_slot";
        public const string BoosterRemoveColor = "booster_remove_color";
    }

    public static class ScreenName
    {
        public const string Loading = "loading";
        public const string Settings = "settings";
        public const string MagicStreakPopup = "magic_streak_popup";
        public const string AddSlotPreUsePopup = "add_slot_pre_use_popup";
        public const string RemoveColorPreUsePopup = "remove_color_pre_use_popup";
        public const string ShuffleBoosterPreUsePopup = "shuffle_booster_pre_use_popup";
        public const string UndoBoosterPreUsePopup = "undo_booster_pre_use_popup";
        public const string ComingSoon = "coming_soon";
    }

    public static class TutorialType
    {
        public const string FirstLevel = "first_level";
        public const string UndoBooster = "undo_booster";
        public const string ShuffleBooster = "shuffle_booster";
        public const string AddSlotBooster = "add_slot_booster";
        public const string RemoveColorBooster = "remove_color_booster";
    }

    public static class PurchaseWhere
    {
        public const string OutOfMovesPopup = "out_of_moves_popup";
        public const string StarterPack = "starter_pack";
        public const string MiniShop = "mini_shop";
        public const string RemoveAdsOffer = "remove_ads_offer";
        public const string Shop = "shop";
    }

    public static class LiveopsEventId
    {
        public const string Journey = "journey";
        public const string WeeklyReward = "weekly_reward";
        public const string MagicStreak = "magic_streak";
    }
}
