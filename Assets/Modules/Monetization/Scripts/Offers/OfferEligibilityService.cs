using System.Collections.Generic;

namespace Games.Modules.Monetization
{
    public class OfferEligibilityService : IOfferProvider
    {
        private readonly OfferCatalogConfig _catalog;

        public OfferEligibilityService(OfferCatalogConfig catalog)
        {
            _catalog = catalog;
        }

        public IReadOnlyList<IapOfferConfig> GetEligible(IOfferContext context)
        {
            var result = new List<IapOfferConfig>();
            if (_catalog == null)
                return result;

            foreach (var offer in _catalog.Offers)
            {
                if (offer != null && IsEligible(offer, context))
                    result.Add(offer);
            }

            result.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            return result;
        }

        private static bool IsEligible(IapOfferConfig offer, IOfferContext context)
        {
            if (!offer.ShowRule.IsSatisfied(context, offer))
                return false;

            foreach (var condition in offer.Conditions)
            {
                if (condition != null && !condition.IsSatisfied(context, offer))
                    return false;
            }

            return true;
        }
    }
}
