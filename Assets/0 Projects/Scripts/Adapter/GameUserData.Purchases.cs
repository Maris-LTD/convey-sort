using System.Linq;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public partial class GameUserData : IGamePurchaseHistory
    {
        public bool HasPurchased(string productId)
        {
            var bought = UserData.Data.productBuyeds;
            if (bought == null)
                return false;

            for (int i = 0; i < bought.Count; i++)
            {
                if (bought[i].productId == productId)
                    return true;
            }

            return false;
        }

        public bool HasPurchasedMatching(string productIdPart)
        {
            var bought = UserData.Data.productBuyeds;
            return bought != null && bought.Any(x => x.productId.Contains(productIdPart));
        }

        public bool IsRemoveAdsPurchased()
        {
            var boughtProduct = UserData.Data.productBuyeds;
            bool isRemoveAdsPurchased = boughtProduct.Any(x => x.productId.Contains("remove_ads"));
            return isRemoveAdsPurchased;
        }

        public double LTV
        {
            get
            {
                var bought = UserData.Data.productBuyeds;
                if (bought == null)
                    return 0d;

                double sum = 0d;
                foreach (var t in bought)
                    sum += t.price;

                return sum;
            }
        }

        public double MaxPurchase
        {
            get
            {
                var highest = UserData.GetHighestPurchasedPrice();
                return highest?.price ?? 0d;
            }
        }
    }
}
