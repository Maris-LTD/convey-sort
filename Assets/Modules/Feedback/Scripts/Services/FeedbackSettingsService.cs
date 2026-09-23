using Games.Core.Services;

namespace Games.Modules.Feedback
{
    public class FeedbackSettingsService : IFeedbackSettings
    {
        public bool IsMusicEnabled => AudioManager.Instance.audioSettings.IsMusicEnabled;
        public bool IsSfxEnabled => AudioManager.Instance.audioSettings.IsSfxEnabled;
        public bool IsHapticEnabled => HapticManager.Instance.Settings.IsEnabled;

        public void SetMusicEnabled(bool enabled)
        {
            AudioManager.Instance.audioSettings.SetMusicEnabled(enabled);
        }

        public void SetSfxEnabled(bool enabled)
        {
            AudioManager.Instance.audioSettings.SetSfxEnabled(enabled);
        }

        public void SetHapticEnabled(bool enabled)
        {
            HapticManager.Instance.Settings.SetEnabled(enabled);
        }
    }
}
