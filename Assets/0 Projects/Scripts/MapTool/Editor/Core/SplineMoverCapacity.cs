using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Editor-side capacity math for the conveyor: how many movers physically fit on the combined splines
    /// (total spline length / mover size, floored). Also the upper bound the light number must stay below.
    /// </summary>
    public static class SplineMoverCapacity
    {
        public static float TotalLength(MapAuthoringContext context)
        {
            if (context?.Paths == null) return 0f;
            float sum = 0f;
            foreach (var path in context.Paths)
            {
                if (path != null) sum += path.Length();
            }
            return sum;
        }

        public static int Max(MapAuthoringContext context)
        {
            if (context == null) return 0;
            float size = context.MoverSize;
            if (size <= 0f) return 0;
            return Mathf.FloorToInt(TotalLength(context) / size);
        }
    }
}
