using DG.Tweening;
using UnityEngine;

namespace MNV
{
    public class BottomTabVisual : MonoBehaviour
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private RectTransform fakeImg;
        [SerializeField] private BottomTabContent content;

        private const float Ratio = 1.122222f;

        public void SetSelected(bool selected, float tweenTime = 0.2f)
        {
            if (selected)
            {
                fakeImg.DOKill();
                fakeImg.sizeDelta = new Vector2(rect.rect.width * Ratio, fakeImg.sizeDelta.y);
                fakeImg.SetParent(rect, true);
                fakeImg.SetAsFirstSibling();
                fakeImg.DOAnchorPosX(0, tweenTime).SetEase(Ease.OutCubic);
            }

            content.SetSelected(selected, tweenTime);
        }
    }
}
