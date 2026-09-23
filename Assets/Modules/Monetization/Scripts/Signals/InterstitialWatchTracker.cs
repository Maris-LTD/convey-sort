namespace Games.Modules.Monetization
{
    public class InterstitialWatchTracker : IInterstitialWatchTracker
    {
        public bool WatchedThisSession { get; private set; }

        public void MarkWatched()
        {
            WatchedThisSession = true;
        }
    }
}
