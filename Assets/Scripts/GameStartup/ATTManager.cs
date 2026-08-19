#if UNITY_IOS && !UNITY_EDITOR
using AdjustSdk;
#endif

namespace MNV
{
    public static class ATTManager
    {
        private const int StatusNotDetermined = 0;

        // Không tự request ATT: MAX Terms Flow đã show popup bên trong MaxSdk.InitializeSdk(), và iOS
        // chỉ cho hiện 1 lần/lượt cài app — request lần 2 chỉ trả về status cũ. Class này chỉ đọc.
        public static bool IsDetermined
        {
            get
            {
#if UNITY_IOS && !UNITY_EDITOR
                return Adjust.GetAppTrackingAuthorizationStatus() != StatusNotDetermined;
#else
                return true;
#endif
            }
        }
    }
}
