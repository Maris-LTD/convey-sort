using UnityEngine;

namespace VcGame.Gameplay.Events
{
    /// <summary>
    /// Event fired when a Mover is clicked by the user.
    /// </summary>
    public struct MoverClickedEvent
    {
        public Mover Mover;
    }

    /// <summary>
    /// Event fired when a Mover starts being released from a Holder.
    /// </summary>
    public struct MoverReleasedFromHolderEvent
    {
        public Holder Holder;
        public int SlotIndex;
        public float Delay;
    }

    /// <summary>
    /// Event fired when a Mover is received in a Holder slot.
    /// </summary>
    public struct MoverArrivedInHolderEvent
    {
        public Holder Holder;
        public int SlotIndex;
        public Mover Mover;
    }

    /// <summary>
    /// Event fired when the active count of movers on splines changes.
    /// </summary>
    public struct MoversCountChangedEvent
    {
        public int ActiveCount;
        public int MaxCount;
    }

    /// <summary>
    /// Event fired when a Level is set up.
    /// </summary>
    public struct LevelSetUpEvent
    {
    }

    /// <summary>
    /// Event fired when a Mover finishes moving and arrives at its destination.
    /// </summary>
    public struct MoverArrivalEvent
    {
        public MoverMovement Movement;
    }

    /// <summary>
    /// Event fired when all movers in a release group/batch have finished being released.
    /// </summary>
    public struct HolderReleaseCompletedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Event fired when a Holder is completed (all slots filled with the same color, animations done).
    /// </summary>
    public struct HolderCompletedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Event fired when a new Holder is spawned (e.g. during continue logic).
    /// </summary>
    public struct HolderSpawnedEvent
    {
        public Holder Holder;
    }
}
