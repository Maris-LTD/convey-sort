using Games.Core.Economy;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class RewardItemUI : MonoBehaviour, IRewardItemView
    {
        private const string NoAdsLabel = "No Ads";

        [SerializeField] private TextMeshProUGUI txtAmount;
        [SerializeField] private Image icon;
        [SerializeField] private RectTransform rect;
        [SerializeField] private RewardItemSizeData sizeData;

        private RewardSpriteConfig _sprites;

        public RectTransform IconRect => icon != null ? icon.rectTransform : (RectTransform)transform;

        public RectTransform Rect => (RectTransform)transform;

        public void UseSprites(RewardSpriteConfig sprites)
        {
            _sprites = sprites;
        }

        public void Bind(RewardData reward, RewardItemSize size)
        {
            Sprite sprite = _sprites != null ? _sprites.GetSprite(reward.itemType) : null;
            Setup((ItemSize)size, sprite, LabelOf(reward));
        }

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

        private static string LabelOf(RewardData reward)
        {
            if (reward.itemType == ItemType.Live)
            {
                int min = reward.amount;
                return min < 60 ? min + "m" : min / 60 + "h";
            }

            return reward.itemType == ItemType.RemoveAds ? NoAdsLabel : reward.amount.ToString();
        }
    }
    public enum ItemSize
    {
        small,
        medium,
        large
    }
}
