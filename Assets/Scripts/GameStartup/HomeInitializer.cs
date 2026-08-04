using System;
using BallSort.Adapter;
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

        private void Start()
        {
            DontDestroyOnLoad(gameObject);

            StartCoroutine(InitializeServices());
        }

        private IEnumerator InitializeServices()
        {
            Debug.Log("=== Initialize Services ===");

            // Trước LiveOps: analytics phải chạy được cả khi LiveOps init hỏng — đó đúng là lúc
            // sdk_diagnostic cần log nhất. Không async, không chặn frame.
            InitAnalytics();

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

        // Đăng ký TRƯỚC AdsManager.Init vì chính nó gọi MaxSdk.InitializeSdk().
        MaxSdkCallbacks.OnSdkInitializedEvent += ReportAttStatusToAnalytics;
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

#if UNITY_IOS
        // Nguồn att_status là MAX chứ không phải ATTManager: project không cài
        // com.unity.ads.ios-support nên ATTrackingStatusBinding không tồn tại (xem ATTManager).
        //
        // Vì sao cần: att_status được stamp vào mọi consent_update, và eCPM nhóm denied thấp hơn hẳn
        // nhóm authorized — thiếu field này thì một cú tụt ARPDAU do tỷ lệ opt-in đổi bị chẩn nhầm
        // thành "game tệ đi".
        //
        // Nhãn `restored` cho MỌI lần khai: MAX chỉ cho biết trạng thái hiện tại, không cho biết user
        // vừa trả lời prompt hay đã trả lời từ lần cài trước. Thiếu một nhãn `prompt` còn hơn bịa ra
        // trong hồ sơ compliance một "quyết định" chưa từng xảy ra.
        private static void ReportAttStatusToAnalytics(MaxSdkBase.SdkConfiguration config)
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= ReportAttStatusToAnalytics;

            string status;
            switch (config.AppTrackingStatus)
            {
                case MaxSdkBase.AppTrackingStatus.Authorized:
                    status = AttStatus.Authorized;
                    break;
                case MaxSdkBase.AppTrackingStatus.Denied:
                    status = AttStatus.Denied;
                    break;
                case MaxSdkBase.AppTrackingStatus.Restricted:
                    status = AttStatus.Restricted;
                    break;
                case MaxSdkBase.AppTrackingStatus.NotDetermined:
                    status = AttStatus.NotDetermined;
                    break;
                default:
                    // Unavailable = máy < iOS 14, không có ATT. Khai `not_determined` ở đây là trộn
                    // "chưa hỏi" với "không hỏi được" vào cùng một con số.
                    return;
            }

            LiveOpsAnalytics.SetAttStatus(status, ConsentSource.Restored);
            Debug.Log($"Analytics ATT status: {status}");
        }
#endif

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
                // 1s thay vì mặc định 3s: chưa dùng remote config/AB nên không cần chờ config đầu
                // session. Bật lại ~3s khi dùng. Levels không phụ thuộc mốc này.
                ColdStartNetworkTimeout = TimeSpan.FromSeconds(1),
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