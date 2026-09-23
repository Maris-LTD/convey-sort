using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.Monetization
{
    [Serializable]
    public class OfferShowRule
    {
        [SerializeField] private int levelUnlock;
        [SerializeField] private int sessionShowLimit; // 0 = unlimited
        [SerializeField] private bool hideIfPurchased;
        [SerializeField] private List<DayIntervalEntry> dayIntervals = new();

        public bool IsAvailable(IOfferContext context, IapOfferConfig offer)
        {
            if (context.Level < levelUnlock)
                return false;

            if (hideIfPurchased && IsAnyProductPurchased(context, offer))
                return false;

            return true;
        }

        public bool IsSatisfied(IOfferContext context, IapOfferConfig offer)
        {
            if (!IsAvailable(context, offer))
                return false;

            if (sessionShowLimit > 0 &&
                context.Session.GetShowCount(offer.OfferId) >= sessionShowLimit)
                return false;

            return IntervalReady(context, offer);
        }

        private static bool IsAnyProductPurchased(IOfferContext context, IapOfferConfig offer)
        {
            var productIds = offer.ProductIds;
            for (int i = 0; i < productIds.Count; i++)
            {
                if (context.IsProductPurchased(productIds[i]))
                    return true;
            }

            return false;
        }

        private bool IntervalReady(IOfferContext context, IapOfferConfig offer)
        {
            float interval = ResolveInterval(context.DaysSinceInstall);

            if (interval < 0f)
                return context.History.GetShownCount(offer.OfferId) == 0;

            DateTime last = context.History.GetLastShownUtc(offer.OfferId);
            if (last == default)
                return true;

            return (context.NowUtc - last).TotalSeconds >= interval;
        }

        private float ResolveInterval(int day)
        {
            int bestDay = int.MinValue;
            float interval = 0f;

            foreach (var entry in dayIntervals)
            {
                if (entry.dayFrom <= day && entry.dayFrom > bestDay)
                {
                    bestDay = entry.dayFrom;
                    interval = entry.intervalSeconds;
                }
            }

            return interval;
        }
    }
}
