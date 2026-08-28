using System;
using BallSort.Adapter;
using BallSort.Global;
using Firebase;
using Firebase.Extensions;
using MNV.Advertising;
using MNV.Notification;
using System.Collections;
using UnityEngine;
using VCGames.LiveOps;
using VCGames.LiveOps.Analytics;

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
        public static bool AnalyticsReady { get; private set; }

        // Cổng cho Loading scene: true khi ATT/CMP đã đóng (hoặc timeout / không có gì để show).
        public static bool PrivacyFlowCompleted { get; private set; }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);

            StartCoroutine(InitializeServices());
        }

        private IEnumerator InitializeServices()
        {
            Debug.Log("=== Initialize Services ===");

            bool trackingEnabled = AppBuildVariant.TrackingEnabled;

            if (!trackingEnabled)
            {
                Debug.Log($"Build variant {AppBuildVariant.Current}: skip Firebase/Adjust/RemoteConfig/Analytics/Notification, giữ LiveOps levels.");
            }

            // Trước LiveOps: analytics phải chạy được cả khi LiveOps init hỏng — đó đúng là lúc
            // sdk_diagnostic cần log nhất. Không async, không chặn frame.
            if (trackingEnabled)
            {
                InitAnalytics();
            }

            // Không chặn game
            if (trackingEnabled)
            {
                StartCoroutine(InitFirebase());

                StartCoroutine(InitRemoteConfig());
            }

            // LiveOps là nguồn level của in-game (LevelLoader đọc LiveOps.Levels) nên chạy ở MỌI
            // variant — tắt nó là marketing/QA soi bộ level bundled thay vì bộ đang live.
            StartCoroutine(InitLiveOps());

            if (trackingEnabled)
            {
                InitAdjust();
            }

            // Home render xong
            yield return null;

            yield return new WaitForSeconds(1f);

            yield return InitAds();

            // Sau InitAds: xin quyền notification khi ATT/CMP dialog đã đóng, tránh 2 dialog hệ thống
            // chồng nhau trên iOS.
            if (trackingEnabled)
            {
                NotificationService.Init();
            }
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

            if (FirebaseReady) AmoreCoreEvents.FirebaseAvailable();
            else AmoreCoreEvents.FirebaseInitFail();

            Debug.Log($"Firebase Ready: {FirebaseReady}");
        }

        #endregion

        #region Adjust

        private void InitAdjust()
        {
            AdjustManager.Initialize();

            // Subscribe MaxSdkCallbacks trực tiếp (static, không cần MAX init xong) để không phụ
            // thuộc thứ tự Adjust/MAX trong chuỗi init.
            AdjustAdRevenueReporter.Enable();

            AdjustReady = true;

            Debug.Log($"Adjust Ready: {AdjustReady}");
        }

        #endregion

        #region Ads (MAX + CMP + ATT)

        // MAX Terms Flow (bật trong AppLovin Integration Manager) show ATT rồi CMP bên trong
        // InitializeSdk, và OnSdkInitializedEvent chỉ bắn sau khi flow đóng. Nên đây là cổng duy nhất
        // cho cả 3 cờ — đừng tự gọi ATT/CMP riêng nữa, sẽ hỏi user 2 lần.
        private IEnumerator InitAds()
        {
            if (!AppBuildVariant.AdsEnabledByDefault)
            {
                PrivacyFlowCompleted = true;

                Debug.Log($"Build variant {AppBuildVariant.Current}: skip MAX/CMP/ATT.");

                yield break;
            }

            if (AdsManager.Instance == null)
            {
                Debug.LogError("AdsManager.Instance is null. MAX/CMP/ATT skipped.");

                PrivacyFlowCompleted = true;

                yield break;
            }

            bool done = false;

            void OnMaxInitialized(MaxSdkBase.SdkConfiguration config)
            {
                MaxSdkCallbacks.OnSdkInitializedEvent -= OnMaxInitialized;

                MAXReady = true;
                CMPReady = true;
                done = true;

                // SdkConfiguration.AppTrackingStatus chỉ tồn tại khi target iOS (MaxSdkBase.cs:182).
#if UNITY_IOS
                // Unavailable = iOS < 14: không có gì để hỏi, vẫn tính là xong.
                ATTReady = config.AppTrackingStatus != MaxSdkBase.AppTrackingStatus.NotDetermined;

                string attStatus = config.AppTrackingStatus.ToString();
#else
                ATTReady = true;

                string attStatus = "N/A";
#endif

                Debug.Log($"MAX Ready: {MAXReady} · Geography: {config.ConsentFlowUserGeography} · ATT: {attStatus}");
            }

            MaxSdkCallbacks.OnSdkInitializedEvent += OnMaxInitialized;

            AdsManager.Instance.Init();

            // 30s vì flow có dialog chờ user bấm, không chỉ là network.
            yield return WaitUntilOrTimeout(() => done, 30f);

            MaxSdkCallbacks.OnSdkInitializedEvent -= OnMaxInitialized;

            // Set cả khi timeout: consent hỏng không được phép treo Loading scene mãi.
            PrivacyFlowCompleted = true;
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

            if (RemoteConfigReady) AmoreCoreEvents.RemoteConfigComplete();

            Debug.Log($"RemoteConfig Ready: {RemoteConfigReady}");
        }

        #endregion

        #region Analytics

        // API key KHÔNG phải secret — sống trong binary là thiết kế (như GA4/Amplitude), server xoay
        // key được mà không cần app update. Đừng đẩy vào ScriptableObject "cho an toàn".
        private const string AnalyticsApiKey = "vcak_TImGANp4IEilrdvMuWS9TZRyIDKe_hsWbuofAicAIgw";

        private void InitAnalytics()
        {
            try
            {
                LiveOpsAnalytics.Init(new AnalyticsOptions
                {
                    GameId = "ballsort",   // TRÙNG LiveOpsOptions.GameId
                    ApiKey = AnalyticsApiKey,
                    VerboseLogging = Debug.isDebugBuild,

                    // ProgressPctVersion KHÔNG khai ở đây: registry đã chốt version 2 và
                    // GameSchema tự nối vào SDK trước Awake. Override tay ở đây chỉ dùng khi game
                    // có nhiều mode với nghĩa progress khác nhau.
                });

                // KHÔNG gán `true` thẳng: Init chỉ ném khi options thiếu field. Lỗi khác (đĩa đầy,
                // không quyền ghi) bị nuốt bên trong SDK và module tắt hẳn — catch dưới không chạy,
                // nên gán tay là báo Ready đúng lúc analytics đang chết.
                AnalyticsReady = LiveOpsAnalytics.IsInitialized;
            }
            catch (Exception e)
            {
                // Chỉ throw khi options thiếu field bắt buộc — bug tích hợp. Nuốt ở đây để một dòng
                // config sai không kéo sập cả chuỗi init (Firebase/Adjust/CMP/Ads nằm sau nó).
                Debug.LogError($"Analytics init failed: {e}");
            }

            Debug.Log($"Analytics Ready: {AnalyticsReady}");
        }

        #endregion

        #region LiveOps

        private IEnumerator InitLiveOps()
        {
            var initTask = LiveOps.Init(new LiveOpsOptions
            {
                GameId = "ballsort",
                LevelAdapter = new BallSortLevelAdapter(),
                // 3s = mặc định của SDK, khai tường minh vì con số này có lịch sử: ballsort từng hạ
                // xuống 1s, và chính 1s đó mở rộng cửa sổ đua làm player chơi phải bản level cũ
                // (27–28/08). Mốc này KHÔNG phải deadline sống-còn của content, chỉ là "chờ mạng bao
                // lâu trước khi buông màn loading" — hết ngân sách thì Init vẫn trả về bằng cache.
                //
                // ⭐ Cửa sổ đua thật sự đã được đóng ở chỗ khác: cổng LiveOps.Levels.EnsureReadyAsync
                // (xem LevelLoader.EnsureReady) chốt content cho vị trí sắp chơi, nên activation
                // không còn chen được vào giữa cổng và lúc dựng board. 3s ở đây là tầng phòng vệ thứ
                // hai, và nó dồn phần chờ về màn loading — chỗ người chơi vốn đã chấp nhận đợi —
                // thay vì để cổng phải đợi ngay lúc vào màn.
                //
                // Remote config của game nằm ở Firebase (RemoteConfigManager), không phải LiveOps,
                // nên mốc này không quyết định độ tươi của config nào cả.
                ColdStartNetworkTimeout = TimeSpan.FromSeconds(3),
            });

            yield return WaitUntilOrTimeout(() => initTask.IsCompleted, 20f);

            LiveOpsReady = initTask.IsCompletedSuccessfully;

            // Init chỉ throw khi options sai — bug tích hợp, phải thấy ngay.
            if (initTask.IsFaulted)
            {
                Debug.LogError($"LiveOps init failed: {initTask.Exception?.GetBaseException()}");
            }

            Debug.Log($"LiveOps Ready: {LiveOpsReady} (levels: {LiveOps.Levels.Count})");
            // ID để admin add vào Test Devices trên Console. Tester bản store lấy bằng overlay:
            // chạm 7 lần góc trên-trái.
            // Debug.Log($"LiveOps channel: {LiveOps.Channel} · InstallId: {LiveOps.InstallId}");
            // LiveOpsTesterIdOverlay.Install();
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