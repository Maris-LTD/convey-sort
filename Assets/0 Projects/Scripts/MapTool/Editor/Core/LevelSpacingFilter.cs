using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Lọc theo khoảng [min, max]; min == max thì thành lọc theo đúng 1 giá trị.
    [Serializable]
    public class LevelSpacingRange
    {
        private const float Epsilon = 1e-3f;

        [HorizontalGroup(60f), ToggleLeft, LabelText("Lọc"), LabelWidth(30f)]
        public bool enabled;

        [HorizontalGroup, LabelText("min"), LabelWidth(26f), EnableIf(nameof(enabled))]
        public float min;

        [HorizontalGroup, LabelText("max"), LabelWidth(28f), EnableIf(nameof(enabled))]
        public float max;

        public bool Matches(float value)
        {
            if (!enabled) return true;

            float lo = Mathf.Min(min, max);
            float hi = Mathf.Max(min, max);
            if (Mathf.Abs(hi - lo) <= Epsilon) return Mathf.Abs(value - lo) <= Epsilon;
            return value >= lo - Epsilon && value <= hi + Epsilon;
        }

        public void Clear()
        {
            enabled = false;
            min = 0f;
            max = 0f;
        }
    }

    [Serializable]
    public class LevelSpacingFilter
    {
        [InlineProperty, HideReferenceObjectPicker, LabelText("Ball")]
        public LevelSpacingRange balls = new();

        [InlineProperty, HideReferenceObjectPicker, LabelText("Holder")]
        public LevelSpacingRange holders = new();

        [InlineProperty, HideReferenceObjectPicker, LabelText("Velocity")]
        public LevelSpacingRange velocity = new();

        [InlineProperty, HideReferenceObjectPicker, LabelText("Out of holder")]
        public LevelSpacingRange outDuration = new();

        public bool Any => balls.enabled || holders.enabled || velocity.enabled || outDuration.enabled;

        public bool Matches(LevelSpacingReport report)
        {
            if (report == null) return false;
            return balls.Matches(report.balls)
                   && holders.Matches(report.holders)
                   && velocity.Matches(report.velocityValue)
                   && outDuration.Matches(report.outDurationValue);
        }

        public void Clear()
        {
            balls.Clear();
            holders.Clear();
            velocity.Clear();
            outDuration.Clear();
        }
    }
}
