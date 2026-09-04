using MNV;
using UnityEngine;

namespace BallSort.Adapter
{
    public static class GameConfigAdapter
    {
        private const int LightViewModeWorld = 0;
        private const int LightViewModeUi = 1;
        private const int LightViewModeBoth = 2;

        private const string BlockNoInternetKey = "BlockNoInternet";
        private const string BlockNoInternetCacheKey = "cfg_BlockNoInternet";

        private const string ForceQaVariantKey = "ForceQAVariant";
        private const string ForceQaVariantCacheKey = "cfg_ForceQAVariant";

        private static int _blockNoInternetCache = -1;
        private static int _forceQaVariantCache = -1;

        public static int Version => RemoteConfigManager.Generation;

        public static bool ForceQaVariant
        {
            get
            {
                const bool defaultValue = false;

                if (!RemoteConfigManager.IsReady)
                {
                    return PlayerPrefs.GetInt(ForceQaVariantCacheKey, defaultValue ? 1 : 0) == 1;
                }

                bool remoteValue = RemoteConfigManager.GetBool(ForceQaVariantKey, defaultValue);
                int flag = remoteValue ? 1 : 0;

                if (_forceQaVariantCache != flag)
                {
                    _forceQaVariantCache = flag;
                    PlayerPrefs.SetInt(ForceQaVariantCacheKey, flag);
                }

                return remoteValue;
            }
        }

        public static bool BlockNoInternet
        {
            get
            {
                const bool defaultValue = true;

                if (!RemoteConfigManager.IsReady)
                {
                    return PlayerPrefs.GetInt(BlockNoInternetCacheKey, defaultValue ? 1 : 0) == 1;
                }

                bool remoteValue = RemoteConfigManager.GetBool(BlockNoInternetKey, defaultValue);
                int flag = remoteValue ? 1 : 0;

                if (_blockNoInternetCache != flag)
                {
                    _blockNoInternetCache = flag;
                    PlayerPrefs.SetInt(BlockNoInternetCacheKey, flag);
                }

                return remoteValue;
            }
        }

        public static int LevelForcePlay
        {
            get
            {
                const int defaultValue = 5;
                int remoteValue = RemoteConfigManager.GetInt("LevelForcePlay", defaultValue);
                return remoteValue;
            }
        }

        public static int LevelTox2WinReward
        {
            get
            {
                const int defaultValue = 10;
                int remoteValue = RemoteConfigManager.GetInt("LevelTox2WinReward", defaultValue);
                return remoteValue;
            }
        }

        public static int DefaultCoin
        {
            get
            {
                const int defaultValue = 100;
                int remoteValue = RemoteConfigManager.GetInt("DefaultCoin", defaultValue);
                return remoteValue;
            }
        }
        
        public static int WinCoin
        {
            get
            {
                const int defaultValue = 20;
                int remoteValue = RemoteConfigManager.GetInt("WinCoin", defaultValue);
                return remoteValue;
            }
        }

        public static int HardMultiplier
        {
            get
            {
                const int defaultValue = 3;
                int remoteValue = RemoteConfigManager.GetInt("HardMultiplier", defaultValue);
                return remoteValue;
            }
        }

        public static int SuperHardMultiplier
        {
            get
            {
                const int defaultValue = 5;
                int remoteValue = RemoteConfigManager.GetInt("SuperHardMultiplier", defaultValue);
                return remoteValue;
            }
        }

        public static string BoosterUnlock
        {
            get
            {
                const string defaultValue = "0_4|1_8|2_15|3_18";
                string remoteValue = RemoteConfigManager.GetString("BoosterUnlock", defaultValue);
                return string.IsNullOrEmpty(remoteValue) ? defaultValue : remoteValue;
            }
        }

        public static int DefaultBooster
        {
            get
            {
                const int defaultValue = 1;
                int remoteValue = RemoteConfigManager.GetInt("DefaultBooster", defaultValue);
                return remoteValue;
            }
        }

        public static int CoinRefillLives
        {
            get
            {
                const int defaultValue = 900;
                int remoteValue = RemoteConfigManager.GetInt("CoinRefillLives", defaultValue);
                return remoteValue;
            }
        }
        
        public static int CoinContinue
        {
            get
            {
                const int defaultValue = 900;
                int remoteValue = RemoteConfigManager.GetInt("CoinContinue", defaultValue);
                return remoteValue;
            }
        }

        public static int BoosterPerPurchase
        {
            get
            {
                const int defaultValue = 1;
                int remoteValue = RemoteConfigManager.GetInt("BoosterPerPurchase", defaultValue);
                return remoteValue;
            }
        }

        public static string BoosterCoinPrices
        {
            get
            {
                const string defaultValue = "Undo:300|Shuffle:300|Extra Capacity:600|Remove Color:600";
                string remoteValue = RemoteConfigManager.GetString("BoosterCoinPrices", defaultValue);
                return string.IsNullOrEmpty(remoteValue) ? defaultValue : remoteValue;
            }
        }

        // Format: startDayOfWeek(1=Mon..7=Sun),durationDays,startHour
        public static string LeaderboardSeasonConfig
        {
            get
            {
                const string defaultValue = "1,7,0";
                string remoteValue = RemoteConfigManager.GetString("LeaderboardSeasonConfig", defaultValue);
                return string.IsNullOrEmpty(remoteValue) ? defaultValue : remoteValue;
            }
        }

        public static int LeaderboardFirstTryScore
            => RemoteConfigManager.GetInt("LeaderboardFirstTryScore", 3);

        public static int LeaderboardWinScore
            => RemoteConfigManager.GetInt("LeaderboardWinScore", 1);

        public static int LeaderboardBotCount
            => RemoteConfigManager.GetInt("LeaderboardBotCount", 29);

        public static int QuickSpamLevel
        {
            get
            {
                const int defaultValue = 5;
                int remoteValue = RemoteConfigManager.GetInt("QuickSpamLevel", defaultValue);
                return remoteValue;
            }
        }

        public static int LeaderboardUnlockLevel
        {
            get
            {
                const int defaultValue = 30;
                int remoteValue = RemoteConfigManager.GetInt("LeaderboardUnlockLevel", defaultValue);
                return remoteValue;
            }
        }

        public static string LevelBalanceConfig
        {
            get
            {
                const string defaultString = "H4sIAAAAAAAA/82QwQrCQAxEf0chgUxq+ztSqNBDtdCb0I93YgsrbERP4rJkBhLeThbamDTQzqSDwkxgUKc6taW2hrNCeEWW/jbMVx3nabgsB9fTUaf+Tgta+Y+BFRJRk7PGGk5jsY3t+sNM/Nzt2SRX9DctwapKjr9yorGvi5QV9gMMNawg62iFW1yW0GMYNTSN+N59iX3WBwoDbr/MAgAA";
                var remoteValue = RemoteConfigManager.GetString("LevelBalanceConfig", defaultString);
                return string.IsNullOrEmpty(remoteValue) ? defaultString : remoteValue;
            }
        }

        public static float MovingSpeedBalance
        {
            get
            {
                const float defaultValue = 0;
                var remoteValue = RemoteConfigManager.GetFloat("MovingSpeedBalance", defaultValue);
                return remoteValue;
            }
        }

        public static int LightViewMode
        {
            get
            {
                const int defaultValue = LightViewModeUi;
                var remoteValue = RemoteConfigManager.GetInt("LightViewMode", defaultValue);
                return remoteValue;
            }
        }

        public static bool IsWorldLightViewEnabled => LightViewMode != LightViewModeUi;

        public static bool IsUiLightViewEnabled => LightViewMode != LightViewModeWorld;

        public static int BackgroundImage
        {
            get
            {
                const int defaultValue = 0;
                var remoteValue = RemoteConfigManager.GetInt("BackgroundConfig", defaultValue);
                return remoteValue;
            }
        }
    }
}