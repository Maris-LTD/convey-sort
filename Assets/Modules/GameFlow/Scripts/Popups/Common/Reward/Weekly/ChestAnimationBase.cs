using System;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public abstract class ChestAnimationBase : MonoBehaviour
    {
        public abstract float Duration { get; }

        public abstract bool IsPlaying { get; }

        public abstract void SetTier(int tier);

        public abstract void ResetToClosed();

        /// <summary>Chạy animation mở từ trạng thái đóng.</summary>
        public abstract void Play(Action onComplete = null);

        /// <summary>Nhảy thẳng đến trạng thái mở (dùng khi skip animation).</summary>
        public abstract void ShowOpened();
    }
}
