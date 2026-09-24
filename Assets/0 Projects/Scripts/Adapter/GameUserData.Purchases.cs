using System.Collections.Generic;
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

        public void RecordPurchase(string productId, float price, string receipt)
        {
            UserData.Data.productBuyeds ??= new List<ProductBuyed>();
            UserData.AddProductBuyed(productId, price, 1, receipt);
        }

        public float HighestPurchasePrice => UserData.GetHighestPurchasedPrice()?.price ?? 0f;

        public bool TryGetLastPurchase(out string productId, out float price)
        {
            productId = null;
            price = 0f;

            var bought = UserData.Data.productBuyeds;
            if (bought == null || bought.Count == 0)
                return false;

            ProductBuyed last = bought[0];
            for (int i = 1; i < bought.Count; i++)
            {
                if (bought[i].date > last.date)
                    last = bought[i];
            }

            productId = last.productId;
            price = last.price;
            return true;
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
