namespace Games.Modules.Monetization
{
    public interface IOfferSessionTracker
    {
        int GetShowCount(string offerId);
        void Increment(string offerId);
    }
}
