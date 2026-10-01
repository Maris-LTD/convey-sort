using AdjustSdk;
using Games.Modules.Ads;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public static class AdjustManager
    {
        // Purchase verification của Adjust tra transaction qua App Store Server API, và endpoint
        // (production hay sandbox) đi theo environment của SDK. Build Production + transaction sandbox
        // (TestFlight/dev) => Apple trả không có transaction => code 20040 "Could not get transaction
        // info". Bật define ADJUST_SANDBOX ở build test nếu muốn verify chạy được khi test.
#if UNITY_EDITOR || ADJUST_SANDBOX
        private const AdjustEnvironment SdkEnvironment = AdjustEnvironment.Sandbox;
#else
        private const AdjustEnvironment SdkEnvironment = AdjustEnvironment.Production;
#endif

        // SDK cho phép 1-360s. Chỉ có tác dụng khi ATT status còn notDetermined (lần chạy đầu).
        private const int AttConsentWaitingSeconds = 120;

        private static bool isInitialized;

        public static bool IsInitialized => isInitialized;

        public static string EnvironmentName => SdkEnvironment.ToString();

        public static void Initialize()
        {
            if (isInitialized)
                return;

#if UNITY_ANDROID
            string appToken = "2balgc03c8n4";
#elif UNITY_IOS
        string appToken = "aj56w1wgjoqo";
#else
        string appToken = string.Empty;
#endif

            var config = new AdjustConfig(appToken, SdkEnvironment);

#if UNITY_IOS
            // Adjust gửi first session ngay lúc init, còn ATT dialog chỉ hiện sau InitAds (MAX terms
            // flow) nên chậm hơn 1-2s -> install bị ghi nhận không có IDFA dù user bấm Allow ngay sau
            // đó, và attribution chốt tại install nên không hồi tố được. Cờ này cho SDK giữ first
            // session tới khi user trả lời ATT; hết interval mà chưa trả lời thì SDK tự gửi.
            config.AttConsentWaitingInterval = AttConsentWaitingSeconds;
#endif

            Adjust.InitSdk(config);

            isInitialized = true;

            Debug.Log($"Adjust Initialized - Environment: {SdkEnvironment}, Token: {appToken}");
        }

        public static void TrackEvent(string eventToken)
        {
            if (!isInitialized)
                return;

            Adjust.TrackEvent(
                new AdjustEvent(eventToken));
        }

        public static void TrackEvent(string eventToken, Dictionary<string, string> parameters = null)
        {
            if (!isInitialized)
                return;

            var adjustEvent = new AdjustEvent(eventToken);

            if (parameters != null)
            {
                foreach (var pair in parameters)
                {
                    adjustEvent.AddCallbackParameter(
                        pair.Key,
                        pair.Value);
                }
            }

            Adjust.TrackEvent(adjustEvent);
        }

        public static void TrackAdRevenue(AdEventInfo adInfo)
        {
            if (!isInitialized)
                return;

            AdjustAdRevenue adjustAdRevenue = new AdjustAdRevenue(adInfo.MediationSource);

            adjustAdRevenue.SetRevenue(adInfo.Revenue, "USD");
            adjustAdRevenue.AdRevenueNetwork = adInfo.Network;
            adjustAdRevenue.AdRevenueUnit = adInfo.AdUnitId;
            adjustAdRevenue.AdRevenuePlacement = adInfo.Placement;

            Adjust.TrackAdRevenue(adjustAdRevenue);
        }

        // transactionId: Android = purchaseToken của Google, iOS = transactionId của StoreKit.
        // Verify + track doanh thu trong CÙNG một call: bản Verify... thuần chỉ xác thực, Adjust
        // không ghi nhận revenue -> ROAS IAP bằng 0.
        public static void VerifyAndTrackPurchase(
            string productId,
            string transactionId,
            double revenue,
            string currency,
            Action<AdjustPurchaseVerificationResult> onVerified)
        {
            if (!isInitialized)
            {
                onVerified?.Invoke(null);
                return;
            }

            var adjustEvent = new AdjustEvent(AdjustEvents.IAP)
            {
                ProductId = productId,
                DeduplicationId = transactionId,
            };

            if (revenue > 0d && !string.IsNullOrEmpty(currency))
                adjustEvent.SetRevenue(revenue, currency);

#if UNITY_IOS
            adjustEvent.TransactionId = transactionId;

            Adjust.VerifyAndTrackAppStorePurchase(adjustEvent, onVerified);
#elif UNITY_ANDROID
            adjustEvent.PurchaseToken = transactionId;

            Adjust.VerifyAndTrackPlayStorePurchase(adjustEvent, onVerified);
#else
            onVerified?.Invoke(null);
#endif
        }

        // Verify fail thì Adjust KHÔNG ghi event -> revenue IAP = 0. Track thẳng để không mất doanh
        // thu; DeduplicationId = transactionId nên Adjust tự chặn double count.
        public static void TrackPurchaseRevenue(
            string productId,
            string transactionId,
            double revenue,
            string currency)
        {
            if (!isInitialized)
                return;

            var adjustEvent = new AdjustEvent(AdjustEvents.IAP)
            {
                ProductId = productId,
                DeduplicationId = transactionId,
            };

            if (revenue > 0d && !string.IsNullOrEmpty(currency))
                adjustEvent.SetRevenue(revenue, currency);

            Adjust.TrackEvent(adjustEvent);
        }
    }

    public class AdjustEvents
    {
#if UNITY_ANDROID
        public const string IAP = "ry3fa9";
#elif UNITY_IOS
        public const string IAP = "guxk1i";
#else
        public const string IAP = "ry3fa9";
#endif
    }
}