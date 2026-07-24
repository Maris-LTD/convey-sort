using System;
using BallSort.Adapter;
using Firebase;
using Firebase.Extensions;
using MNV.Advertising;
using MNV.Notification;
using System.Collections;
using UnityEngine;
using VCGames.LiveOps;

namespace MNV
{
    public class HomeInitializer : MonoBehaviour
    {
        public static bool FirebaseReady { get; private set; }
        public static bool AdjustReady { get; private set; }
        public static bool CMPReady { get; private set; }
        public static bool ATTReady { get; private set; }
        public static bool MAXReady { get; private set; }
        public static bool RemoteConfigReady { get; private set; }
        public static bool LiveOpsReady { get; private set; }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);

            StartCoroutine(InitializeServices());
        }

        private IEnumerator InitializeServices()
        {
            Debug.Log("=== Initialize Services ===");

            // Không chặn game
            StartCoroutine(InitFirebase());

            StartCoroutine(InitRemoteConfig());

            StartCoroutine(InitLiveOps());

            InitAdjust();

            // Home render xong
            yield return null;

            yield return new WaitForSeconds(1f);

            yield return InitCMP();

#if UNITY_IOS
        yield return InitATT();
#else
            ATTReady = true;
#endif

            if (AdsManager.Instance != null)
            {
                AdsManager.Instance.Init();
            }

            NotificationService.Init();
        }

        #region Firebase

        private IEnumerator InitFirebase()
        {
            bool done = false;

            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
                {
                    FirebaseReady = task.IsCompletedSuccessfully && task.Result == DependencyStatus.Available;
                    done = true;
                });

            yield return WaitUntilOrTimeout(() => done, 10f);

            Debug.Log($"Firebase Ready: {FirebaseReady}");
        }

        #endregion

        #region Adjust

        private void InitAdjust()
        {
            AdjustManager.Initialize();

            AdjustReady = true;

            Debug.Log($"Adjust Ready: {AdjustReady}");
        }

        #endregion

        #region CMP

        private IEnumerator InitCMP()
        {
            bool done = false;

            ConsentManager.ShowConsent(() =>
            {
                CMPReady = true;
                done = true;
            });

            yield return WaitUntilOrTimeout(() => done, 10f);

            Debug.Log($"CMP Ready: {CMPReady}");
        }

        #endregion

        #region ATT

        private IEnumerator InitATT()
        {
            bool done = false;

            ATTManager.RequestTracking(() =>
            {
                ATTReady = true;
                done = true;
            });

            yield return WaitUntilOrTimeout(() => done, 10f);

            Debug.Log($"ATT Ready: {ATTReady}");
        }

        #endregion

        #region Remote Config

        private IEnumerator InitRemoteConfig()
        {
            bool done = false;

            RemoteConfigManager.Fetch(success =>
            {
                RemoteConfigReady = success;
                done = true;
            });

            yield return WaitUntilOrTimeout(() => done, 20f);

            Debug.Log($"RemoteConfig Ready: {RemoteConfigReady}");
        }

        #endregion

        #region LiveOps

        private IEnumerator InitLiveOps()
        {
            // Không throw vì mạng — offline vẫn hoàn tất (cache → seed → bundled fallback).
            var initTask = LiveOps.Init(new LiveOpsOptions
            {
                GameId = "ballsort",
                LevelAdapter = new BallSortLevelAdapter(),
                // 1s thay vì mặc định 3s: version này chưa dùng RC/AB nên không cần chờ config kịp
                // về ở đầu session. Levels vẫn an toàn — bản mới áp trong-session qua late-activation
                // valve (không cần mở app lần hai); ngân sách nhỏ này chỉ để first install kịp thấy
                // lineup platform ở level 1 trước khi rơi về bundled. Khi bật RC/AB nên nâng lại ~3s.
                ColdStartNetworkTimeout = TimeSpan.FromSeconds(1),
            });

            yield return WaitUntilOrTimeout(() => initTask.IsCompleted, 20f);

            LiveOpsReady = initTask.IsCompletedSuccessfully;

            Debug.Log($"LiveOps Ready: {LiveOpsReady} (levels: {LiveOps.Levels.Count})");
            // ID để add vào Test Devices trên Console — log cho dev, overlay cho tester cầm bản
            // store (chạm 7 lần góc trên-trái → panel có nút Copy). Xem Documentation~/test-devices.md.
            Debug.Log($"LiveOps channel: {LiveOps.Channel} · DeviceId: {LiveOps.DeviceId} · UserId: {LiveOps.UserId}");
            LiveOpsTesterIdOverlay.Install();
        }

        #endregion

        #region Helper

        private IEnumerator WaitUntilOrTimeout(System.Func<bool> condition, float timeout)
        {
            float timer = 0;

            while (!condition())
            {
                timer += Time.unscaledDeltaTime;

                if (timer >= timeout)
                {
                    Debug.LogWarning($"Timeout after {timeout}s");

                    yield break;
                }

                yield return null;
            }
        }

        #endregion
    }
}