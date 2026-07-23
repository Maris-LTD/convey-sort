using UnityEngine;

namespace MNV
{
    public class HandheldHapticBackend : IHapticBackend
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject _vibrator;
        private int _sdkInt;
        private bool _hasAmplitudeControl;
        private bool _initialized;
#endif

        public bool IsSupported =>
            Application.platform == RuntimePlatform.Android ||
            Application.platform == RuntimePlatform.IPhonePlayer;

        public void Play(HapticType type)
        {
            if (!IsSupported)
                return;

#if UNITY_ANDROID && !UNITY_EDITOR
            PlayAndroid(type);
#else
            Handheld.Vibrate();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void EnsureInit()
        {
            if (_initialized) return;
            _initialized = true;

            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                _sdkInt = version.GetStatic<int>("SDK_INT");

            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (_sdkInt >= 31)
                {
                    using var manager = activity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager");
                    _vibrator = manager.Call<AndroidJavaObject>("getDefaultVibrator");
                }
                else
                {
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }

            _hasAmplitudeControl = _sdkInt >= 26 && _vibrator != null && _vibrator.Call<bool>("hasAmplitudeControl");
        }

        private void PlayAndroid(HapticType type)
        {
            EnsureInit();
            if (_vibrator == null) return;

            if (_sdkInt >= 26)
            {
                using var effect = BuildEffect(type);
                if (effect != null)
                {
                    _vibrator.Call("vibrate", effect);
                    return;
                }
            }

            // Legacy (<26): duration / on-off pattern only, no amplitude.
            if (IsPatternType(type))
                _vibrator.Call("vibrate", Timings(type), -1);
            else
                _vibrator.Call("vibrate", (long)OneShotMs(type));
        }

        private AndroidJavaObject BuildEffect(HapticType type)
        {
            using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");

            if (IsPatternType(type))
            {
                if (_hasAmplitudeControl)
                    return effectClass.CallStatic<AndroidJavaObject>("createWaveform", Timings(type), Amplitudes(type), -1);
                return effectClass.CallStatic<AndroidJavaObject>("createWaveform", Timings(type), -1);
            }

            int amplitude = _hasAmplitudeControl ? OneShotAmplitude(type) : -1; // -1 = DEFAULT_AMPLITUDE
            return effectClass.CallStatic<AndroidJavaObject>("createOneShot", (long)OneShotMs(type), amplitude);
        }

        private static bool IsPatternType(HapticType type) =>
            type == HapticType.Success || type == HapticType.Warning || type == HapticType.Failure;

        private static int OneShotMs(HapticType type)
        {
            switch (type)
            {
                case HapticType.Selection: return 12;
                case HapticType.LightImpact: return 20;
                case HapticType.MediumImpact: return 35;
                case HapticType.HeavyImpact: return 55;
                default: return 20;
            }
        }

        private static int OneShotAmplitude(HapticType type)
        {
            switch (type)
            {
                case HapticType.Selection: return 45;
                case HapticType.LightImpact: return 90;
                case HapticType.MediumImpact: return 160;
                case HapticType.HeavyImpact: return 255;
                default: return 90;
            }
        }

        private static long[] Timings(HapticType type)
        {
            switch (type)
            {
                case HapticType.Success: return new long[] { 0, 25, 60, 45 };
                case HapticType.Warning: return new long[] { 0, 40, 70, 40 };
                case HapticType.Failure: return new long[] { 0, 60, 50, 60, 50, 60 };
                default: return new long[] { 0, 20 };
            }
        }

        private static int[] Amplitudes(HapticType type)
        {
            switch (type)
            {
                case HapticType.Success: return new int[] { 0, 110, 0, 200 };
                case HapticType.Warning: return new int[] { 0, 180, 0, 180 };
                case HapticType.Failure: return new int[] { 0, 255, 0, 255, 0, 255 };
                default: return new int[] { 0, 90 };
            }
        }
#endif
    }
}
