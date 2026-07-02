using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.RewardFly
{
    public class RewardFlyItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text amountLabel;
        [SerializeField] private Image iconImage;

        public void SetAmount(int amount, bool show)
        {
            if (amountLabel == null)
                return;

            amountLabel.gameObject.SetActive(show);
            if (show)
                amountLabel.text = amount.ToString();
        }

        public void SetSprite(Sprite sprite)
        {
            if (iconImage != null && sprite != null)
                iconImage.sprite = sprite;
        }
    }
}
