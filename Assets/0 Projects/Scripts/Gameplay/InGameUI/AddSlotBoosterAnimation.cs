using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class AddSlotBoosterAnimation : MonoBehaviour
    {
        [SerializeField] private RectTransform icon;
        [SerializeField] private RectTransform childObject;
        [SerializeField] private RectTransform toRect;
        [SerializeField] private Vector3 targetScale = Vector3.one;
        [SerializeField] private ParticleSystem vfxParticle;
        [SerializeField] private GameObject vfxGameObject;
        [SerializeField] private float vfxDuration = 0.5f;
        [SerializeField] private float curveHeightRatio = 0.25f;

        [SerializeField] private float flyToCenterDuration = 0.6f;
        [SerializeField] private float shakeDuration = 0.6f;
        [SerializeField] private float flyToTargetDuration = 0.6f;

        [Inject] private readonly IRequestBus _requestBus;

        private Sequence _activeSequence;
        private Canvas _canvas;
        private AddSlotFlyTargetResolver _targetResolver;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
            gameObject.SetActive(false);
        }

        public void Play(RectTransform fromRect, Action onComplete)
        {
            if (icon == null || fromRect == null)
            {
                onComplete?.Invoke();
                return;
            }

            if (!TryResolveTarget(out var targetPos))
            {
                onComplete?.Invoke();
                return;
            }

            gameObject.SetActive(true);
            icon.gameObject.SetActive(true);

            if (vfxGameObject != null) vfxGameObject.SetActive(false);
            if (vfxParticle != null) vfxParticle.Stop();

            icon.position = fromRect.position;
            icon.localScale = Vector3.one;

            if (childObject != null)
            {
                childObject.sizeDelta = fromRect.rect.size;
            }

            MoveVfxToTarget(targetPos);

            Vector3 centerPos = transform.position;
            if (_canvas != null && _canvas.transform is RectTransform canvasRect)
            {
                centerPos = canvasRect.position;
            }

            _activeSequence?.Kill();
            _activeSequence = DOTween.Sequence();

            _activeSequence.Append(CreateBezierTween(icon, fromRect.position, centerPos, flyToCenterDuration));

            if (childObject != null)
            {
                _activeSequence.Append(childObject.DOPunchScale(new Vector3(0.3f, 0.3f, 0f), shakeDuration, 10, 1f));
                _activeSequence.Join(childObject.DOShakeRotation(shakeDuration, new Vector3(0f, 0f, 15f), 10, 90f));
            }
            else
            {
                _activeSequence.AppendInterval(shakeDuration);
            }

            _activeSequence.Append(CreateBezierTween(icon, centerPos, targetPos, flyToTargetDuration));
            _activeSequence.Join(icon.DOScale(targetScale, flyToTargetDuration).SetEase(Ease.InOutQuad));

            _activeSequence.OnComplete(() =>
            {
                if (vfxGameObject != null) vfxGameObject.SetActive(true);
                if (vfxParticle != null) vfxParticle.Play();

                icon.gameObject.SetActive(false);
                onComplete?.Invoke();

                DOVirtual.DelayedCall(vfxDuration, () =>
                {
                    if (vfxGameObject != null) vfxGameObject.SetActive(false);
                    gameObject.SetActive(false);
                });
            });
        }

        private bool TryResolveTarget(out Vector3 position)
        {
            if (_canvas == null) _canvas = GetComponentInParent<Canvas>();
            _targetResolver ??= new AddSlotFlyTargetResolver(_requestBus);

            return _targetResolver.TryResolve(_canvas, toRect, out position);
        }

        private void MoveVfxToTarget(Vector3 targetPos)
        {
            if (vfxGameObject == null || _targetResolver == null) return;
            if (_targetResolver.UseUiTarget && toRect != null) return;

            var vfxTransform = vfxGameObject.transform;
            if (vfxTransform.parent != transform) vfxTransform.SetParent(transform, true);
            vfxTransform.position = targetPos;
        }

        private Tween CreateBezierTween(Transform target, Vector3 start, Vector3 end, float duration)
        {
            float distance = Vector3.Distance(start, end);
            float height = distance * curveHeightRatio;
            Vector3 direction = (end - start).normalized;
            Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0f).normalized;
            Vector3 controlPoint = (start + end) / 2f + perpendicular * height + Vector3.up * (height * 0.5f);

            float t = 0f;
            return DOTween.To(() => t, x => t = x, 1f, duration)
                .OnUpdate(() =>
                {
                    target.position = EvaluateBezier(start, controlPoint, end, t);
                })
                .SetEase(Ease.OutQuad);
        }

        private Vector3 EvaluateBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
        {
            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }

        private void OnDestroy()
        {
            _activeSequence?.Kill();
        }
    }
}
