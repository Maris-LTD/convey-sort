// Store counter cho hệ log Amore (chỉ còn các static field).
// Đã CẮT phần Awake cấu hình Amobear AdsManager/MaxSdkAdapter: ballsort dùng hệ ads riêng
// (MNV.Advertising.AdsManager) nên không route ads qua Amobear -> bỏ luôn phụ thuộc
// FirebaseManager/MaxSdk/AdsManager. Persist do BallSort.Analytics.Amore.AmoreCounters lo.
public class GameData
{
    public static int playIndex;
    public static int booster_1_UsedInLevel;
    public static int booster_2_UsedInLevel;
    public static int booster_4_UsedInLevel;
    public static int booster_3_UsedInLevel;
    public static int booster_1_UsedUntilEndLevel;
    public static int booster_2_UsedUntilEndLevel;
    public static int booster_3_UsedUntilEndLevel;
    public static int booster_4_UsedUntilEndLevel;

    public static int reviveAdsUsedInLevel;
    public static int buyIapCount;
    public static int claimIapCount;
    public static int reviveCoinUsedInLevel;
    public static int reviveAdsUsedUntilEndLevel;
    public static int reviveCoinUsedUntilInLevel;
    public static int totalBlockInLevel;
    public static int totalBlockUnsolveInLevel;
    public static long timePlayLevel;
    public static long totalTimePlayInLevel;
    public static int failed;
    public static int totalGold;
    public static float iapAmount;
    public static string iapCurrency;
    public static int dailyIntView;
    public static int dailyRvView;
    public static bool firstIntView;
    public static bool firstRvView;
    public static int totalRewardComplete;
    public static float totalRewardRevenue;
    public static int totalInterOffer;
    public static int totalInterComplete;
    public static float totalInterRevenue;
    public static int Booster_1_count;
    public static int Booster_2_count;
    public static int Booster_3_count;
    public static int Booster_4_count;
}
