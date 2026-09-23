using System;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Monetization
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV.Monetization", sourceAssembly: "Assembly-CSharp")]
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
