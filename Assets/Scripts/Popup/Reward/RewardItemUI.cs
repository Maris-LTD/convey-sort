using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class RewardItemUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI txtAmount;
        [SerializeField] private Image icon;
        [SerializeField] private RectTransform rect;
        [SerializeField] private RewardItemSizeData sizeData;

        public RectTransform IconRect => icon != null ? icon.rectTransform : (RectTransform)transform;

        public void Setup(ItemSize itemSize, Sprite spr, string amount)
        {
            icon.sprite = spr;
            if (amount.Contains("Ads"))
            {
                txtAmount.text = "";
            }
            else
            {
                txtAmount.text = "x" +  amount;
            }

            RewardItemSizeConfig config = sizeData.GetConfig(itemSize);
            if (config == null)
                return;

            rect.sizeDelta = config.size;
            txtAmount.fontSize = config.fontSize;
        }
    }
    public enum ItemSize
    {
        small,
        medium,
        large
    }
}