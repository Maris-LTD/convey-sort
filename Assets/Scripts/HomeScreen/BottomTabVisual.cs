using DG.Tweening;
using TMPro;
using UnityEngine;

namespace MNV
{
    public class BottomTabVisual : MonoBehaviour
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private RectTransform icon;
        [SerializeField] private TMP_Text label;
        [SerializeField] private RectTransform fakeImg;

        private Vector2 iconSize;
        private Vector2 iconPositon;
        private float unSelectedHeight;
        private float selectedHeight;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            iconSize = icon.sizeDelta;
            iconPositon = icon.anchoredPosition;

            label.gameObject.SetActive(false);
            unSelectedHeight = rect.sizeDelta.y;
            selectedHeight = rect.sizeDelta.y * 1.25f;
        }


        public void SetSelected(bool selected, float tweenTime = 0.1f)
        {
            rect.sizeDelta = selected ? new Vector2(PageManager.Instance.Width * 0.4f, unSelectedHeight) : new Vector2(PageManager.Instance.Width * 0.3f, unSelectedHeight);
            if (selected)
            {
                fakeImg.sizeDelta = new Vector2(PageManager.Instance.Width * 0.4f, selectedHeight);
                fakeImg.transform.SetParent(rect);
                fakeImg.SetAsFirstSibling();
                fakeImg.DOAnchorPos(Vector2.zero, tweenTime).SetEase(Ease.OutCubic);

                //=============icon + text animation=============
                label.gameObject.SetActive(true);
                icon.DOSizeDelta(iconSize * 2.5f, tweenTime).SetEase(Ease.OutCubic);
                icon.DOAnchorPos(iconPositon + new Vector2(0, 120), tweenTime).SetEase(Ease.OutCubic);
            }
            else
            {
                label.gameObject.SetActive(false);
                icon.DOSizeDelta(iconSize, tweenTime).SetEase(Ease.OutCubic);
                icon.DOAnchorPos(iconPositon, tweenTime).SetEase(Ease.OutCubic);
            }

        }
    }
}