using System.Collections.Generic;

namespace Games.Modules.Monetization
{
    public interface IOfferProvider
    {
        IReadOnlyList<IapOfferConfig> GetEligible(IOfferContext context);
    }
}
