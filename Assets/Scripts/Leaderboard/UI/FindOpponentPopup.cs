using DG.Tweening;
using UnityEngine;

namespace MNV
{
    [PopupPath("UI/Popups/FindOpponentPopup")]
    public class FindOpponentPopup : PopupBase
    {
        [Header("Find Opponent")]
        [SerializeField] private CanvasGroup contentGroup;
        [SerializeField] private RectTransform spinner;
        [SerializeField] private float rotateSpeed = 180f;
        [SerializeField] private float fadeDuration = 0.2f;

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            content.localScale = Vector3.one;

            if (contentGroup != null)
                contentGroup.alpha = 0f;

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(1f, fadeDuration));

            if (contentGroup != null)
                seq.Join(contentGroup.DOFade(1f, fadeDuration));
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            if (contentGroup != null)
                contentGroup.DOKill();

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(0f, fadeDuration));

            if (contentGroup != null)
                seq.Join(contentGroup.DOFade(0f, fadeDuration));

            seq.OnComplete(() => gameObject.SetActive(false));
        }

        private void Update()
        {
            if (IsShowing && spinner != null)
                spinner.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);
        }
    }
}
