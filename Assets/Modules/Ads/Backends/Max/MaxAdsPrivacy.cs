using System;
using UnityEngine;

namespace Games.Modules.Ads.Max
{
    public class MaxAdsPrivacy : IAdsPrivacy
    {
        public bool IsGeographyKnown =>
            MaxSdk.IsInitialized() &&
            MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography != MaxSdkBase.ConsentFlowUserGeography.Unknown;

        public bool CanShowConsent => MaxSdk.IsInitialized() && MaxSdk.CmpService.HasSupportedCmp;

        // CHỈ gắn vào nút Privacy Settings trong menu. ShowCmpForExistingUser reset consent hiện tại
        // trước khi mở dialog, nên gọi lúc boot là hỏi lại user mỗi session. Consent lần đầu do MAX
        // Terms Flow tự show trong InitializeSdk.
        public void ShowConsent(Action onCompleted)
        {
            if (!CanShowConsent)
            {
                onCompleted?.Invoke();

                return;
            }

            MaxSdk.CmpService.ShowCmpForExistingUser(error =>
            {
                if (error != null)
                {
                    Debug.LogError($"CMP Error: {error.Code} - {error.Message}");
                }

                onCompleted?.Invoke();
            });
        }
    }
}
