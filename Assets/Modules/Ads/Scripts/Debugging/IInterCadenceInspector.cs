namespace Games.Modules.Ads
{
    public interface IInterCadenceInspector
    {
        bool HasEverShown { get; }
        int LastShownLevel { get; }
        float SecondsSinceShown { get; }
        bool HasShownInSession(IAdsUserContext user);
        float RequiredSeconds(InterAdsConfig config, IAdsUserContext user);
        float RemainingSeconds(InterAdsConfig config, IAdsUserContext user);
        int RemainingLevels(InterAdsConfig config, IAdsUserContext user);
        void Reset();
    }
}
