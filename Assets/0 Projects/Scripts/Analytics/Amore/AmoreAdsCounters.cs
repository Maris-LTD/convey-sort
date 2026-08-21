using System;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    public static class AmoreAdsCounters
    {
        private const string P = "AMORE_C_";

        private static bool _loaded;

        private static bool _firstRvView;
        private static bool _firstIntView;
        private static int _dailyRvView;
        private static int _dailyIntView;
        private static int _buyIapCount;

        public static bool FirstRvView
        {
            get { EnsureLoaded(); return _firstRvView; }
            set { EnsureLoaded(); _firstRvView = value; }
        }

        public static bool FirstIntView
        {
            get { EnsureLoaded(); return _firstIntView; }
            set { EnsureLoaded(); _firstIntView = value; }
        }

        public static int DailyRvView
        {
            get { EnsureLoaded(); return _dailyRvView; }
            set { EnsureLoaded(); _dailyRvView = value; }
        }

        public static int DailyIntView
        {
            get { EnsureLoaded(); return _dailyIntView; }
            set { EnsureLoaded(); _dailyIntView = value; }
        }

        public static int BuyIapCount
        {
            get { EnsureLoaded(); return _buyIapCount; }
            set { EnsureLoaded(); _buyIapCount = value; }
        }

        public static void Load()
        {
            _loaded = true;
            _firstRvView = PlayerPrefs.GetInt(P + "firstRv", 1) == 1;
            _firstIntView = PlayerPrefs.GetInt(P + "firstInt", 1) == 1;
            _dailyRvView = PlayerPrefs.GetInt(P + "dailyRv", 0);
            _dailyIntView = PlayerPrefs.GetInt(P + "dailyInt", 0);
            _buyIapCount = PlayerPrefs.GetInt(P + "buyIap", 0);

            ResetDailyIfNewDay();
        }

        public static void Write()
        {
            EnsureLoaded();

            PlayerPrefs.SetInt(P + "firstRv", _firstRvView ? 1 : 0);
            PlayerPrefs.SetInt(P + "firstInt", _firstIntView ? 1 : 0);
            PlayerPrefs.SetInt(P + "dailyRv", _dailyRvView);
            PlayerPrefs.SetInt(P + "dailyInt", _dailyIntView);
            PlayerPrefs.SetInt(P + "buyIap", _buyIapCount);
        }

        public static void Flush()
        {
            Write();
            PlayerPrefs.Save();
        }

        private static void EnsureLoaded()
        {
            if (!_loaded) Load();
        }

        private static void ResetDailyIfNewDay()
        {
            var today = int.Parse(DateTime.UtcNow.ToString("yyyyMMdd"));
            if (PlayerPrefs.GetInt(P + "dailyDay", 0) == today) return;

            _dailyRvView = 0;
            _dailyIntView = 0;
            PlayerPrefs.SetInt(P + "dailyDay", today);
            Write();
        }
    }
}
