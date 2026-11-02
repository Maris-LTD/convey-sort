using System;
using UnityEngine;

namespace MNV
{
    public static class RemoteConfigManager
    {
        public static bool IsReady => true;
        public static bool IsFetching => false;
        public static int Generation => 1;

        public static event Action OnFetchSuccess;
        public static event Action<string> OnFetchFailed;

        public static void Fetch(Action<bool> callback = null, TimeSpan? cacheTime = null)
        {
            callback?.Invoke(true);
            OnFetchSuccess?.Invoke();
        }

        public static bool HasKey(string key) => false;

        public static bool GetBool(string key, bool defaultValue = false) => defaultValue;

        public static int GetInt(string key, int defaultValue = 0) => defaultValue;

        public static long GetLong(string key, long defaultValue = 0) => defaultValue;

        public static float GetFloat(string key, float defaultValue = 0f) => defaultValue;

        public static double GetDouble(string key, double defaultValue = 0d) => defaultValue;

        public static string GetString(string key, string defaultValue = "") => defaultValue;

        public static T GetJson<T>(string key, T defaultValue = default) => defaultValue;
    }
}
