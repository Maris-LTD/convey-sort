using System.Collections.Generic;
using UnityEngine;

namespace MNV.Monetization
{
    [CreateAssetMenu(fileName = "OfferCatalogConfig", menuName = "MNV/Monetization/Offer Catalog")]
    public class OfferCatalogConfig : ScriptableObject
    {
        [SerializeField] private List<IapOfferConfig> offers = new();

        public IReadOnlyList<IapOfferConfig> Offers => offers;
    }
}
