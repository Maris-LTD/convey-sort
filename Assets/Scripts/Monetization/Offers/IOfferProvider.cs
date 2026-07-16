using System.Collections.Generic;

namespace MNV.Monetization
{
    public interface IOfferProvider
    {
        IReadOnlyList<IapOfferConfig> GetEligible(IOfferContext context);
    }
}
