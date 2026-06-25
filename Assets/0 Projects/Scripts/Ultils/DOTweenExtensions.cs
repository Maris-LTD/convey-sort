using DG.Tweening;
using UnityEngine;

namespace BallSort.Utils
{
    public static class DOTweenExtensions
    {
        /// <summary>
        /// Thực hiện cú nhảy (Jump) với vector hướng lên tùy chỉnh (upVector).
        /// </summary>
        /// <param name="transform">Transform thực hiện nhảy</param>
        /// <param name="endValue">Điểm đích</param>
        /// <param name="upVector">Vector hướng nhảy (ví dụ: Vector3.forward)</param>
        /// <param name="jumpPower">Độ cao cú nhảy</param>
        /// <param name="numJumps">Số lần nhảy</param>
        /// <param name="duration">Thời gian thực hiện</param>
        public static Tween DOJumpCustom(this Transform transform, Vector3 endValue, Vector3 upVector, float jumpPower, int numJumps, float duration)
        {
            Vector3 startPosition = transform.position;
            Vector3 normalizedUp = upVector.normalized;

            return DOTween.To(() => 0f, t =>
            {
                // Di chuyển tuyến tính từ vị trí bắt đầu đến vị trí kết thúc
                Vector3 currentPos = Vector3.LerpUnclamped(startPosition, endValue, t);
                
                // Tính toán độ cao nhảy theo hình parabol sử dụng hàm Sin
                // Dùng Mathf.Abs để khi numJumps > 1 các nhịp nhảy sau vẫn hướng lên trên
                float heightOffset = Mathf.Abs(Mathf.Sin(t * Mathf.PI * numJumps)) * jumpPower;
                
                // Áp dụng vị trí mới
                transform.position = currentPos + normalizedUp * heightOffset;
            }, 1f, duration)
            .OnStart(() =>
            {
                // Cập nhật vị trí bắt đầu thực tế khi tween bắt đầu chạy trong Sequence
                startPosition = transform.position;
            })
            .SetTarget(transform);
        }
    }
}
