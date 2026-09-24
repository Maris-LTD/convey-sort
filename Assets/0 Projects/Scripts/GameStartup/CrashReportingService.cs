using System;
using BallSort.Global;
using Electron.Eject;
using Games.Core.Services;
using Firebase.Crashlytics;
using Firebase.Extensions;
using Firebase.Installations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MNV
{
    public static class CrashReportingService
    {
        private const string KeyBuildVariant = "build_variant";
        private const string KeyAppVersion = "app_version";
        private const string KeyLevel = "level";
        private const string KeyScene = "scene";
        private const string KeyGraphicsApi = "graphics_api";
        private const string KeyProcessBits = "process_bits";
        private const string KeySystemMemoryMb = "system_memory_mb";

        private static bool _initialized;
        private static int _lastReportedLevel = -1;

        public static bool IsInitialized => _initialized;

        public static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            try
            {
                Crashlytics.ReportUncaughtExceptionsAsFatal = true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] ReportUncaughtExceptionsAsFatal failed: {e.Message}");
            }

            SetKey(KeyBuildVariant, AppBuildVariant.Current.ToString());
            SetKey(KeyAppVersion, Application.version);
            SetKey(KeyGraphicsApi, SystemInfo.graphicsDeviceType.ToString());
            SetKey(KeyProcessBits, IntPtr.Size == 8 ? "64" : "32");
            SetKey(KeySystemMemoryMb, SystemInfo.systemMemorySize.ToString());
            SetKey(KeyScene, SceneManager.GetActiveScene().name);

            ResolveUserId();

            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;

            RefreshLevel();

            Debug.Log("Crash Reporting Ready");
        }

        public static void RefreshLevel()
        {
            if (!_initialized)
                return;

            int level;

            try
            {
                IGameUserData userData = Eject.GetService<IGameUserData>();
                if (userData == null)
                    return;

                level = userData.Level;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] Read level failed: {e.Message}");

                return;
            }

            if (level == _lastReportedLevel)
                return;

            _lastReportedLevel = level;

            SetKey(KeyLevel, level.ToString());
        }

        public static void Log(string message)
        {
            if (!_initialized || string.IsNullOrEmpty(message))
                return;

            try
            {
                Crashlytics.Log(message);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] Log failed: {e.Message}");
            }
        }

        public static void Report(Exception exception)
        {
            if (!_initialized || exception == null)
                return;

            try
            {
                Crashlytics.LogException(exception);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] LogException failed: {e.Message}");
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SetKey(KeyScene, scene.name);

            RefreshLevel();
        }

        private static void ResolveUserId()
        {
            if (!string.IsNullOrEmpty(FirebaseInstallationId.Current))
            {
                SetUserId(FirebaseInstallationId.Current);

                return;
            }

            try
            {
                FirebaseInstallations.DefaultInstance
                    .GetIdAsync()
                    .ContinueWithOnMainThread(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            Debug.LogWarning($"[Crashlytics] Resolve user id failed: {task.Exception?.GetBaseException().Message}");

                            return;
                        }

                        SetUserId(task.Result);
                    });
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] Resolve user id failed: {e.Message}");
            }
        }

        private static void SetUserId(string id)
        {
            if (string.IsNullOrEmpty(id))
                return;

            try
            {
                Crashlytics.SetUserId(id);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] SetUserId failed: {e.Message}");
            }
        }

        private static void SetKey(string key, string value)
        {
            try
            {
                Crashlytics.SetCustomKey(key, value ?? string.Empty);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Crashlytics] SetCustomKey({key}) failed: {e.Message}");
            }
        }
    }
}
