using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward
{
    public class DailyRewardItem : MonoBehaviour
    {
        [SerializeField] private Image rewardIcon;
        [SerializeField] private TMP_Text rewardAmountText;
        [SerializeField] private TMP_Text rewardNameText;
        [SerializeField] private TMP_Text rewardDayText;
        [SerializeField] private GameObject lockedState;
        [SerializeField] private GameObject claimableState;
        [SerializeField] private GameObject claimedState;
        [SerializeField] private Image[] additionalRewardIcons;
        [SerializeField] private TMP_Text[] additionalAmountTexts;
        [SerializeField] private TMP_Text[] additionalNameTexts;
        [SerializeField] private TMP_Text[] additionalDayTexts;

        private int _day;
        private DailyRewardDayState _rewardState;

        public int Day => _day;
        public DailyRewardDayState State => _rewardState;
        public Sprite Icon => rewardIcon != null ? rewardIcon.sprite : null;
        public string AmountText => rewardAmountText != null ? rewardAmountText.text : string.Empty;
        public string NameText => rewardNameText != null ? rewardNameText.text : string.Empty;
        public string DayText => rewardDayText != null ? rewardDayText.text : string.Empty;

        public void SetReward(Sprite icon, string amount, string rewardName, int day, DailyRewardDayState rewardState)
        {
            string safeAmount = amount ?? string.Empty;
            string safeName = rewardName ?? string.Empty;
            string dayLabel = $"Day {day}";

            if (rewardIcon != null && icon != null)
                rewardIcon.sprite = icon;
            if (icon != null)
                SetImages(additionalRewardIcons, icon);

            if (rewardAmountText != null)
                rewardAmountText.text = safeAmount;
            SetTexts(additionalAmountTexts, safeAmount);

            if (rewardNameText != null)
                rewardNameText.text = safeName;
            SetTexts(additionalNameTexts, safeName);

            if (rewardDayText != null)
                rewardDayText.text = dayLabel;
            SetTexts(additionalDayTexts, dayLabel);

            _day = day;
            _rewardState = rewardState;

            if (lockedState != null)
                lockedState.SetActive(rewardState == DailyRewardDayState.Locked);

            if (claimableState != null)
                claimableState.SetActive(rewardState == DailyRewardDayState.Claimable);

            if (claimedState != null)
                claimedState.SetActive(rewardState == DailyRewardDayState.Claimed);
        }

        private static void SetImages(Image[] targets, Sprite sprite)
        {
            if (targets == null)
                return;

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].sprite = sprite;
            }
        }

        private static void SetTexts(TMP_Text[] targets, string value)
        {
            if (targets == null)
                return;

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].text = value;
            }
        }
    }
}
