using System.Collections.Generic;

namespace Games.Modules.Monetization
{
    public class OfferSessionTracker : IOfferSessionTracker
    {
        private readonly Dictionary<string, int> _counts = new();

        public int GetShowCount(string offerId) =>
            _counts.TryGetValue(offerId, out var count) ? count : 0;

        public void Increment(string offerId)
        {
            _counts[offerId] = GetShowCount(offerId) + 1;
        }
    }
}
