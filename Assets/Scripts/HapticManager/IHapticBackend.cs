namespace MNV
{
    public interface IHapticBackend
    {
        bool IsSupported { get; }

        void Play(HapticType type);
    }
}
