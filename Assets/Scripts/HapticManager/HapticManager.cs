using Solo.MOST_IN_ONE;
using UnityEngine;

namespace MNV
{
    public class HapticManager : SingletonDontDestroy<HapticManager>
    {
        [SerializeField] private float minInterval = 0.05f;

        private IHapticBackend _backend;
        private float _lastPlayTime = -1f;

        public HapticSettings Settings { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            if (!IsInstance)
                return;

            Settings = new HapticSettings();
            _backend = new MostHapticBackend();

            // Pack có toggle PlayerPrefs riêng ("MOST Haptic Toggle") chặn mọi Generate().
            // HapticSettings mới là cổng duy nhất của game, nên ép toggle của pack luôn mở.
            if (!MOST_HapticFeedback.HapticsEnabled)
                MOST_HapticFeedback.HapticsEnabled = true;
        }

        public void Play(HapticType type)
        {
            if (Settings == null || !Settings.IsEnabled)
                return;

            if (!_backend.IsSupported)
                return;

            float now = Time.unscaledTime;
            if (now - _lastPlayTime < minInterval)
                return;

            _lastPlayTime = now;
            _backend.Play(type);
        }
    }
}
