using UnityEngine;

namespace Electron.Vibration
{
    public interface IVibrationManager
    {
        bool IsEnabled { get; set; }
        bool IsInitialized { get; }
        bool IsSupported { get; }

        void Vibrate(VibrationLevel level);
        void VibrateWithCooldown(VibrationLevel level, float cooldown = -1f);
        void VibratePattern(params VibrationBeat[] beats);
        void Stop();
    }

    public class DummyVibrationManager : IVibrationManager
    {
        public bool IsEnabled
        {
            get => PlayerPrefs.GetInt("game_vibration", 1) == 1;
            set => PlayerPrefs.SetInt("game_vibration", value ? 1 : 0);
        }

        public bool IsInitialized => true;
        public bool IsSupported => true;

        public void Vibrate(VibrationLevel level)
        {
            Debug.Log($"Vibration {level}");
        }

        public void VibrateWithCooldown(VibrationLevel level, float cooldown = -1)
        {
            Debug.Log($"Vibration {level}");
        }

        public void VibratePattern(params VibrationBeat[] beats)
        {
            Debug.Log($"Vibration {beats.Length}");
        }

        public void Stop()
        {
        }
    }
}
