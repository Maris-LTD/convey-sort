using System;
using System.Linq;

namespace MNV
{
    [Serializable]
    public class RemoveAdsPackBehaviour : IPackBehaviour
    {
        private const string RemoveAdsKey = "remove_ads";
        
        public bool ValidateActiveSelf(bool validate)
        {
            var bought = UserData.Data.productBuyeds;
            bool valid = bought.Any(x => x.productId.Contains(RemoveAdsKey));
            return !valid;
        }
    }
}