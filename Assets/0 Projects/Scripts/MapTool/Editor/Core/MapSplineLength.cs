namespace BallSort.MapTool.Editor
{
    // Tổng chiều dài các spline của map — dùng chính SplineComputer.CalculateLength() như runtime.
    public static class MapSplineLength
    {
        public static float Total(MapAuthoringContext context)
        {
            if (context?.Paths == null) return 0f;
            float sum = 0f;
            foreach (var path in context.Paths)
            {
                if (path != null) sum += path.Length();
            }
            return sum;
        }
    }
}
