using UnityEngine;

namespace BallSort.Gameplay
{
    [CreateAssetMenu(fileName =  nameof(MoverMovementData), menuName = "VcGame/Shared/" + nameof(MoverMovementData), order = 0)]
    public class MoverMovementData : ScriptableObject
    {
        public float lerpSpeed;
        public float movingPointVelocity;
        public float delay;
        public float preventDistance;
        public float jumpPower;
        public float outScale = 1.2f;
        public float inScale = 1;
        public float onSplineOffset = 0.3f;
        
        [Header("Holder Tween Durations")]
        public float toHolderDuration = 0.2f;
        public float outOfHolderDuration = 0.3f;
        public float forwardDuration = 0.3f;
        public float backwardDuration = 0.3f;
    }
}