namespace MNV.Monetization
{
    public interface IOfferCondition
    {
        bool IsSatisfied(IOfferContext context, IapOfferConfig offer);
    }
}
