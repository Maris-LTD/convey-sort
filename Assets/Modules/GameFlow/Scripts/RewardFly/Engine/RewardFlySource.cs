using UnityEngine;

namespace Games.Modules.GameFlow
{
    /// <summary>
    /// Điểm xuất phát đã chốt sẵn. Dùng khi rect gốc không còn tin được lúc bay (popup đóng xong là
    /// row đã scale về 0 → mọi icon dồn về tâm row), hoặc khi muốn bay ra từ một điểm cố định.
    /// </summary>
    public struct RewardFlySource
    {
        public bool HasValue;

        /// <summary>true: <see cref="Point"/> là toạ độ local trong flyRoot; false: toạ độ màn hình.</summary>
        public bool IsLocal;

        /// <summary>Ép x = 0 sau khi đã đổi về local (giữ nguyên y của điểm gốc).</summary>
        public bool ZeroLocalX;

        public Vector2 Point;
        public Vector2 Size;

        public static RewardFlySource Capture(RectTransform rect)
        {
            if (rect == null)
                return default;

            return new RewardFlySource
            {
                HasValue = true,
                Point = RectTransformUtility.WorldToScreenPoint(UIFlyPosition.CanvasCamera(rect), rect.position),
                Size = rect.rect.size
            };
        }

        public RewardFlySource WithZeroLocalX()
        {
            RewardFlySource copy = this;
            copy.ZeroLocalX = true;
            return copy;
        }

        public static RewardFlySource AtLocal(Vector2 local, Vector2 size)
        {
            return new RewardFlySource
            {
                HasValue = true,
                IsLocal = true,
                Point = local,
                Size = size
            };
        }
    }
}
