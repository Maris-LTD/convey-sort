using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class GlassConveyorGate
    {
        private readonly List<Holder> _blocked = new();

        public bool IsOpen { get; private set; }
        public int RequiredCompletions { get; }
        public int RemainingCompletions { get; private set; }

        public IReadOnlyList<Holder> BlockedHolders => _blocked;

        public GlassConveyorGate(int requiredCompletions)
        {
            RequiredCompletions = requiredCompletions < 0 ? 0 : requiredCompletions;
            RemainingCompletions = RequiredCompletions;
            IsOpen = RequiredCompletions == 0;
        }

        public void AddBlockedHolder(Holder holder)
        {
            if (holder != null && !_blocked.Contains(holder)) _blocked.Add(holder);
        }

        /// <summary>Counts one completion. Returns true when this was the one that opened the tunnel.</summary>
        public bool RegisterCompletion()
        {
            if (IsOpen) return false;

            RemainingCompletions--;
            if (RemainingCompletions > 0) return false;

            RemainingCompletions = 0;
            IsOpen = true;
            return true;
        }

        /// <summary>Opens without consuming the counter (level start when nothing is required).</summary>
        public void OpenImmediate()
        {
            RemainingCompletions = 0;
            IsOpen = true;
        }

        public void RefreshBlockedHolders()
        {
            foreach (var holder in _blocked)
            {
                if (holder == null) continue;
                holder.StartLevel();
                holder.RaiseLayerChanged();
            }
        }
    }
}
