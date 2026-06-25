using System.Collections.Generic;
using UnityEngine;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>Warns when the map content is not centered on the origin.</summary>
    public class MapCenteredValidator : IMapValidator
    {
        private const float Tolerance = 0.05f;

        public string Name => "Map Centered";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            if (!MapContentBounds.TryGetCenter(context, out Vector3 center)) yield break;

            var planar = new Vector2(center.x, center.y);
            if (planar.magnitude > Tolerance)
            {
                yield return ValidationIssue.Warning(
                    $"Map is not centered (center at {planar.x:0.##}, {planar.y:0.##}). " +
                    "Use Map Tools ▸ Map ▸ Center Map at Origin.");
            }
        }
    }
}
