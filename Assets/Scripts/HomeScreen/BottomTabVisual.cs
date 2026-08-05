using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class BottomTabVisual : MonoBehaviour
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private RectTransform fakeImg;
        [SerializeField] private BottomTabContent content;
        [SerializeField] private List<LayoutElement> layout;

        private const float Ratio = 1.14236111111111f;

        public void SetSelected(bool selected, float tweenTime = 0.2f)
        {
            layout.ForEach(l => l.preferredWidth = !selected ? 0 : 120);
            
            if (selected)
            {
                fakeImg.DOKill();
                // fakeImg.sizeDelta = new Vector2(rect.rect.width * Ratio, fakeImg.sizeDelta.y);
                fakeImg.SetParent(rect, true);
                fakeImg.SetSiblingIndex(1);
                fakeImg.DOAnchorPosX(0, tweenTime).SetEase(Ease.OutCubic);
            }
            
            content.SetSelected(selected, tweenTime);
        }
    }
}
