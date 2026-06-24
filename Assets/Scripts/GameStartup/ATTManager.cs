using System;
using UnityEngine;

#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

namespace MNV
{
    public static class ATTManager
    {
        public static void RequestTracking(
            Action callback)
        {
#if UNITY_IOS

        var status =
            ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        if (status !=
            ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            callback?.Invoke();
            return;
        }

        ATTrackingStatusBinding.RequestAuthorizationTracking(_ =>
            {
                callback?.Invoke();
            });

#else

            callback?.Invoke();

#endif
        }
    }
}