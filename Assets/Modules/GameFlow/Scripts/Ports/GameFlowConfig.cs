using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class GameFlowConfig
    {
        private const string BlockNoInternetKey = "BlockNoInternet";
        private const string BlockNoInternetCacheKey = "cfg_BlockNoInternet";

        private static int _blockNoInternetCache = -1;

        public static int LevelForcePlay => GetInt("LevelForcePlay", 5);
        public static int LevelTox2WinReward => GetInt("LevelTox2WinReward", 10);
        public static int DefaultCoin => GetInt("DefaultCoin", 100);
        public static int WinCoin => GetInt("WinCoin", 20);
        public static int HardMultiplier => GetInt("HardMultiplier", 3);
        public static int SuperHardMultiplier => GetInt("SuperHardMultiplier", 5);
        public static int CoinRefillLives => GetInt("CoinRefillLives", 900);
        public static int CoinContinue => GetInt("CoinContinue", 900);
        public static int AdsConfirmLevel => GetInt("AdsConfirmLevel", 15);
        public static string RemoveAdsProductKey => GetString("RemoveAdsProductKey", "remove_ads");

        public static bool BlockNoInternet
        {
            get
            {
                const bool defaultValue = true;

                IGameRemoteConfig remote = Eject.GetService<IGameRemoteConfig>();
                if (remote == null || remote.Generation <= 0)
                    return PlayerPrefs.GetInt(BlockNoInternetCacheKey, defaultValue ? 1 : 0) == 1;

                bool remoteValue = remote.GetBool(BlockNoInternetKey, defaultValue);
                int flag = remoteValue ? 1 : 0;

                if (_blockNoInternetCache != flag)
                {
                    _blockNoInternetCache = flag;
                    PlayerPrefs.SetInt(BlockNoInternetCacheKey, flag);
                }

                return remoteValue;
            }
        }

        public static int CoinMultiplier(LevelDifficulty difficulty) => difficulty switch
        {
            LevelDifficulty.Hard => HardMultiplier,
            LevelDifficulty.SuperHard => SuperHardMultiplier,
            _ => 1
        };

        private static int GetInt(string key, int defaultValue)
        {
            IGameRemoteConfig remote = Eject.GetService<IGameRemoteConfig>();
            return remote != null ? remote.GetInt(key, defaultValue) : defaultValue;
        }

        private static string GetString(string key, string defaultValue)
        {
            IGameRemoteConfig remote = Eject.GetService<IGameRemoteConfig>();
            string value = remote?.GetString(key, defaultValue);
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }
    }
}
