using AdjustSdk;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public static class AdjustManager
    {
        private static bool isInitialized;

        public static bool IsInitialized => isInitialized;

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

            var config = new AdjustConfig(appToken,
#if UNITY_EDITOR
                AdjustEnvironment.Sandbox
#else
            AdjustEnvironment.Production
#endif
            );

            Adjust.InitSdk(config);

            isInitialized = true;

            Debug.Log("Adjust Initialized");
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

        public static void TrackAdRevenue(MaxSdkBase.AdInfo adInfo)
        {
            if (!isInitialized)
                return;

            AdjustAdRevenue adjustAdRevenue = new AdjustAdRevenue("applovin_max_sdk");

            adjustAdRevenue.SetRevenue(adInfo.Revenue, "USD");
            adjustAdRevenue.AdRevenueNetwork = adInfo.NetworkName;
            adjustAdRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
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