using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public enum PurchaseWhere
    {
        Shop = 0,
        OutOfMovesPopup = 1,
        StarterPack = 2,
        MiniShop = 3,
        RemoveAdsOffer = 4,
    }

    public static class PurchaseWhereExtensions
    {
        public static string ToEventValue(this PurchaseWhere where)
        {
            switch (where)
            {
                case PurchaseWhere.OutOfMovesPopup: return LoaGame.PurchaseWhere.OutOfMovesPopup;
                case PurchaseWhere.StarterPack:     return LoaGame.PurchaseWhere.StarterPack;
                case PurchaseWhere.MiniShop:        return LoaGame.PurchaseWhere.MiniShop;
                case PurchaseWhere.RemoveAdsOffer:  return LoaGame.PurchaseWhere.RemoveAdsOffer;
                default:                            return LoaGame.PurchaseWhere.Shop;
            }
        }
    }
}
