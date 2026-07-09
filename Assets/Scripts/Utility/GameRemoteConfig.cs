namespace MNV
{
    public static class GameRemoteConfig
    {
        public static int AutoSortPrice =>
            RemoteConfigManager.GetInt(RemoteConfigKey.AutoSortPrice, 100);

        public static int InterstitialInterval =>
            RemoteConfigManager.GetInt(RemoteConfigKey.OpenSlotPrice, 600);
    }

    public static class RemoteConfigKey
    {
        public const string AutoSortPrice = "booster_price_auto_sort";
        public const string OpenSlotPrice = "booster_price_open_slot";
    }
}