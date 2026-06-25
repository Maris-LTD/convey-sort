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

        public void Setup(ItemSize itemSize, Sprite spr, string amount)
        {
            icon.sprite = spr;
            txtAmount.text = amount;

            if (itemSize == ItemSize.small)
            {
                rect.sizeDelta = new Vector2(350, 350);
                txtAmount.fontSize = 100;
            }
            else if (itemSize == ItemSize.medium)
            {
                rect.sizeDelta = new Vector2(450, 450);
                txtAmount.fontSize = 120;
            }
            else if (itemSize == ItemSize.large)
            {
                rect.sizeDelta = new Vector2(600, 600);
                txtAmount.fontSize = 150;
            }
        }
    }
    public enum ItemSize
    {
        small,
        medium,
        large
    }
}