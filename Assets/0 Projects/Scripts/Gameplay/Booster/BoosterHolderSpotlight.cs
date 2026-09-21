using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class BoosterHolderSpotlight
    {
        private readonly List<Holder> _dimmedHolders = new();

        public void Apply(IHolderService holderService, Func<Holder, bool> canTarget)
        {
            Clear();

            var holders = holderService?.Holders;
            if (holders == null || canTarget == null) return;

            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                if (holder == null || holder.IsHolderFocus) continue;
                if (canTarget(holder)) continue;

                holder.IsHolderFocus = true;
                holder.RaiseLayerChanged();
                _dimmedHolders.Add(holder);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < _dimmedHolders.Count; i++)
            {
                var holder = _dimmedHolders[i];
                if (holder == null) continue;

                holder.IsHolderFocus = false;
                holder.RaiseLayerChanged();
            }

            _dimmedHolders.Clear();
        }
    }
}
