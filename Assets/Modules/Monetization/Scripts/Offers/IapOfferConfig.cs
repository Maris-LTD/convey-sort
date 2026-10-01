using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.Monetization
{
    [Serializable]
    public class IapOfferConfig
    {
        [SerializeField] private string offerId;
        [SerializeField] private int priority;
        [SerializeField] private OfferPopupKind popupKind;
        [SerializeField] private List<string> productIds = new();
        [SerializeField] private OfferShowRule showRule = new();
        [SerializeReference] private List<IOfferCondition> conditions = new();

        public string OfferId => offerId;
        public int Priority => priority;
        public OfferPopupKind PopupKind => popupKind;
        public IReadOnlyList<string> ProductIds => productIds;
        public OfferShowRule ShowRule => showRule;
        public IReadOnlyList<IOfferCondition> Conditions => conditions;
    }
}
