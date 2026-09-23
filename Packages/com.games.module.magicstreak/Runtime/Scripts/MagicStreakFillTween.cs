using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakFillTween
    {
        private Tween _tween;

        /// <summary>Progress vừa ăn nhưng đang bị giữ lại, chưa cho bar chạy.</summary>
        public int Hold { get; private set; }

        public bool IsAnimating => _tween != null && _tween.IsActive() && _tween.IsPlaying();

        public void SetHold(int amount) => Hold = Mathf.Max(0, amount);

        public void Apply(Slider slider, float value, bool animate, float duration, Ease ease, float delay)
        {
            if (slider == null)
                return;

            slider.DOKill();
            _tween = null;

            // Tween khi được yêu cầu animate và giá trị đích khác giá trị đang hiển thị.
            if (!animate || Mathf.Approximately(slider.value, value))
            {
                slider.value = value;
                return;
            }

            _tween = slider.DOValue(value, duration)
                .SetEase(ease)
                .SetLink(slider.gameObject)
                .SetTarget(slider)
                .SetDelay(Mathf.Max(0f, delay));
        }

        /// <summary>Chạy ngay nếu không có tween, còn không thì đợi bar chạy tới nơi.</summary>
        public void WhenFilled(Action action)
        {
            // Tween cũ đã chạy xong thì OnComplete không bao giờ bắn nữa → chạy thẳng.
            if (!IsAnimating)
            {
                action();
                return;
            }

            _tween.OnComplete(() => action());
        }

        public void Kill() => _tween = null;
    }
}
