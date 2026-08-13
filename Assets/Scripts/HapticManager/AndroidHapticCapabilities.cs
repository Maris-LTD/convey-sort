#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using UnityEngine;

namespace MNV
{
    public class AndroidHapticCapabilities
    {
        private bool _initialized;

        public AndroidJavaObject Vibrator { get; private set; }
        public int SdkInt { get; private set; }
        public bool HasAmplitudeControl { get; private set; }
        public bool HasPredefined { get; private set; }
        public bool HasPrimitives { get; private set; }
        public int PrimitiveClick { get; private set; }
        public int PrimitiveTick { get; private set; }

        public void EnsureInit()
        {
            if (_initialized) return;
            _initialized = true;

            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                SdkInt = version.GetStatic<int>("SDK_INT");

            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (SdkInt >= 31)
                {
                    using var manager = activity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager");
                    Vibrator = manager.Call<AndroidJavaObject>("getDefaultVibrator");
                }
                else
                {
                    Vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }

            if (Vibrator == null) return;

            HasAmplitudeControl = SdkInt >= 26 && Vibrator.Call<bool>("hasAmplitudeControl");
            HasPredefined = SdkInt >= 29;
            DetectPrimitives();
        }

        // PRIMITIVE_* chỉ tồn tại từ API 30 và còn tuỳ OEM có implement hay không,
        // nên phải bọc try: GetStatic trên máy thiếu field sẽ ném NoSuchFieldError.
        private void DetectPrimitives()
        {
            if (SdkInt < 30) return;

            try
            {
                using var composition = new AndroidJavaClass("android.os.VibrationEffect$Composition");
                PrimitiveClick = composition.GetStatic<int>("PRIMITIVE_CLICK");
                PrimitiveTick = composition.GetStatic<int>("PRIMITIVE_TICK");

                HasPrimitives = Vibrator.Call<bool>(
                    "areAllPrimitivesSupported", new[] { PrimitiveClick, PrimitiveTick });
            }
            catch (Exception)
            {
                HasPrimitives = false;
            }
        }
    }
}
#endif
