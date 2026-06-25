using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Checks that every color's total mover count is a positive multiple of the required per-color amount
    /// (each container completes with this many same-color movers). Change <see cref="RequiredPerColor"/>
    /// to adjust the rule.
    /// </summary>
    public class ColorCountValidator : IMapValidator
    {
        private const int RequiredPerColor = 8;

        public string Name => "Color Counts";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var counts = new Dictionary<int, int>();
            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover == null) continue;
                    counts.TryGetValue(mover.colorId, out int n);
                    counts[mover.colorId] = n + 1;
                }
            }

            if (counts.Count == 0)
            {
                yield return ValidationIssue.Warning("No movers placed on the map.");
                yield break;
            }

            foreach (var pair in counts)
            {
                if (pair.Value % RequiredPerColor != 0)
                {
                    yield return ValidationIssue.Error(
                        $"Color {pair.Key}: {pair.Value} movers — not a multiple of {RequiredPerColor}.");
                }
            }
        }
    }
}
