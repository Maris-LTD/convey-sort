using System;
using Firebase.RemoteConfig;

namespace MNV
{
    public static class RemoteConfigManager
    {
        public static void Fetch(Action callback)
        {
            FirebaseRemoteConfig.DefaultInstance.FetchAsync(TimeSpan.Zero).ContinueWith(task =>
                {
                    if (task.IsCompleted)
                    {
                        FirebaseRemoteConfig.DefaultInstance.ActivateAsync().ContinueWith(_ =>
                            {
                                callback?.Invoke();
                            });
                    }
                    else
                    {
                        callback?.Invoke();
                    }
                });
        }

        public static bool GetBool(string key, bool defaultValue = false)
        {
            try
            {
                return FirebaseRemoteConfig.DefaultInstance.GetValue(key).BooleanValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            try
            {
                return (int)FirebaseRemoteConfig.DefaultInstance.GetValue(key).LongValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        public static float GetFloat(string key, float defaultValue = 0)
        {
            try
            {
                return (float)FirebaseRemoteConfig.DefaultInstance.GetValue(key).DoubleValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        public static string GetString(string key, string defaultValue = "")
        {
            try
            {
                return FirebaseRemoteConfig.DefaultInstance.GetValue(key).StringValue;
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}