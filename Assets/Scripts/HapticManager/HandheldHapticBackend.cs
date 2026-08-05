using UnityEngine;

namespace MNV
{
    public class HandheldHapticBackend : IHapticBackend
    {
        private readonly IHapticBackend _platform;

        public HandheldHapticBackend()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _platform = new AndroidHapticBackend();
#elif UNITY_IOS && !UNITY_EDITOR
            _platform = new IOSHapticBackend();
#endif
        }

        public bool IsSupported =>
            _platform != null
                ? _platform.IsSupported
                : Application.platform == RuntimePlatform.Android ||
                  Application.platform == RuntimePlatform.IPhonePlayer;

        public void Play(HapticType type)
        {
            if (!IsSupported)
                return;

            if (_platform != null)
            {
                _platform.Play(type);
                return;
            }

            // No per-type support available: single generic buzz.
            Handheld.Vibrate();
        }
    }
}
