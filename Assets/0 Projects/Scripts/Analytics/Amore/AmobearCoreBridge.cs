using System;
using Amobear.Core;
using BallSort.Analytics.Amore;
using MNV;
using UnityEngine;

/// <summary>
/// Bridge cho Amobear.Core DLL (data / config / time). ĐẶT Ở Assembly-CSharp (không ở asmdef
/// Amobear.Game) vì phải đọc dữ liệu game của ballsort (MNV.UserData, IBoosterInventory) —
/// asmdef không thể reference Assembly-CSharp.
///
/// Các counter riêng của Amore vẫn lưu trong Amobear GameData (assembly Amobear.Game, auto-referenced).
/// Hoàn toàn ĐỘC LẬP với log LiveOps: chỉ đọc, không sửa gì của hệ kia.
/// </summary>
public static class AmobearCoreBridge
{
    public static void Init()
    {
        AmobearBridge.Init(
            new GameDataBridge(),
            new GameConfigBridge(),
            new GameTimeBridge()
        );
    }
}

// ─── IAmobearDataBridge ──────────────────────────────────────────────────────

public class GameDataBridge : IAmobearDataBridge
{
    // ── Game info (đọc từ ballsort UserData) ───────────────────────────────────
    public int      CurrentLevelId   => UserData.Level;                 // level_id
    public int      LevelDisplay     => UserData.Level;                 // level_display
    public int      DaysPlayed       => AmoreSession.DaysPlayed;        // days_played
    public DateTime FirstTimeOpenApp => AmoreSession.FirstOpenUtc;      // time_since_install
    public DateTime LastTimeOpenApp  => AmoreSession.LastOpenUtc;       // time_since_open_app
    public bool     IsLifeInfinity   => UserData.IsUnlimitedLife;       // is_life_infinity
    public int      Heart            => UserData.Data.life;             // life_balance
    public int      TotalHeart       => UserData.MAX_LIFE;              // life_total
    public int      Gold             => UserData.Data.coin;             // coin_balance
    public float    TotalGold        => GameData.totalGold;             // coin_total
    public bool     IsCheating       => false;
    public bool     IsAdsOff         => false;

    // ── Ads data – read ────────────────────────────────────────────────────────
    public int   BuyIapCount         => GameData.buyIapCount;           // iap_success
    public float IapAmount           => GameData.iapAmount;             // iap_amount
    public string IapCurrency        => GameData.iapCurrency;           // iap_currency
    public int   DailyIntView        => GameData.dailyIntView;           // daily_int_views
    public int   DailyRvView         => GameData.dailyRvView;            // daily_rv_views
    public bool  FirstIntView        => GameData.firstIntView;
    public bool  FirstRvView         => GameData.firstRvView;
    public int   TotalInterOffer     => GameData.totalInterOffer;
    public int   TotalInterComplete  => GameData.totalInterComplete;
    public float TotalInterRevenue   => GameData.totalInterRevenue;
    public int   TotalRewardComplete => GameData.totalRewardComplete;
    public float TotalRewardRevenue  => GameData.totalRewardRevenue;

    // ── Ads data – write ───────────────────────────────────────────────────────
    public void IncrementDailyIntView()        => GameData.dailyIntView += 1;
    public void SetFirstIntViewFalse()         => GameData.firstIntView = false;
    public void IncrementTotalInterComplete()  => GameData.totalInterComplete += 1;
    public void IncrementTotalInterOffer()     => GameData.totalInterOffer += 1;
    public void AddTotalInterRevenue(float v)  => GameData.totalInterRevenue += v;
    public void IncrementDailyRvView()         => GameData.dailyRvView += 1;
    public void SetFirstRvViewFalse()          => GameData.firstRvView = false;
    public void IncrementTotalRewardComplete() => GameData.totalRewardComplete += 1;
    public void AddTotalRewardRevenue(float v) => GameData.totalRewardRevenue += v;

    // ── IAP data – write ───────────────────────────────────────────────────────
    public void IncrementBuyIapCount() => GameData.buyIapCount++;

    public void AddIapAmount(float amount, string currency)
    {
        GameData.iapAmount += amount;
        GameData.iapCurrency = currency;
    }

    public void IncrementClaimIapCount() => GameData.claimIapCount++;

    // ── Level data – read ──────────────────────────────────────────────────────
    public int  PlayIndex             => GameData.playIndex;
    public bool PlayingGamePlay       => true;
    public int  LevelFailed           => GameData.failed;
    public long TotalTimePlayInLevel  => GameData.totalTimePlayInLevel;

    public int  ReviveAdsUsedInLevel  => GameData.reviveAdsUsedInLevel;
    public int  ReviveCoinUsedInLevel => GameData.reviveCoinUsedInLevel;
    public int  ReviveCoinUntilEnd    => GameData.reviveCoinUsedUntilInLevel;

    // bc_1..bc_4 — theo THỨ TỰ UNLOCK, chưa unlock = 0 (xem AmoreBoosterMap).
    public int[] BoosterCounts => AmoreBoosterMap.Counts();

    // bu_1..bu_4 / but_1..but_4 — index cũng theo thứ tự unlock (AmoreAnalyticsAdapter ghi theo index đó).
    public int[] BoosterUsedInLevel => new[]
    {
        GameData.booster_1_UsedInLevel,
        GameData.booster_2_UsedInLevel,
        GameData.booster_3_UsedInLevel,
        GameData.booster_4_UsedInLevel,
    };

    public int[] BoosterUsedUntilEnd => new[]
    {
        GameData.booster_1_UsedUntilEndLevel,
        GameData.booster_2_UsedUntilEndLevel,
        GameData.booster_3_UsedUntilEndLevel,
        GameData.booster_4_UsedUntilEndLevel,
    };

    public int  UserGold                  => UserData.Data.coin;
    public int  UserHeart                 => UserData.Data.life;
    public long TimePlayLevel             => GameData.timePlayLevel;              // LevelFail time_play
    public int  TotalBlockInLevel         => GameData.totalBlockInLevel;          // object_total
    public int  TotalBlockUnsolveInLevel  => GameData.totalBlockUnsolveInLevel;   // object_unsolve
    public int  ReviveAdsUsedUntilEndLevel => GameData.reviveAdsUsedUntilEndLevel;

    // ── Level data – write ─────────────────────────────────────────────────────
    public void IncrementLevelFailed()           => GameData.failed++;
    public void AddTotalTimePlayInLevel(long ms) => GameData.totalTimePlayInLevel += ms;

    public int WinStreak  => UserData.WinStreakCount;
    public int LoseStreak => 0;
    public void SetPlayingGamePlay(bool value) { }
}

// ─── IAmobearAdsConfigBridge ─────────────────────────────────────────────────

public class GameConfigBridge : IAmobearAdsConfigBridge
{
    // Ads cadence của ballsort do hệ Ads riêng quản (AdsConfigService) -> để 0/bỏ qua ở đây.
    public float TimeInterAfterIAP              => 0;
    public float TimeInterInterval              => 0;
    public int   LevelShowAds                   => 0;
    public int   LevelShowAds2                  => 0;
    public int   LevelShowAds3                  => 0;
    public int   InterPhase1Interval            => 0;
    public int   InterPhase2Interval            => 0;
    public int   InterPhase3Interval            => 0;
    public int   InterCountToShowRemoveAds      => 0;
    public int   MaxTimeShowRemoveAdsPerSession => 0;
    public int   LevelShowRemoveAds             => 0;
}

// ─── IAmobearTimeBridge ──────────────────────────────────────────────────────

public class GameTimeBridge : IAmobearTimeBridge
{
    public bool     IsNewDay(long lastLoginUtc) => GameTime.IsNewDay(lastLoginUtc);
    public long     GetUtcTime()                => GameTime.GetUtcTime();
    public DateTime Now()                       => GameTime.Now();
    public string   ToIsoTimestamp(DateTime dt) => GameTime.ToIsoTimestamp(dt);
}
