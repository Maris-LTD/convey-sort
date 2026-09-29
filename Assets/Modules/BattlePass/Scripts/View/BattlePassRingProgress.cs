using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [RequireComponent(typeof(Image))]
    public class BattlePassRingProgress : MonoBehaviour
    {
        private static readonly int ProgressId = Shader.PropertyToID("_Progress");

        [SerializeField] private Image image;
        [SerializeField] private float fillDuration = 0.4f;

        private Material _material;
        private Tween _tween;
        private float _current = -1f;

        public bool IsAnimating => _tween != null && _tween.IsActive();

        private void Awake()
        {
            EnsureMaterial();
        }

        private void OnDisable()
        {
            _tween?.Kill(true);
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            if (_material != null)
                Destroy(_material);
        }

        public void SetProgress(float value, bool animate)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, _current))
                return;

            _tween?.Kill();
            if (!animate || _current < 0f || !isActiveAndEnabled)
            {
                Apply(value);
                return;
            }

            _tween = value < _current ? WrapTo(value) : FillTo(_current, value);
        }

        private Tween WrapTo(float value)
        {
            Sequence sequence = DOTween.Sequence()
                .Append(FillTo(_current, 1f))
                .Append(FillTo(1f, 0f));
            if (value > 0f)
                sequence.Append(FillTo(0f, value));
            return sequence;
        }

        private Tween FillTo(float from, float to)
        {
            return DOTween.To(Apply, from, to, fillDuration).SetEase(Ease.OutQuad);
        }

        private void EnsureMaterial()
        {
            if (_material != null)
                return;
            if (image == null)
                image = GetComponent<Image>();
            _material = new Material(image.material);
            image.material = _material;
        }

        private void Apply(float value)
        {
            EnsureMaterial();
            _current = value;
            _material.SetFloat(ProgressId, value);
            image.enabled = value > 0f;
        }
    }
}
