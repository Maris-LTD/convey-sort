using UnityEngine;

namespace Games.Modules.GameFlow
{
    [System.Serializable]
    public class RewardGridLayout
    {
        [Tooltip("Số quà tối đa trên 1 hàng.")]
        [SerializeField] private int itemsPerRow = 3;
        [Tooltip("Hệ số giãn cách NGANG giữa 2 item (1 = chạm nhau).")]
        [SerializeField] private float itemSpacing = 1.15f;
        [Tooltip("Hệ số giãn cách DỌC giữa 2 hàng.")]
        [SerializeField] private float rowSpacing = 1.2f;
        [Tooltip("Khoảng (px) chừa ra ở mỗi mép container.")]
        [SerializeField] private float edgePadding = 40f;
        [Tooltip("Hàng quà đông nhất chiếm bao nhiêu phần bề rộng khả dụng.")]
        [SerializeField, Range(0.3f, 1f)] private float rowFillRatio = 0.85f;
        [Tooltip("Giới hạn scale để item không bị phóng quá to khi ít quà.")]
        [SerializeField] private float maxItemScale = 1.6f;

        public Vector3[] Calculate(Rect area, int count, float nativeDiameter, out float itemScale)
        {
            itemScale = 1f;
            var positions = new Vector3[count];
            if (count == 0 || nativeDiameter <= 0f)
                return positions;

            float availableWidth = Mathf.Max(0f, area.width - edgePadding * 2f);
            float availableHeight = Mathf.Max(0f, area.height - edgePadding * 2f);

            int perRow = Mathf.Clamp(itemsPerRow, 1, count);
            int rows = Mathf.CeilToInt(count / (float)perRow);
            int widestRowCount = Mathf.CeilToInt(count / (float)rows);

            float spacing = Mathf.Max(1f, itemSpacing);
            float rowSp = Mathf.Max(1f, rowSpacing);

            float dByWidth = availableWidth * rowFillRatio / (1f + (widestRowCount - 1) * spacing);
            float dByHeight = availableHeight / (1f + (rows - 1) * rowSp);
            float targetDiameter = Mathf.Min(dByWidth, dByHeight);
            itemScale = Mathf.Clamp(targetDiameter / nativeDiameter, 0.1f, maxItemScale);

            float diameter = nativeDiameter * itemScale;
            float hStep = diameter * spacing;
            float vStep = diameter * rowSp;

            float blockHeight = (rows - 1) * vStep;
            float bottomY = area.center.y - blockHeight * 0.5f;

            int idx = 0;
            int remaining = count;
            for (int r = 0; r < rows; r++)
            {
                int n = Mathf.FloorToInt(remaining / (float)(rows - r));
                float y = bottomY + (rows - 1 - r) * vStep;

                float rowWidth = (n - 1) * hStep + diameter;
                float halfRow = rowWidth * 0.5f;
                float cx = Mathf.Clamp(area.center.x,
                    area.xMin + edgePadding + halfRow,
                    area.xMax - edgePadding - halfRow);

                PlaceRow(positions, ref idx, n, cx, y, hStep);
                remaining -= n;
            }

            return positions;
        }

        private static void PlaceRow(Vector3[] positions, ref int idx, int n, float centerX, float y, float hStep)
        {
            if (n <= 0)
                return;

            float rowWidth = (n - 1) * hStep;
            float startX = centerX - rowWidth * 0.5f;

            for (int j = 0; j < n; j++)
            {
                positions[idx] = new Vector3(startX + j * hStep, y, 0f);
                idx++;
            }
        }
    }
}
