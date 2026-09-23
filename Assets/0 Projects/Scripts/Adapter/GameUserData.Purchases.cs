using System.Linq;
using MNV;

namespace BallSort
{
    public partial class GameUserData
    {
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
