using System;
using UnityEngine;

namespace MNV
{
    public static class ConsentManager
    {
        public static bool IsGeographyKnown =>
            MaxSdk.IsInitialized() &&
            MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography != MaxSdkBase.ConsentFlowUserGeography.Unknown;

        public static bool CanShowConsent => MaxSdk.IsInitialized() && MaxSdk.CmpService.HasSupportedCmp;

        // CHỈ gắn vào nút Privacy Settings trong menu. ShowCmpForExistingUser reset consent hiện tại
        // trước khi mở dialog, nên gọi lúc boot là hỏi lại user mỗi session. Consent lần đầu do MAX
        // Terms Flow tự show trong InitializeSdk.
        public static void ShowConsent(Action onCompleted)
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
