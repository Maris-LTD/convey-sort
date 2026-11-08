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

        private int _rewardState;
        
        public void SetReward(Sprite icon, string amount, string rewardName, int day, int rewardState)
        {
            rewardIcon.sprite = icon;
            rewardAmountText.text = amount;
            rewardNameText.text = rewardName;
            rewardDayText.text = $"Day {day}";
            _rewardState = rewardState;
        }

        public void OnRewardClick()
        {
            if (_rewardState == 0) // state is locked
            {
                
            }
            else if (_rewardState == 1) // state is can claimed
            {
                
            }
            else // state is already claimed
            {
                
            }
        }
    }
}