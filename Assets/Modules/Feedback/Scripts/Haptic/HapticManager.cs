using Electron.Vibration;
using Games.Core.Singletons;
using Solo.MOST_IN_ONE;
using UnityEngine;
using Games.Core.Services;

namespace Games.Modules.Feedback
{
    public class HapticManager : SingletonDontDestroy<HapticManager>
    {
        [SerializeField] private float minInterval = 0.05f;

        public HapticSettings Settings { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            if (!IsInstance)
                return;

            Settings = new HapticSettings();

            // Pack có toggle PlayerPrefs riêng ("MOST Haptic Toggle") chặn mọi Generate().
            // HapticSettings mới là cổng duy nhất của game, nên ép toggle của pack luôn mở.
            if (!MOST_HapticFeedback.HapticsEnabled)
                MOST_HapticFeedback.HapticsEnabled = true;
        }

        public void Play(HapticType type)
        {
            if (Settings == null || !Settings.IsEnabled)
                return;

            VibrationCurves.PlayWithCooldown(ToLevel(type), minInterval);
        }

        private static VibrationLevel ToLevel(HapticType type) => type switch
        {
            HapticType.Selection => VibrationLevel.Selection,
            HapticType.LightImpact => VibrationLevel.Light,
            HapticType.MediumImpact => VibrationLevel.Medium,
            HapticType.HeavyImpact => VibrationLevel.Heavy,
            HapticType.Success => VibrationLevel.Success,
            HapticType.Warning => VibrationLevel.Warning,
            HapticType.Failure => VibrationLevel.Failure,
            _ => VibrationLevel.Light,
        };
    }
}
