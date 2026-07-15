using System;
using UnityEngine;

namespace MNV.Monetization
{
    [Serializable]
    public class AfterInterstitialCondition : IOfferCondition
    {
        [SerializeField] private int appliesUntilDay;

        public bool IsSatisfied(IOfferContext context, IapOfferConfig offer)
        {
            if (context.DaysSinceInstall > appliesUntilDay)
                return true;

            return context.InterstitialWatchedThisSession;
        }
    }
}
