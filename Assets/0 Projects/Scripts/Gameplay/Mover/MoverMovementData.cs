using UnityEngine;

namespace VcGame.Gameplay
{
    public class MoverMovementData : ScriptableObject
    {
        public float speed;
        public float getOutDuration;
        public float getInDuration;

        [Header("Holder Tween Durations")]
        public float toHolderDuration = 0.2f;
        public float outOfHolderDuration = 0.3f;
        public float forwardDuration = 0.3f;
        public float backwardDuration = 0.3f;
    }
}