namespace Games.Modules.Ads.Tests
{
    public sealed class SingleInterPlacementCatalog : IAdsPlacementCatalog
    {
        public const string Placement = "inter_test";

        public bool TryGetInterColumn(string placement, out int column)
        {
            column = 0;
            return placement == Placement;
        }

        public bool TryGetRewardColumn(string placement, out int column)
        {
            column = -1;
            return false;
        }
    }
}
