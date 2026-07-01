using TMPro;
using UnityEngine;

namespace MNV.RewardFly
{
    public class RewardFlyItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text amountLabel;

        public void SetAmount(int amount, bool show)
        {
            if (amountLabel == null)
                return;

            amountLabel.gameObject.SetActive(show);
            if (show)
                amountLabel.text = amount.ToString();
        }
    }
}
