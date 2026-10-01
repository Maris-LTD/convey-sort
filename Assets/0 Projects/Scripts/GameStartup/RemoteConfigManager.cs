using System;
using Firebase;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using UnityEngine;

namespace MNV
{
    public static class RemoteConfigManager
    {
        public static bool IsReady { get; private set; }
        public static bool IsFetching { get; private set; }
        public static int Generation { get; private set; }

        public static event Action OnFetchSuccess;
        public static event Action<string> OnFetchFailed;

        public static void Fetch(Action<bool> callback = null, TimeSpan? cacheTime = null)
        {
            if (IsFetching)
            {
                Debug.LogWarning("[RemoteConfig] Fetch is already running.");
                SafeInvoke(callback, false);
                return;
            }

            IsFetching = true;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            TimeSpan finalCacheTime = cacheTime ?? TimeSpan.Zero;
#else
            TimeSpan finalCacheTime = cacheTime ?? TimeSpan.FromHours(1);
#endif

            try
            {
                FirebaseRemoteConfig.DefaultInstance
                    .FetchAsync(finalCacheTime)
                    .ContinueWithOnMainThread(fetchTask =>
                    {
                        if (fetchTask.IsCanceled)
                        {
                            Fail("Fetch canceled.", callback);
                            return;
                        }

                        if (fetchTask.IsFaulted)
                        {
                            Fail($"Fetch faulted: {fetchTask.Exception}", callback);
                            return;
                        }

                        FirebaseRemoteConfig.DefaultInstance
                            .ActivateAsync()
                            .ContinueWithOnMainThread(activateTask =>
                            {
                                if (activateTask.IsCanceled)
                                {
                                    Fail("Activate canceled.", callback);
                                    return;
                                }

                                if (activateTask.IsFaulted)
                                {
                                    Fail($"Activate faulted: {activateTask.Exception}", callback);
                                    return;
                                }

                                IsReady = true;
                                IsFetching = false;
                                Generation++;

                                SafeInvoke(OnFetchSuccess);

                                LogFetchedTemplate();

                                SafeInvoke(callback, true);
                            });
                    });
            }
            catch (Exception e)
            {
                Fail($"Fetch exception: {e}", callback);
            }
        }

        private static void LogFetchedTemplate()
        {
            try
            {
                var config = FirebaseRemoteConfig.DefaultInstance;

                Debug.Log($"[RemoteConfig] Fetch and activate success. " +
                    $"project={FirebaseApp.DefaultInstance.Options.ProjectId} · " +
                    $"status={config.Info.LastFetchStatus} @ {config.Info.FetchTime:HH:mm:ss} · " +
                    $"{config.AllValues.Count} keys: {string.Join(", ", config.AllValues.Keys)}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[RemoteConfig] Fetch and activate success. Log template failed: {e.Message}");
            }
        }

        public static bool HasKey(string key)
        {
            if (!IsValidKey(key))
                return false;

            try
            {
                ConfigValue value = FirebaseRemoteConfig.DefaultInstance.GetValue(key);
                return value.Source != ValueSource.StaticValue;
            }
            catch (Exception e)
            {
                Debug.LogError($"[RemoteConfig] HasKey failed. Key: {key}, Error: {e}");
                return false;
            }
        }

        public static bool GetBool(string key, bool defaultValue = false)
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            return value.BooleanValue;
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            double number = value.DoubleValue;

            if (Math.Abs(number % 1) > double.Epsilon)
            {
                Debug.LogWarning(
                    $"[RemoteConfig] Key '{key}' has decimal value ({number}) but is read as int.");
            }

            return (int)number;
        }

        public static long GetLong(string key, long defaultValue = 0)
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            double number = value.DoubleValue;

            if (Math.Abs(number % 1) > double.Epsilon)
            {
                Debug.LogWarning(
                    $"[RemoteConfig] Key '{key}' has decimal value ({number}) but is read as long.");
            }

            return (long)number;
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            return (float)value.DoubleValue;
        }

        public static double GetDouble(string key, double defaultValue = 0d)
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            return value.DoubleValue;
        }

        public static string GetString(string key, string defaultValue = "")
        {
            if (!TryGetConfigValue(key, out ConfigValue value))
                return defaultValue;

            string result = value.StringValue;

            if (string.IsNullOrEmpty(result))
                return defaultValue;

            return result;
        }

        public static T GetJson<T>(string key, T defaultValue = default)
        {
            string json = GetString(key, string.Empty);

            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning($"[RemoteConfig] JSON empty. Key: {key}");
                return defaultValue;
            }

            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[RemoteConfig] JSON parse failed. Key: {key}, Error: {e}");
                return defaultValue;
            }
        }

        private static bool TryGetConfigValue(string key, out ConfigValue value)
        {
            value = default;

            if (!IsReady)
            {
                Debug.LogWarning($"[RemoteConfig] Not ready. Use fallback. Key: {key}");
                return false;
            }

            if (!IsValidKey(key))
                return false;

            try
            {
                value = FirebaseRemoteConfig.DefaultInstance.GetValue(key);

                if (value.Source == ValueSource.StaticValue)
                {
                    Debug.LogWarning($"[RemoteConfig] Missing key: {key}");
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[RemoteConfig] Get value failed. Key: {key}, Error: {e}");
                return false;
            }
        }

        private static bool IsValidKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogError("[RemoteConfig] Key is null or empty.");
                return false;
            }

            return true;
        }

        private static void Fail(string message, Action<bool> callback)
        {
            IsReady = false;
            IsFetching = false;

            Debug.LogError($"[RemoteConfig] {message}");

            SafeInvoke(OnFetchFailed, message);
            SafeInvoke(callback, false);
        }

        private static void SafeInvoke(Action action)
        {
            try
            {
                action?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"[RemoteConfig] Callback exception: {e}");
            }
        }

        private static void SafeInvoke<T>(Action<T> action, T value)
        {
            try
            {
                action?.Invoke(value);
            }
            catch (Exception e)
            {
                Debug.LogError($"[RemoteConfig] Callback exception: {e}");
            }
        }
    }
}