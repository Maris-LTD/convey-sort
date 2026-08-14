using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Velocity and the target out-of-holder duration come from the level itself (LevelData.speedMoving /
    // defaultOutOfDuration, falling back to the fixed values in LevelMovementApplier), so the map geometry has
    // to fit whatever the level declares. The runtime derives Segment = totalSplineLength / ballCount and then
    // outOfHolderDuration = Segment / velocity, so the segment must stay inside the accepted duration window
    // around the authored duration — otherwise the release timing drifts away from the tuned animations.
    public readonly struct BallSpacingBudget
    {
        public const float DurationPlus = 0.005f;
        public const float DurationMinus = 0.005f;

        // Guards the integer bounds against float noise (a length that divides exactly would otherwise
        // lose the boundary count).
        private const float Epsilon = 1e-4f;

        public bool Valid { get; }
        public float Velocity { get; }
        public float BaseDuration { get; }
        public float TotalLength { get; }
        public int BallCount { get; }

        private BallSpacingBudget(float velocity, float baseDuration, float totalLength, int ballCount)
        {
            Velocity = velocity;
            BaseDuration = baseDuration;
            TotalLength = totalLength;
            BallCount = ballCount;
            Valid = velocity > 0f && baseDuration - DurationMinus > 0f;
        }

        public static BallSpacingBudget Create(LevelMovementValues movement, float totalLength, int ballCount)
        {
            return new BallSpacingBudget(movement.Velocity, movement.Duration, totalLength, ballCount);
        }

        public static BallSpacingBudget FromContext(MapAuthoringContext context)
        {
            if (context == null) return Create(LevelMovementValues.Fallback, 0f, 0);
            return Create(LevelMovementValues.FromContext(context), MapSplineLength.Total(context),
                context.LightNumber);
        }

        public float DurationMin => BaseDuration - DurationMinus;

        public float DurationMax => BaseDuration + DurationPlus;

        public float SegmentMin => DurationMin * Velocity;

        public float SegmentMax => DurationMax * Velocity;

        // Fewer balls = wider spacing, so the minimum count comes from the longest allowed segment.
        public int MinBalls => Valid && SegmentMax > 0f
            ? Mathf.Max(1, Mathf.CeilToInt(TotalLength / SegmentMax - Epsilon))
            : 0;

        public int MaxBalls => Valid && SegmentMin > 0f
            ? Mathf.Max(0, Mathf.FloorToInt(TotalLength / SegmentMin + Epsilon))
            : 0;

        // False when the length is so short that no integer ball count lands inside the window.
        public bool HasFeasibleCount => Valid && TotalLength > 0f && MaxBalls >= MinBalls && MaxBalls > 0;

        public float CurrentSegment => BallCount > 0 ? TotalLength / BallCount : 0f;

        public float CurrentDuration => Valid && BallCount > 0 ? CurrentSegment / Velocity : 0f;

        public bool InRange => HasFeasibleCount && BallCount >= MinBalls && BallCount <= MaxBalls;

        public float LengthMinFor(int ballCount) => Mathf.Max(0, ballCount) * SegmentMin;

        public float LengthMaxFor(int ballCount) => Mathf.Max(0, ballCount) * SegmentMax;

        public string RangeLabel => HasFeasibleCount ? $"{MinBalls} – {MaxBalls}" : "không có";
    }
}
