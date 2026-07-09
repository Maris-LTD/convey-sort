using System;
using System.Linq;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class OneTimeBuyPackBehaviour : IPackBehaviour
    {
        [SerializeField] private string productId;

        public PackCategory Category => PackCategory.OneTime;

        public bool ValidateActiveSelf(bool validate)
        {
            var bought = UserData.Data.productBuyeds;
            bool valid = bought.Any(x => x.productId.Equals(productId));
            return !valid;
        }
    }
}