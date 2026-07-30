using DG.Tweening;
using UnityEngine;

namespace MNV
{
    public class SlidePage : PageBase
    {
        [SerializeField] private float duration = 0.25f;

        private float Width =>
            ((RectTransform)Rect.parent).rect.width;

        public virtual void Show(bool fromRight)
        {
            Rect.DOKill();

            gameObject.SetActive(true);

            Rect.anchoredPosition = fromRight
                ? new Vector2(Width, 0)
                : new Vector2(-Width, 0);

            Rect.DOAnchorPos(Vector2.zero, duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(OnShowComplete);
        }

        /// <summary>
        /// Gọi sau khi transition trượt vào hoàn tất.
        /// </summary>
        protected virtual void OnShowComplete()
        {
        }

        public void Hide(bool moveLeft)
        {
            Rect.DOKill();

            Rect.DOAnchorPos(
                    new Vector2(moveLeft ? -Width : Width, 0),
                    duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
        }
    }
}