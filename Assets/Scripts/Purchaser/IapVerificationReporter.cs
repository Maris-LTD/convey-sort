using UnityEngine;

namespace MNV
{
    // Adjust verify CHỈ để attribution/ROAS, không phải cổng entitlement. Trước đây grant reward bị
    // khoá sau verify: iOS trả code 20040 (App Store Server API không tra được transaction) -> người
    // chơi mất tiền không nhận hàng, và transaction không được finish nên iOS replay nó mỗi lần mở
    // app rồi chặn mọi lần mua sau bằng DuplicateTransaction.
    public static class IapVerificationReporter
    {
        public static void Report(string productId, string transactionId, double price, string currency)
        {
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            AdjustManager.VerifyAndTrackPurchase(productId, transactionId, price, currency, result =>
            {
                var status = result?.VerificationStatus?.Trim().ToLowerInvariant() ?? "no_result";
                if (status == "passed" || status == "success" || status == "verified")
                    return;

                Debug.LogWarning($"[IAPManager] Adjust verify not passed - Product: '{productId}', " +
                    $"Txn: {transactionId}, Env: {AdjustManager.EnvironmentName}, " +
                    $"Status: {status}, Code: {result?.Code}, Message: {result?.Message} " +
                    "- reward vẫn grant, chỉ mất attribution");

                // Verify fail thì Adjust không ghi event -> revenue IAP = 0, ROAS chết. Track thẳng để
                // giữ doanh thu; DeduplicationId = transactionId nên không double count.
                AdjustManager.TrackPurchaseRevenue(productId, transactionId, price, currency);

                BallSort.Analytics.AnalyticsDebug.Log(
                    $"iap_verify_failed product={productId} status={status} code={result?.Code}");
            });
#endif
        }
    }
}
