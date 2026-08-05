using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using ColorAMBPuzzle;

using Amobear.Core;
[DefaultExecutionOrder(-1000)]
public class GameData : MonoBehaviour
{
    private void Awake()
    {
        this.WaitUntil(
            condition: () => FirebaseManager.Instance != null && AdsManager.Instance != null,
            onComplete: () =>
            {
                // AmobearCoreBridge.Init() KHÔNG gọi ở đây nữa: bridge đã chuyển sang Assembly-CSharp
                // (Assets/0 Projects/Scripts/Analytics/Amore/AmobearCoreBridge.cs) để đọc được dữ liệu
                // game (MNV.UserData, IBoosterInventory) — asmdef Amobear.Game không reference được
                // Assembly-CSharp. AmoreAnalyticsAdapter gọi Init() lúc khởi động.
                AdsManager.Instance.Configure(new MaxSdkAdapter
                {
                    InitializeSdk = () => MaxSdk.InitializeSdk(),
                    LoadInterstitial = id => MaxSdk.LoadInterstitial(id),
                    LoadRewardedAd = id => MaxSdk.LoadRewardedAd(id),
                    IsInterstitialReady = id => MaxSdk.IsInterstitialReady(id),
                    IsRewardedAdReady = id => MaxSdk.IsRewardedAdReady(id),
                    ShowInterstitial = id => MaxSdk.ShowInterstitial(id),
                    ShowRewardedAd = id => MaxSdk.ShowRewardedAd(id),
                    ShowBanner = id => MaxSdk.ShowBanner(id),
                    HideBanner = id => MaxSdk.HideBanner(id),
                    SetExtraParameter = (k, v) => MaxSdk.SetExtraParameter(k, v),
                    SetInterstitialExtraParameter = (id, k, v) => MaxSdk.SetInterstitialExtraParameter(id, k, v),
                    SetRewardedAdExtraParameter = (id, k, v) => MaxSdk.SetRewardedAdExtraParameter(id, k, v),
                });
                AppMetricaProfile.LogProfileStartGame();
            }
        );
    }


    public void ResetTrackingDataWhenWin()
    {
        //booster_1_UsedInLevel = 0;
        //booster_2_UsedInLevel = 0;
        //booster_3_UsedInLevel = 0;
        //booster_4_UsedInLevel = 0;
        //reviveAdsUsedInLevel = 0;
        //reviveCoinUsedInLevel = 0;
        //totalTimePlayInLevel = 0;
        //playIndex = 0;
        //loseIndex = 0;
        //loseStreak = 0;
        //exitIndex = 0;
        //failed = 0;
    }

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
