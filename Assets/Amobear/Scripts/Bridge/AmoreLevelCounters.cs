using UnityEngine;

internal static class AmoreLevelCounters
{
    private const string Prefix = "amore_counters_";
    private const int BoosterSlots = 4;

    private static readonly int[] BoosterInAttempt = new int[BoosterSlots];
    private static readonly int[] BoosterUntilWin = new int[BoosterSlots];

    private static int _levelId;
    private static int _totalTimePlayInLevel;
    private static int _attemptTimeReported;
    private static int _reviveAdsInAttempt;
    private static int _reviveCoinInAttempt;
    private static int _reviveAdsUntilWin;
    private static int _reviveCoinUntilWin;
    private static bool _loaded;

    public static long TotalTimePlayInLevel(long currentAttemptSeconds)
    {
        Load();
        var pending = ClampSeconds(currentAttemptSeconds) - _attemptTimeReported;
        return pending > 0 ? _totalTimePlayInLevel + pending : _totalTimePlayInLevel;
    }

    public static int ReviveAdsUsedInAttempt
    {
        get { Load(); return _reviveAdsInAttempt; }
    }

    public static int ReviveCoinUsedInAttempt
    {
        get { Load(); return _reviveCoinInAttempt; }
    }

    public static int ReviveAdsUsedUntilWin
    {
        get { Load(); return _reviveAdsUntilWin; }
    }

    public static int ReviveCoinUsedUntilWin
    {
        get { Load(); return _reviveCoinUntilWin; }
    }

    public static int[] BoosterUsedInAttempt()
    {
        Load();
        return Copy(BoosterInAttempt);
    }

    public static int[] BoosterUsedUntilWin()
    {
        Load();
        return Copy(BoosterUntilWin);
    }

    public static void OnLevelStart(int levelId)
    {
        Load();
        if (levelId != _levelId)
        {
            _levelId = levelId;
            ResetLevelScope();
        }
        ResetAttemptScope();
        Save();
    }

    public static void OnBoosterUsed(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= BoosterSlots) return;

        Load();
        BoosterInAttempt[slotIndex] += 1;
        BoosterUntilWin[slotIndex] += 1;
        Save();
    }

    public static void OnReviveUsed(bool byAds)
    {
        Load();
        if (byAds)
        {
            _reviveAdsInAttempt += 1;
            _reviveAdsUntilWin += 1;
        }
        else
        {
            _reviveCoinInAttempt += 1;
            _reviveCoinUntilWin += 1;
        }
        Save();
    }

    public static void OnLevelFail(long timePlay)
    {
        Load();
        AdvanceTime(timePlay);
        Save();
    }

    public static void OnLevelComplete()
    {
        Load();
        ResetLevelScope();
        ResetAttemptScope();
        Save();
    }

    public static void OnGameplayPause(long timePlay)
    {
        Load();
        AdvanceTime(timePlay);
        Save();
        PlayerPrefs.Save();
    }

    private static void AdvanceTime(long timePlay)
    {
        var seconds = ClampSeconds(timePlay);
        if (seconds <= _attemptTimeReported) return;

        _totalTimePlayInLevel += seconds - _attemptTimeReported;
        _attemptTimeReported = seconds;
    }

    private static int ClampSeconds(long timePlay)
    {
        if (timePlay < 0) return 0;
        return timePlay > int.MaxValue ? int.MaxValue : (int)timePlay;
    }

    private static void ResetAttemptScope()
    {
        _attemptTimeReported = 0;
        _reviveAdsInAttempt = 0;
        _reviveCoinInAttempt = 0;
        for (var i = 0; i < BoosterSlots; i++) BoosterInAttempt[i] = 0;
    }

    private static void ResetLevelScope()
    {
        _totalTimePlayInLevel = 0;
        _reviveAdsUntilWin = 0;
        _reviveCoinUntilWin = 0;
        for (var i = 0; i < BoosterSlots; i++) BoosterUntilWin[i] = 0;
    }

    private static int[] Copy(int[] source)
    {
        var result = new int[BoosterSlots];
        for (var i = 0; i < BoosterSlots; i++) result[i] = source[i];
        return result;
    }

    private static void Load()
    {
        if (_loaded) return;
        _loaded = true;

        _levelId = PlayerPrefs.GetInt(Prefix + "level", 0);
        _totalTimePlayInLevel = PlayerPrefs.GetInt(Prefix + "total_time", 0);
        _attemptTimeReported = PlayerPrefs.GetInt(Prefix + "attempt_time", 0);
        _reviveAdsInAttempt = PlayerPrefs.GetInt(Prefix + "rv_ads_att", 0);
        _reviveCoinInAttempt = PlayerPrefs.GetInt(Prefix + "rv_coin_att", 0);
        _reviveAdsUntilWin = PlayerPrefs.GetInt(Prefix + "rv_ads_win", 0);
        _reviveCoinUntilWin = PlayerPrefs.GetInt(Prefix + "rv_coin_win", 0);

        for (var i = 0; i < BoosterSlots; i++)
        {
            BoosterInAttempt[i] = PlayerPrefs.GetInt(Prefix + "bu_att_" + i, 0);
            BoosterUntilWin[i] = PlayerPrefs.GetInt(Prefix + "bu_win_" + i, 0);
        }
    }

    private static void Save()
    {
        PlayerPrefs.SetInt(Prefix + "level", _levelId);
        PlayerPrefs.SetInt(Prefix + "total_time", _totalTimePlayInLevel);
        PlayerPrefs.SetInt(Prefix + "attempt_time", _attemptTimeReported);
        PlayerPrefs.SetInt(Prefix + "rv_ads_att", _reviveAdsInAttempt);
        PlayerPrefs.SetInt(Prefix + "rv_coin_att", _reviveCoinInAttempt);
        PlayerPrefs.SetInt(Prefix + "rv_ads_win", _reviveAdsUntilWin);
        PlayerPrefs.SetInt(Prefix + "rv_coin_win", _reviveCoinUntilWin);

        for (var i = 0; i < BoosterSlots; i++)
        {
            PlayerPrefs.SetInt(Prefix + "bu_att_" + i, BoosterInAttempt[i]);
            PlayerPrefs.SetInt(Prefix + "bu_win_" + i, BoosterUntilWin[i]);
        }
    }
}
