namespace Games.Modules.Ads
{
    public interface IInterCadenceTracker
    {
        bool IsReady(InterAdsConfig config, IAdsUserContext user);
        void NotifyShown(IAdsUserContext user);
    }
}
