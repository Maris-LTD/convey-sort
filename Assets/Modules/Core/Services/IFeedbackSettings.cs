namespace Games.Core.Services
{
    public interface IFeedbackSettings
    {
        bool IsMusicEnabled { get; }
        bool IsSfxEnabled { get; }
        bool IsHapticEnabled { get; }
        void SetMusicEnabled(bool enabled);
        void SetSfxEnabled(bool enabled);
        void SetHapticEnabled(bool enabled);
    }
}
