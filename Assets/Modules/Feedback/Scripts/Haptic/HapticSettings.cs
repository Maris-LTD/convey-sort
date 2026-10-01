using UnityEngine;

namespace Games.Modules.Feedback
{
    public class HapticSettings
    {
        private const string HAPTIC_KEY = "haptic_enabled";

        public bool IsEnabled { get; private set; }

        public HapticSettings()
        {
            IsEnabled = PlayerPrefs.GetInt(HAPTIC_KEY, 1) == 1;
        }

        public void SetEnabled(bool enabled)
        {
            IsEnabled = enabled;

            PlayerPrefs.SetInt(
                HAPTIC_KEY,
                enabled ? 1 : 0);
        }
    }
}
