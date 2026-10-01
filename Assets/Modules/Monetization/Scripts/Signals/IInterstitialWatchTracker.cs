namespace Games.Modules.Monetization
{
    public interface IInterstitialWatchTracker
    {
        bool WatchedThisSession { get; }
        void MarkWatched();
    }
}
