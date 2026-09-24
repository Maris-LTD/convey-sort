namespace Games.Modules.Ads
{
    public interface IAdsPlacementCatalog
    {
        bool TryGetInterColumn(string placement, out int column);
        bool TryGetRewardColumn(string placement, out int column);
    }
}
