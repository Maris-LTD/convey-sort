namespace BallSort.GameData
{
    public static class LightDataExtensions
    {
        public const float DefaultScale = 1f;

        public static float GetScale(this LightData data)
        {
            if (data == null || data.scale <= 0f) return DefaultScale;
            return data.scale;
        }
    }
}
