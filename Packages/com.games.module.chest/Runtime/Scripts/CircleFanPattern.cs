using UnityEngine;

namespace Games.Modules.Chest
{
    public class CircleFanPattern : IRewardItemFlyPattern
    {
        private const float FAN_ANGLE = 150f;
        private const float BASE_RADIUS = 1.5f;
        private const float RADIUS_SCALE = 0.3f;

        public Vector3[] CalculatePositions(int itemCount, Vector3 originPosition)
        {
            if (itemCount == 0)
                return new Vector3[0];

            Vector3[] positions = new Vector3[itemCount];
            float radius = BASE_RADIUS + (itemCount - 1) * RADIUS_SCALE;

            float startAngle = -FAN_ANGLE * 0.5f;
            float angleStep = itemCount == 1 ? 0 : FAN_ANGLE / (itemCount - 1);

            for (int i = 0; i < itemCount; i++)
            {
                float angle = startAngle + (i * angleStep);
                float radians = angle * Mathf.Deg2Rad;

                float x = radius * Mathf.Cos(radians);
                float y = radius * Mathf.Sin(radians);

                positions[i] = originPosition + new Vector3(x, y, 0);
            }

            return positions;
        }
    }
}
