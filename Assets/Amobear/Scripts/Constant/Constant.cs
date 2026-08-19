
using UnityEngine;

public class Constant
{
    public class SDK
    {
        public const string ADJUST_APP_TOKEN_ANDROID = "idx88rnqbxfk";
        public const string ADJUST_APP_TOKEN_IOS = "aivp2hp1z85c";

        public const string ADJUST_IAP_TOKEN_ANDROID = "6n8d62";
        public const string ADJUST_IAP_TOKEN_IOS = "dwbo39";

        public const string APPMETRICA_KEY_ANDROID = "99eabdfd-2fdd-4975-96b7-4a34db75d43f";
        public const string APPMETRICA_KEY_IOS = "5934b9e7-3a54-4988-a19c-f299852425f5";

        public static string adjustAppToken => IsAndroid ? ADJUST_APP_TOKEN_ANDROID : ADJUST_APP_TOKEN_IOS;
        public static string adjustIapToken => IsAndroid ? ADJUST_IAP_TOKEN_ANDROID : ADJUST_IAP_TOKEN_IOS;

        public static string adsCustom1 => "";
        public static string adsCustom2 => "";
        public static string iapCustom1 => "";
        public static string iapCustom2 => "";

        private static bool IsAndroid => Application.platform == RuntimePlatform.Android;
    }

    public class AdmobKeys
    {
        public static string interstitialID_High => "";
        public static string interstitialID_Medium => "";
        public static string interstitialID => "";

        public static string rewardedID_High => "";
        public static string rewardedID_Medium => "";
        public static string rewardedID => "";
    }
    public class MaxKeys
    {
        public static string bannerID => IsAndroid ? "0e7a019f3bd04496" : "a7b4f5902119201e";

        public static string interstitialID_High => IsAndroid ? "98d4fafd94695c80" : "7f5832514f67949e";
        public static string interstitialID_Medium => IsAndroid ? "3730e50204a17f55" : "068566c31ba7772f";
        public static string interstitialID => IsAndroid ? "0e8dd5b343e21a18" : "36c5d6927e3f67ff";

        public static string rewardedID_High => IsAndroid ? "0dc68214ef0a3d5d" : "24669d0e35d87f41";
        public static string rewardedID_Medium => IsAndroid ? "6a6708b4061f2eee" : "8f081cab99e56c0b";
        public static string rewardedID => IsAndroid ? "d68c7ee4f7e5c363" : "c605ecdddf77986a";

        private static bool IsAndroid => Application.platform == RuntimePlatform.Android;
    }


    public class PlayerPrefs
    {
        public const string LAST_LOGIN_TIME = "lastLoginTime";

        public const string MAX_REWARD_BOOSTER_INDAY = "MAX_REWARD_BOOSTER_INDAY";
        public const string MAX_REWARD_BOOSTER_INDAY_IAP = "MAX_REWARD_BOOSTER_INDAY_IAP";
        public const string CURRENT_REWARD_BOOSTER_INDAY = "CURRENT_REWARD_BOOSTER_INDAY";

        public const string MAX_REWARD_OTHER_INDAY = "MAX_REWARD_OTHER_INDAY";
        public const string MAX_REWARD_OTHER_INDAY_IAP = "MAX_REWARD_OTHER_INDAY_IAP";
        public const string CURRENT_REWARD_OTHER_INDAY = "CURRENT_REWARD_OTHER_INDAY";
        public const string CURRENT_REWARD_BAR_INDAY = "CURRENT_REWARD_BAR_INDAY";

        #region Shop
        public const string HAS_PURCHASED_NO_ADS_PACK = "HasPurchasedNoAdsPack";
        public const string NO_ADS_PACK = "no_ads";
        #endregion

    }
}

