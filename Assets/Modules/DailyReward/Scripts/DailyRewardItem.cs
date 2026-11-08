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
            if (rewardIcon != null)
                rewardIcon.sprite = icon;

            if (rewardAmountText != null)
                rewardAmountText.text = amount ?? string.Empty;

            if (rewardNameText != null)
                rewardNameText.text = rewardName ?? string.Empty;

            if (rewardDayText != null)
                rewardDayText.text = $"Day {day}";

            _day = day;
            _rewardState = rewardState;

            if (lockedState != null)
                lockedState.SetActive(rewardState == DailyRewardDayState.Locked);

            if (claimableState != null)
                claimableState.SetActive(rewardState == DailyRewardDayState.Claimable);

            if (claimedState != null)
                claimedState.SetActive(rewardState == DailyRewardDayState.Claimed);
        }
    }
}
