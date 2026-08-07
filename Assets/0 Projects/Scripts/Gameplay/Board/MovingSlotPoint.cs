using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class MovingSlotPoint
    {
        public GameObject gameObject;
        public Transform transform;
        public double distance;
        public double targetDistance;

        // Track the slot currently sits on, resolved by BoardSlotManager.UpdateSlotPositions.
        // -1 until the first position refresh.
        public int trackId = -1;
    }
}
