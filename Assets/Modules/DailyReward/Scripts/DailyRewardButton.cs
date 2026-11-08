using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;

namespace Games.Modules.DailyReward
{
    public class DailyRewardButton : MonoBehaviour
    {
        [SerializeField] private GameObject availableState;
        [SerializeField] private GameObject lockedState;
        [SerializeField] private TMP_Text levelUnlockText;
        
        [Inject] private readonly IDailyRewardController _dailyRewardController;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IGamePopup _gamePopup;
        
        public void RefreshButtonState()
        {
            var level = _gameUserData.Level;
            var startAtLevel = _dailyRewardController.GetStartAtLevel();
            var isLocked = level < startAtLevel;
            availableState.SetActive(isLocked);
            lockedState.SetActive(!isLocked);
            levelUnlockText.gameObject.SetActive(isLocked);
            levelUnlockText.text = $"Lv.{startAtLevel}";
        }
        
        public void OnButtonClick()
        {
            var level = _gameUserData.Level;
            var startAtLevel = _dailyRewardController.GetStartAtLevel();
            if (level < startAtLevel)
            {
                // Show message that the reward is locked
                return;
            }
            
            // Open the daily reward popup
            _gamePopup.Show<DailyRewardPopup>();
        }
    }
}