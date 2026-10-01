using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class RemoveColorBoosterAnimation : MonoBehaviour
    {
        [SerializeField] private RectTransform icon;
        [SerializeField] private RectTransform childObject;
        [SerializeField] private float curveHeightRatio = 0.25f;

        [SerializeField] private float flyToCenterDuration = 0.6f;
        [SerializeField] private float shakeDuration = 0.6f;
        [SerializeField] private float fadeOutDuration = 0.3f;

        [Tooltip("Phát tiếng sớm hơn lúc tool chạm giữa màn hình bao nhiêu giây. Tăng lên nếu clip " +
                 "có đoạn lặng ở đầu khiến tiếng nghe trễ. 0 = đúng frame tool tới nơi.")]
        [SerializeField] private float sfxLeadTime = 0f;

        [Inject] private readonly IGameAudio _gameAudio;

        private Sequence _activeSequence;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        public void Play(RectTransform fromRect, Action onComplete)
        {
            if (icon == null || fromRect == null)
            {
                onComplete?.Invoke();
                return;
            }

            gameObject.SetActive(true);
            icon.gameObject.SetActive(true);
            icon.position = fromRect.position;
            icon.localScale = Vector3.one;

            if (childObject != null)
            {
                childObject.sizeDelta = fromRect.rect.size;
            }

            Vector3 centerPos = transform.position;
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                RectTransform canvasRect = canvas.transform as RectTransform;
                if (canvasRect != null)
                {
                    centerPos = canvasRect.position;
                }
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

            // Tiếng bám vào chính sequence của hình: mốc tool chạm giữa màn hình là
            // t = flyToCenterDuration (ngay trước nhịp rung). Designer chỉnh thời lượng bay trong
            // Inspector thì tiếng tự đi theo, không phải sửa code.
            _activeSequence.InsertCallback(
                Mathf.Max(0f, flyToCenterDuration - sfxLeadTime),
                () => _gameAudio?.Play(SfxId.Remove));

            _activeSequence.OnComplete(() =>
            {
                onComplete?.Invoke();

                var fadeSeq = DOTween.Sequence();
                fadeSeq.Append(icon.DOScale(0f, fadeOutDuration).SetEase(Ease.InBack));
                fadeSeq.OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
            });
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
