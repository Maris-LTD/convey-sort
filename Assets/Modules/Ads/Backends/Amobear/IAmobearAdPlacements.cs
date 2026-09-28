namespace Games.Modules.Ads.Amobear
{
    public interface IAmobearAdPlacements
    {
        bool TryGetInterAdId(string placement, out string adId);
        bool TryGetRewardAdId(string placement, out string adId, out string position);
    }
}
