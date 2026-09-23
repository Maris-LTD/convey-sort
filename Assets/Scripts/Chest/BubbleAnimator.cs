using BallSort;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MNV
{
    public class BubbleAnimator : MonoBehaviour, IBubbleAnimator
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private Transform scaleTransform;

        [Header("Zoom")]
        [SerializeField] private float zoomDuration = 0.2f;
        [SerializeField] private Ease zoomEase = Ease.OutBack;

        [Header("Fade")]
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private float fadeDelay = 0.1f;
        [SerializeField] private Ease fadeEase = Ease.InOutQuad;

        [Header("Move")]
        [SerializeField] private float moveDistance = 50f;
        [SerializeField] private float moveDuration = 0.2f;
        [SerializeField] private Ease moveEase = Ease.OutQuad;

        private Vector3 startScale;
        private Vector3 startPosition;
        private Sequence showSequence;
        private Sequence hideSequence;

        [Inject] private readonly IGameAudio _gameAudio;
        
        private void Awake()
        {
            if (scaleTransform == null)
                scaleTransform = transform;

            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();

            startScale = scaleTransform.localScale;
            startPosition = rectTransform.anchoredPosition;
        }

        private void OnDisable()
        {
            KillSequences();
        }

        [Button]
        public void Show()
        {
            KillSequences();
            
            _gameAudio.PlaySfx(ChestSfx.ToolTipOpen);

            if (canvasGroup != null)
                canvasGroup.alpha = 0f;

            scaleTransform.localScale = Vector3.zero;
            rectTransform.anchoredPosition = new Vector3(startPosition.x + moveDistance, startPosition.y, 0);

            showSequence = DOTween.Sequence();

            showSequence.Join(scaleTransform.DOScale(startScale, zoomDuration).SetEase(zoomEase));

            showSequence.Join(canvasGroup.DOFade(1f, fadeDuration).SetEase(fadeEase).SetDelay(fadeDelay));

            showSequence.Join(rectTransform.DOAnchorPosX(startPosition.x, moveDuration).SetEase(moveEase));
        }

        public void Hide()
        {
            KillSequences();

            hideSequence = DOTween.Sequence();

            hideSequence.Join(scaleTransform.DOScale(Vector3.zero, zoomDuration).SetEase(zoomEase));

            hideSequence.Join(canvasGroup.DOFade(0f, fadeDuration).SetEase(fadeEase).SetDelay(fadeDelay));

            hideSequence.Join(rectTransform.DOAnchorPosX(startPosition.x + moveDistance, moveDuration).SetEase(moveEase));
            
            hideSequence.OnComplete(() => gameObject.SetActive(false));
        }

        private void KillSequences()
        {
            showSequence?.Kill();
            hideSequence?.Kill();
        }
    }
}
