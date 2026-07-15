namespace MNV.Monetization
{
    public interface IInterstitialWatchTracker
    {
        bool WatchedThisSession { get; }
        void MarkWatched();
    }
}
