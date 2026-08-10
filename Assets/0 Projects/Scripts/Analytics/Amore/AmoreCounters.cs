using System;
using UnityEngine;
using AmoreData = global::GameData;

namespace BallSort.Analytics.Amore
{

    public static class AmoreCounters
    {
        private const string P = "AMORE_C_";

        private static bool _loaded;


        private static void EnsureLoaded()
        {
            if (!_loaded) Load();
        }

      
        public static void Load()
        {
            _loaded = true;
            AmoreData.firstRvView = PlayerPrefs.GetInt(P + "firstRv", 1) == 1;   // 1 = chưa xem RV lần nào
            AmoreData.firstIntView = PlayerPrefs.GetInt(P + "firstInt", 1) == 1;

            AmoreData.dailyRvView = PlayerPrefs.GetInt(P + "dailyRv", 0);
            AmoreData.dailyIntView = PlayerPrefs.GetInt(P + "dailyInt", 0);

            AmoreData.totalRewardComplete = PlayerPrefs.GetInt(P + "rvComplete", 0);
            AmoreData.totalRewardRevenue = PlayerPrefs.GetFloat(P + "rvRevenue", 0f);
            AmoreData.totalInterOffer = PlayerPrefs.GetInt(P + "intOffer", 0);
            AmoreData.totalInterComplete = PlayerPrefs.GetInt(P + "intComplete", 0);
            AmoreData.totalInterRevenue = PlayerPrefs.GetFloat(P + "intRevenue", 0f);

            AmoreData.buyIapCount = PlayerPrefs.GetInt(P + "buyIap", 0);
            AmoreData.claimIapCount = PlayerPrefs.GetInt(P + "claimIap", 0);
            AmoreData.iapAmount = PlayerPrefs.GetFloat(P + "iapAmount", 0f);
            AmoreData.iapCurrency = PlayerPrefs.GetString(P + "iapCurrency", "");
            AmoreData.totalGold = PlayerPrefs.GetInt(P + "totalGold", 0);
            AmoreData.playIndex = PlayerPrefs.GetInt(P + "playIndex", 0);

            // Counter "đến khi hết level" phải sống qua retry / kill app.
            AmoreData.failed = PlayerPrefs.GetInt(P + "failed", 0);
            // Key đổi tên vì đơn vị đổi từ ms -> GIÂY (API Core mới nhận giây).
            AmoreData.totalTimePlayInLevel = long.TryParse(PlayerPrefs.GetString(P + "totalTimeSec", "0"), out var tt) ? tt : 0;
            AmoreData.booster_1_UsedUntilEndLevel = PlayerPrefs.GetInt(P + "but1", 0);
            AmoreData.booster_2_UsedUntilEndLevel = PlayerPrefs.GetInt(P + "but2", 0);
            AmoreData.booster_3_UsedUntilEndLevel = PlayerPrefs.GetInt(P + "but3", 0);
            AmoreData.booster_4_UsedUntilEndLevel = PlayerPrefs.GetInt(P + "but4", 0);
            AmoreData.reviveAdsUsedUntilEndLevel = PlayerPrefs.GetInt(P + "revAdsEnd", 0);
            AmoreData.reviveCoinUsedUntilInLevel = PlayerPrefs.GetInt(P + "revCoinEnd", 0);

            ResetDailyIfNewDay();
        }

        /// <summary>daily_rv_views / daily_int_views chỉ tính trong NGÀY.</summary>
        private static void ResetDailyIfNewDay()
        {
            var today = int.Parse(DateTime.UtcNow.ToString("yyyyMMdd"));
            if (PlayerPrefs.GetInt(P + "dailyDay", 0) == today) return;

            AmoreData.dailyRvView = 0;
            AmoreData.dailyIntView = 0;
            PlayerPrefs.SetInt(P + "dailyDay", today);
            Write();
        }


        public static void Write()
        {
            EnsureLoaded();

            PlayerPrefs.SetInt(P + "firstRv", AmoreData.firstRvView ? 1 : 0);
            PlayerPrefs.SetInt(P + "firstInt", AmoreData.firstIntView ? 1 : 0);
            PlayerPrefs.SetInt(P + "dailyRv", AmoreData.dailyRvView);
            PlayerPrefs.SetInt(P + "dailyInt", AmoreData.dailyIntView);

            PlayerPrefs.SetInt(P + "rvComplete", AmoreData.totalRewardComplete);
            PlayerPrefs.SetFloat(P + "rvRevenue", AmoreData.totalRewardRevenue);
            PlayerPrefs.SetInt(P + "intOffer", AmoreData.totalInterOffer);
            PlayerPrefs.SetInt(P + "intComplete", AmoreData.totalInterComplete);
            PlayerPrefs.SetFloat(P + "intRevenue", AmoreData.totalInterRevenue);

            PlayerPrefs.SetInt(P + "buyIap", AmoreData.buyIapCount);
            PlayerPrefs.SetInt(P + "claimIap", AmoreData.claimIapCount);
            PlayerPrefs.SetFloat(P + "iapAmount", AmoreData.iapAmount);
            PlayerPrefs.SetString(P + "iapCurrency", AmoreData.iapCurrency ?? "");
            PlayerPrefs.SetInt(P + "totalGold", AmoreData.totalGold);
            PlayerPrefs.SetInt(P + "playIndex", AmoreData.playIndex);

            PlayerPrefs.SetInt(P + "failed", AmoreData.failed);
            PlayerPrefs.SetString(P + "totalTimeSec", AmoreData.totalTimePlayInLevel.ToString());
            PlayerPrefs.SetInt(P + "but1", AmoreData.booster_1_UsedUntilEndLevel);
            PlayerPrefs.SetInt(P + "but2", AmoreData.booster_2_UsedUntilEndLevel);
            PlayerPrefs.SetInt(P + "but3", AmoreData.booster_3_UsedUntilEndLevel);
            PlayerPrefs.SetInt(P + "but4", AmoreData.booster_4_UsedUntilEndLevel);
            PlayerPrefs.SetInt(P + "revAdsEnd", AmoreData.reviveAdsUsedUntilEndLevel);
            PlayerPrefs.SetInt(P + "revCoinEnd", AmoreData.reviveCoinUsedUntilInLevel);
        }


        public static void Flush()
        {
            Write();
            PlayerPrefs.Save();
        }
    }
}
