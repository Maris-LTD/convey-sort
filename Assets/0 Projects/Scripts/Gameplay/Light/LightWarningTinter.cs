using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LightWarningTinter
    {
        private readonly TMP_Text _text;
        private readonly Color _warningColor;
        private readonly float _duration;
        private readonly Color _defaultColor;

        private Tween _tween;

        public bool IsWarning { get; private set; }

        public LightWarningTinter(TMP_Text text, Color warningColor, float duration)
        {
            _text = text;
            _warningColor = warningColor;
            _duration = Mathf.Max(0.01f, duration);

            if (_text != null) _defaultColor = _text.color;
        }

        public void Start()
        {
            if (IsWarning || _text == null) return;

            IsWarning = true;
            _tween?.Kill();
            _tween = DOTween.To(() => 0f, t => _text.color = Color.Lerp(_defaultColor, _warningColor, t), 1f, _duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        public void Stop()
        {
            IsWarning = false;
            _tween?.Kill();
            _tween = null;

            if (_text != null) _text.color = _defaultColor;
        }
    }
}
