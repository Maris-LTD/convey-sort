using System.Runtime.InteropServices;
using UnityEngine;

namespace MNV
{
    public class IOSHapticBackend : IHapticBackend
    {
        private const int NativeSelection = 0;
        private const int NativeLight = 1;
        private const int NativeMedium = 2;
        private const int NativeHeavy = 3;
        private const int NativeSuccess = 4;
        private const int NativeWarning = 5;
        private const int NativeFailure = 6;

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern bool _mnvHapticSupported();
        [DllImport("__Internal")] private static extern void _mnvHapticPlay(int nativeType);
#endif

        public bool IsSupported
        {
            get
            {
#if UNITY_IOS && !UNITY_EDITOR
                return _mnvHapticSupported();
#else
                return false;
#endif
            }
        }

        public void Play(HapticType type)
        {
#if UNITY_IOS && !UNITY_EDITOR
            _mnvHapticPlay(ToNative(type));
#endif
        }

        private static int ToNative(HapticType type)
        {
            switch (type)
            {
                case HapticType.Selection: return NativeSelection;
                case HapticType.LightImpact: return NativeLight;
                case HapticType.MediumImpact: return NativeMedium;
                case HapticType.HeavyImpact: return NativeHeavy;
                case HapticType.Success: return NativeSuccess;
                case HapticType.Warning: return NativeWarning;
                case HapticType.Failure: return NativeFailure;
                default: return NativeLight;
            }
        }
    }
}
