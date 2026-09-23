using UnityEngine.EventSystems;
using UnityEngine;
using DG.Tweening;

namespace Games.Modules.GameFlow
{
    public class HoldToBoardButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public CanvasGroup popupCanvasGroup;
        public float fadeDuration = 0.3f;

        private Tween _fadeTween;

        public void OnPointerDown(PointerEventData eventData)
        {
            _fadeTween?.Kill();
            _fadeTween = popupCanvasGroup.DOFade(0f, fadeDuration);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _fadeTween?.Kill();
            _fadeTween = popupCanvasGroup.DOFade(1f, fadeDuration);
        }
    }
}
