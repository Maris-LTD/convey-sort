using System;
using UnityEngine;

namespace Electron.Vibration
{
    public enum VibrationLevel
    {
        // 3 mức độ va chạm cơ bản (iOS 10+, Android API 26+)
        Light, // Va chạm nhẹ — click button thường
        Medium, // Va chạm vừa — drag/drop, tick item
        Heavy, // Va chạm mạnh — block đáp xuống, va lớn

        // Semantic haptics (iOS 10+, Android map qua pattern tương đương)
        Selection, // Tap rất nhẹ — scroll, chọn option
        Success, // Đôi rung tích cực — hoàn thành, mua thành công
        Warning, // 1 rung mạnh vừa — cảnh báo, sắp hết giờ
        Failure, // Đôi rung mạnh — lose game, sai thao tác

        // iOS 13+ extra (Android map qua pattern xấp xỉ)
        Rigid, // Cứng, ngắn, sắc — checkbox, click button cứng
        Soft, // Mềm, dài — vuốt, transition
    }

    [Serializable]
    public struct VibrationBeat
    {
        [Tooltip("Khoảng chờ trước khi pulse này phát (ms)")]
        public float Delay;

        [Tooltip("Thời lượng pulse phát ra (ms) — chỉ áp dụng Android, iOS map theo Strength")]
        public float Duration;

        [Range(0f, 1f)] [Tooltip("Cường độ pulse (0..1)")]
        public float Strength;
    }
}
