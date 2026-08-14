using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class TrackWarningTinter
    {
        private static readonly int TintBId = Shader.PropertyToID("_TintB");

        private readonly Material _material;
        private readonly Color _warningColor;
        private readonly float _duration;
        private readonly Color _defaultColor;
        private readonly bool _isValid;

        private Tween _tween;

        public bool IsWarning { get; private set; }

        public TrackWarningTinter(Material material, Color warningColor, float duration)
        {
            _material = material;
            _warningColor = warningColor;
            _duration = Mathf.Max(0.01f, duration);
            _isValid = _material != null && _material.HasProperty(TintBId);

            if (_isValid) _defaultColor = _material.GetColor(TintBId);
        }

        public void Start()
        {
            if (!_isValid || IsWarning) return;

            IsWarning = true;
            _tween?.Kill();
            _material.SetColor(TintBId, _defaultColor);
            _tween = _material.DOColor(_warningColor, TintBId, _duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        public void Stop()
        {
            IsWarning = false;
            _tween?.Kill();
            _tween = null;

            // trackSharedMaterial is a project asset: the tinted value would persist without an explicit reset.
            if (_isValid) _material.SetColor(TintBId, _defaultColor);
        }
    }
}
