using System;
using System.Collections.Generic;
using Amobear.Core;

public enum AmoreFailReason
{
    Normal,
    Replay,
    BackToHome,
    ResetProcess,
}

public static class AmoreCoreLog
{
    private static readonly int[] EmptyCounts = new int[4];

    public static bool IsLicensed => AmobearLicense.IsLicensed;

    public static bool IsReady => AmobearBridge.IsInitialized && AnalyticManager.Instance != null;

    public static bool IsDebug
    {
        get => AnalyticManager.Instance != null && AnalyticManager.Instance.IsDebug;
        set { if (AnalyticManager.Instance != null) AnalyticManager.Instance.IsDebug = value; }
    }

    public static DateTime SessionStartUtc => AmobearCoreData.SessionStartUtc;
    public static int DayPlayed => AmobearCoreData.DayPlayed;
    public static int PlayIndex => AmobearCoreData.PlayIndex;
    public static int LevelFailed => AmobearCoreData.LevelFailed;
    public static int WinStreak => AmobearCoreData.WinStreak;
    public static int LoseStreak => AmobearCoreData.LoseStreak;
    public static long TotalTimePlayInLevel => AmobearCoreData.TotalTimePlayInLevel;
    public static int ReviveAdsUsedInAttempt => AmobearCoreData.ReviveAdsUsedInAttempt;
    public static int ReviveCoinUsedInAttempt => AmobearCoreData.ReviveCoinUsedInAttempt;
    public static int ReviveAdsUsedUntilWin => AmobearCoreData.ReviveAdsUsedUntilWin;
    public static int ReviveCoinUsedUntilWin => AmobearCoreData.ReviveCoinUsedUntilWin;

    public static int[] BoosterUsedInAttempt() => ToArray(AmobearCoreData.BoosterUsedInAttempt);
    public static int[] BoosterUsedUntilWin() => ToArray(AmobearCoreData.BoosterUsedUntilWin);

    public static void BoosterUsed(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: AmobearCoreData.OnBoosterUsed(BoosterType.BOOSTER_1); break;
            case 1: AmobearCoreData.OnBoosterUsed(BoosterType.BOOSTER_2); break;
            case 2: AmobearCoreData.OnBoosterUsed(BoosterType.BOOSTER_3); break;
            case 3: AmobearCoreData.OnBoosterUsed(BoosterType.BOOSTER_4); break;
        }
    }

    public static void ReviveUsed(bool byAds) => AmobearCoreData.OnReviveUsed(byAds);

    public static void GoldEarned(int value) => AmobearCoreData.OnGoldEarned(value);

    public static void GameplayPause(long timePlay, int totalBlock, int totalBlockUnsolve) =>
        AmobearCoreData.OnGameplayPause(timePlay, totalBlock, totalBlockUnsolve);

    public static void ProfileStartGame() => AppMetricaProfile.LogProfileStartGame();

    public static void ProfileCoin() => AppMetricaProfile.LogProfileCoin();

    public static void ProfileHeart() => AppMetricaProfile.LogProfileHeart();

    public static void ProfileLevel(int levelMax, int levelDisplay) =>
        AppMetricaProfile.LogProfile(levelMax, levelDisplay);

    public static void LevelStart() => AnalyticManager.Instance?.LogLevelStart();

    public static void LevelComplete(int coinReward, int timePlay) =>
        AnalyticManager.Instance?.LogLevelComplete(coinReward, timePlay);

    public static void LevelFail(AmoreFailReason reason, long timePlay, int totalBlock, int totalBlockUnsolve) =>
        AnalyticManager.Instance?.LogLevelFail(timePlay, ToCoreReason(reason), totalBlock, totalBlockUnsolve);

    public static void AdsRvOffer(string pos, string adsId) =>
        AnalyticManager.Instance?.LogAdsRvOffer(pos, adsId);

    public static void AdsRvComplete(string pos, string adsId, bool isFirst, float revenue,
        int dailyReward, int duration, int coinRw, int adDetail) =>
        AnalyticManager.Instance?.LogAdsRvComplete(pos, adsId, isFirst, revenue, dailyReward, duration, coinRw, adDetail);

    public static void AdsIntOffer(string adsId) => AnalyticManager.Instance?.LogAdsIntOffer(adsId);

    public static void AdsIntComplete(string adsId, bool isFirst, float revenue,
        int dailyReward, int duration, int adDetail) =>
        AnalyticManager.Instance?.LogAdsIntComplete(adsId, isFirst, revenue, dailyReward, duration, adDetail);

    public static void IapOpen(string pos, string productId) =>
        AnalyticManager.Instance?.LogIAPOpen(ToAdsPos(pos), productId);

    public static void IapSuccess(string pos, string productId, bool isFirst, int coinBefore,
        float revenue, string currencyCode) =>
        AnalyticManager.Instance?.LogIAPSuccess(pos, productId, isFirst, coinBefore, revenue, currencyCode);

    public static void CoinTransaction(int amount, int balance, string where) =>
        AnalyticManager.Instance?.LogCoinTransaction(amount, balance, where);

    public static void LifeTransaction(int amount, int balance, bool isInfinity, string where) =>
        AnalyticManager.Instance?.LogLifeTransaction(amount, balance, isInfinity, where);

    private static FailReason ToCoreReason(AmoreFailReason reason) => reason switch
    {
        AmoreFailReason.Replay => FailReason.Replay,
        AmoreFailReason.BackToHome => FailReason.BackToHome,
        AmoreFailReason.ResetProcess => FailReason.ResetProcess,
        _ => FailReason.Normal,
    };

    private static AdsPos ToAdsPos(string pos) => pos switch
    {
        "in_game" => AdsPos.in_game,
        "shop" => AdsPos.shop,
        _ => AdsPos.home,
    };

    private static int[] ToArray(IReadOnlyList<int> source)
    {
        if (source == null) return EmptyCounts;

        var result = new int[source.Count];
        for (var i = 0; i < source.Count; i++) result[i] = source[i];
        return result;
    }
}
