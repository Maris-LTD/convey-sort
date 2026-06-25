using System;
using UnityEngine;

namespace MNV
{
    public static class ConsentManager
    {
        public static bool HasConsent => MaxSdk.GetSdkConfiguration().ConsentFlowUserGeography != MaxSdkBase.ConsentFlowUserGeography.Unknown;

        public static void ShowConsent(Action onCompleted)
        {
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