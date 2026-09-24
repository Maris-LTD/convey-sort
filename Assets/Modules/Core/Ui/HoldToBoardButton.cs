using UnityEngine.EventSystems;
using UnityEngine;
using DG.Tweening;

namespace Games.Core.Ui
{
    public class HoldToBoardButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public CanvasGroup popupCanvasGroup;
        public float fadeDuration = 0.3f;

        private Tween _fadeTween;

        public void OnPointerDown(PointerEventData eventData)
        {
            FadeTo(0f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            FadeTo(1f);
        }

        private void FadeTo(float alpha)
        {
            CanvasGroup target = ResolveCanvasGroup();
            if (target == null)
                return;

            _fadeTween?.Kill();
            _fadeTween = target.DOFade(alpha, fadeDuration);
        }

        private CanvasGroup ResolveCanvasGroup()
        {
            if (popupCanvasGroup == null)
                popupCanvasGroup = GetComponentInParent<PopupBase>(true)?.GetComponent<CanvasGroup>();

            return popupCanvasGroup;
        }
    }
}
