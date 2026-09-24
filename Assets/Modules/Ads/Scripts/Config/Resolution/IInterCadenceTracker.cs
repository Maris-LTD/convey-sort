namespace Games.Modules.Ads
{
    public interface IInterCadenceTracker
    {
        bool IsReady(InterAdsConfig config, int level);
        void NotifyShown(int level);
    }
}
