using UnityEngine;

namespace MNV
{
    public class HapticManager : SingletonDontDestroy<HapticManager>
    {
        [SerializeField] private float minInterval = 0.03f;

        private IHapticBackend _backend;
        private float _lastPlayTime = -1f;

        public HapticSettings Settings { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            if (!IsInstance)
                return;

            Settings = new HapticSettings();
            _backend = new HandheldHapticBackend();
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
