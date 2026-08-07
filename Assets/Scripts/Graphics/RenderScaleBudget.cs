using UnityEngine;

namespace MNV
{
    public static class RenderScaleBudget
    {
        public const float DefaultTargetPixels = 1.6e6f;
        public const float MinScale = 0.9f;
        public const float MaxScale = 1f;

        public static float Evaluate(float targetPixels, int width, int height)
        {
            float pixels = width * (float)height;

            if (pixels <= 0f || targetPixels <= 0f)
                return MaxScale;

            return Mathf.Clamp(Mathf.Sqrt(targetPixels / pixels), MinScale, MaxScale);
        }

        public static float EvaluateForScreen(float targetPixels)
        {
            return Evaluate(targetPixels, Screen.width, Screen.height);
        }
    }
}
