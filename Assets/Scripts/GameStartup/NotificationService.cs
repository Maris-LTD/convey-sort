using System;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
using Unity.Notifications.Android;
#endif

#if UNITY_IOS && !UNITY_EDITOR
using Unity.Notifications.iOS;
#endif

namespace MNV.Notification
{
    public static class NotificationService
    {
        private const string TAG = "[NotificationService]";
        private const string CONFIG_PATH = "NotificationConfig";
        private const string ENABLED_KEY = "notification_enabled";

#if UNITY_ANDROID && !UNITY_EDITOR
        private const string AndroidPostNotificationPermission =
            "android.permission.POST_NOTIFICATIONS";
#endif

        private static NotificationConfig config;

        public static bool IsEnabled =>
            PlayerPrefs.GetInt(ENABLED_KEY, 1) == 1;

        public static void SetEnabled(bool enabled)
        {
            PlayerPrefs.SetInt(ENABLED_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (!enabled)
            {
                ClearAll();

                Debug.Log($"{TAG} Disabled. Cleared all notifications.");
                return;
            }

            if (HasPermission())
            {
                RefreshSchedule();
            }
            else
            {
                RequestPermission();
            }
        }

        public static void Init()
        {
            LoadConfig();

            if (config == null)
            {
                Debug.LogWarning($"{TAG} Init failed. Config is null.");
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            RegisterAndroidChannel();
#endif

            ClearAll();

            if (HasPermission())
            {
                ScheduleAll();
            }
            else
            {
                Debug.Log($"{TAG} No permission. Skip schedule.");
            }

            Debug.Log($"{TAG} Init completed.");
        }

        public static void RequestPermission(Action<bool> callback = null)
        {
            if (HasPermission())
            {
                Debug.Log($"{TAG} Permission already granted.");

                callback?.Invoke(true);
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            RequestAndroidPermission(callback);
#elif UNITY_IOS && !UNITY_EDITOR
            RequestIOSPermission(callback);
#else
            Debug.Log($"{TAG} Editor permission granted.");

            RefreshSchedule();

            callback?.Invoke(true);
#endif
        }

        public static bool HasPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (GetAndroidSdkVersion() < 33)
                return true;

            return Permission.HasUserAuthorizedPermission(
                AndroidPostNotificationPermission);

#elif UNITY_IOS && !UNITY_EDITOR
            AuthorizationStatus status = iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus;

            return status == AuthorizationStatus.Authorized || status == AuthorizationStatus.Provisional;
#else
            return true;
#endif
        }

        private static void RefreshSchedule()
        {
            LoadConfig();

            if (config == null)
                return;

            ClearAll();
            ScheduleAll();
        }

        public static void ClearAll()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotificationCenter.CancelAllScheduledNotifications();
            AndroidNotificationCenter.CancelAllDisplayedNotifications();

#elif UNITY_IOS && !UNITY_EDITOR
            iOSNotificationCenter.RemoveAllScheduledNotifications();
            iOSNotificationCenter.RemoveAllDeliveredNotifications();
            iOSNotificationCenter.ApplicationBadge = 0;
#endif
        }

        private static void ScheduleAll()
        {
            if (!IsEnabled)
            {
                Debug.Log($"{TAG} Disabled by setting. Skip schedule.");
                return;
            }

            if (config.notifications == null ||
                config.notifications.Length == 0)
                return;

            DateTime now = DateTime.Now;

            for (int i = 0; i < config.notifications.Length; i++)
            {
                ScheduledNotification data = config.notifications[i];

                if (data == null)
                    continue;

                DateTime fireTime = now.Date
                    .AddDays(data.afterDays)
                    .AddHours(data.hour)
                    .AddMinutes(data.minute);

                if (fireTime <= now)
                    continue;

                Schedule(data.title, data.message, fireTime);
            }
        }

        private static void Schedule(
            string title,
            string message,
            DateTime fireTime)
        {
            if (string.IsNullOrEmpty(title) ||
                string.IsNullOrEmpty(message))
                return;

#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotification notification = new AndroidNotification
            {
                Title = title,
                Text = message,
                FireTime = fireTime,
                SmallIcon = "icon_0",
                LargeIcon = "icon_1"
            };

            AndroidNotificationCenter.SendNotification(
                notification,
                config.androidChannelId);

#elif UNITY_IOS && !UNITY_EDITOR
            iOSNotification notification = new iOSNotification
            {
                Identifier = Guid.NewGuid().ToString(),
                Title = title,
                Body = message,
                Badge = 1,
                ShowInForeground = false,
                ForegroundPresentationOption =
                    PresentationOption.Alert |
                    PresentationOption.Sound |
                    PresentationOption.Badge,
                Trigger = new iOSNotificationCalendarTrigger
                {
                    Year = fireTime.Year,
                    Month = fireTime.Month,
                    Day = fireTime.Day,
                    Hour = fireTime.Hour,
                    Minute = fireTime.Minute,
                    Second = fireTime.Second,
                    Repeats = false
                }
            };

            iOSNotificationCenter.ScheduleNotification(notification);

#else
            Debug.Log($"{TAG} Editor scheduled: {title} - {message} at {fireTime}");
#endif
        }

        private static void LoadConfig()
        {
            if (config != null)
                return;

            config = Resources.Load<NotificationConfig>(CONFIG_PATH);

            if (config == null)
            {
                Debug.LogError(
                    $"{TAG} Cannot load config at Resources/{CONFIG_PATH}.asset");
            }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static void RegisterAndroidChannel()
        {
            AndroidNotificationChannel channel =
                new AndroidNotificationChannel
                {
                    Id = config.androidChannelId,
                    Name = config.androidChannelName,
                    Importance = Importance.Default,
                    Description = config.androidChannelDescription,
                    CanShowBadge = true
                };

            AndroidNotificationCenter.RegisterNotificationChannel(channel);
        }

        private static void RequestAndroidPermission(Action<bool> callback)
        {
            PermissionCallbacks callbacks = new PermissionCallbacks();

            callbacks.PermissionGranted += permission =>
            {
                RefreshSchedule();
                callback?.Invoke(true);
            };

            callbacks.PermissionDenied += permission =>
            {
                callback?.Invoke(false);
            };

            callbacks.PermissionDeniedAndDontAskAgain += permission =>
            {
                callback?.Invoke(false);
            };

            Permission.RequestUserPermission(
                AndroidPostNotificationPermission,
                callbacks);
        }

        private static int GetAndroidSdkVersion()
        {
            using AndroidJavaClass versionClass =
                new AndroidJavaClass("android.os.Build$VERSION");

            return versionClass.GetStatic<int>("SDK_INT");
        }
#endif

#if UNITY_IOS && !UNITY_EDITOR
        private static void RequestIOSPermission(Action<bool> callback)
        {
            AuthorizationRequest request =
                new AuthorizationRequest(
                    AuthorizationOption.Alert |
                    AuthorizationOption.Badge |
                    AuthorizationOption.Sound,
                    true);

            request.Completed += status =>
            {
                bool granted =
                    status == AuthorizationStatus.Authorized ||
                    status == AuthorizationStatus.Provisional;

                if (granted)
                {
                    RefreshSchedule();
                }

                callback?.Invoke(granted);
            };
        }
#endif
    }
}