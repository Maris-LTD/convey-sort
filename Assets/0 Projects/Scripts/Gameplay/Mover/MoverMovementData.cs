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
        public float defaultOutOfHolderDuration = 0.2f;
        public float forwardDuration = 0.3f;
        public float backwardDuration = 0.3f;

        [Header("Bezier Curve Config (Receive Animation)")]
        public float bezierCurveHeight = 0.5f;
        public float bezierOffsetDistance = 0.3f;
        public Vector3 bezierOffsetDirection = Vector3.right;

        [Header("Animation Curves (Receive Steps)")]
        public AnimationCurve receiveToCurve = AnimationCurve.Linear(0, 0, 1, 1);
        public AnimationCurve backwardCurve = AnimationCurve.Linear(0, 0, 1, 1);

        [Header("Bezier Curve Config (Release Exit)")]
        public float releaseBezierHeight = 0.5f;
        public float releaseBezierOffsetDistance = 0.3f;
        public Vector3 releaseBezierOffsetDirection = Vector3.right;
        public AnimationCurve releaseExitCurve = AnimationCurve.Linear(0, 0, 1, 1);

        [Header("Animation Curves (Release Forward Shift)")]
        public AnimationCurve forwardCurve = AnimationCurve.Linear(0, 0, 1, 1);

        [Header("Jump Scale Punch (In/Out)")]
        public float jumpScalePeak = 1.2f;
        public AnimationCurve jumpScaleCurve =
            new(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    }
}