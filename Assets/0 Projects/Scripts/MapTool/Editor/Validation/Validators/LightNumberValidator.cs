using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>Light number must be strictly less than the max movers that fit on the splines (length / mover size).</summary>
    public class LightNumberValidator : IMapValidator
    {
        public string Name => "Light Number";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            int max = SplineMoverCapacity.Max(context);
            if (max <= 0)
            {
                yield return ValidationIssue.Warning(
                    "Cannot compute max movers (no spline length, or mover size <= 0).");
                yield break;
            }

            if (context.LightNumber >= max)
            {
                yield return ValidationIssue.Error(
                    $"Light number ({context.LightNumber}) must be less than max movers ({max}).");
            }
        }
    }
}
