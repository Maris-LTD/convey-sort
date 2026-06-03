using UnityEngine;

namespace VcGame.Gameplay
{
    public class MoverMovementData : ScriptableObject
    {
        public float lerpSpeed;
        public float movingPointVelocity;
        public float delay;
        public float preventTime;
        public float jumpPower;
        
        [Header("Holder Tween Durations")]
        public float toHolderDuration = 0.2f;
        public float outOfHolderDuration = 0.3f;
        public float forwardDuration = 0.3f;
        public float backwardDuration = 0.3f;
    }
}