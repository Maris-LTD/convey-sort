using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class BottomTabContent : MonoBehaviour
    {
        [SerializeField] private RectTransform icon;
        [SerializeField] private TMP_Text label;

        [SerializeField] private float selectedIconScale = 2.5f;
        [SerializeField] private float selectedIconOffsetY = 120f;

        private Vector2 iconSize;
        private Vector2 iconPosition;

        private void Awake()
        {
            iconSize = icon.sizeDelta;
            iconPosition = icon.anchoredPosition;
            label.gameObject.SetActive(false);
        }

        public void SetSelected(bool selected, float tweenTime = 0.1f)
        {
            icon.DOKill();

            if (selected)
            {
                label.gameObject.SetActive(true);
                icon.DOSizeDelta(iconSize * selectedIconScale, tweenTime).SetEase(Ease.OutCubic);
                icon.DOAnchorPos(iconPosition + new Vector2(0, selectedIconOffsetY), tweenTime).SetEase(Ease.OutCubic);
            }
            else
            {
                label.gameObject.SetActive(false);
                icon.DOSizeDelta(iconSize, tweenTime).SetEase(Ease.OutCubic);
                icon.DOAnchorPos(iconPosition, tweenTime).SetEase(Ease.OutCubic);
            }
        }
    }
}
