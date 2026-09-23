using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/InfoPopup")]
    public class InfoPopup : PopupBase
    {
        [SerializeField] private TextMeshProUGUI txt_userName;
        [SerializeField] private TextMeshProUGUI txt_level;
        [SerializeField] private TextMeshProUGUI txt_winRate;
        [SerializeField] private TextMeshProUGUI txt_firstTryWin;
        [SerializeField] private TextMeshProUGUI txt_highestStreakWin;
        [SerializeField] private TextMeshProUGUI txt_streakWinCount;
        [SerializeField] private TextMeshProUGUI txt_days;
        [SerializeField] private Button btnEdit;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IPlayerActivityLog _activityLog;
        
        private void Start()
        {
            btnEdit.onClick.AddListener(() => PopupManager.Instance.Show<EditInfoPopup>());
        }

        public override void Refresh()
        {
            txt_userName.text = _gameUserData.UserName;
            txt_level.text = $"{_gameUserData.Level}";
            txt_winRate.text = $"{_gameUserData.WinRate}";
            txt_firstTryWin.text = $"{_gameUserData.FirstTryWinRate}";
            txt_streakWinCount.text = $"{_gameUserData.WinStreakCount}";
            txt_highestStreakWin.text = $"{_gameUserData.HighestWinStreak}";
            txt_days.text = $"{GetDaysSinceInstall()} Days";
        }

        private int GetDaysSinceInstall()
        {
            return _activityLog != null ? _activityLog.DaysSinceInstall : 0;
        }
    }
}
