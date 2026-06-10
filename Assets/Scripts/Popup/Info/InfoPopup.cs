using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/InfoPopup")]
    public class InfoPopup : PopupBase
    {
        [SerializeField] private TextMeshProUGUI txt_userName;
        [SerializeField] private TextMeshProUGUI txt_level;
        [SerializeField] private TextMeshProUGUI txt_winRate;
        [SerializeField] private TextMeshProUGUI txt_firstTryWin;
        [SerializeField] private TextMeshProUGUI txt_highestStreakWin;
        [SerializeField] private TextMeshProUGUI txt_streakWinCount;
        [SerializeField] private Button btnEdit;

        private void Start()
        {
            btnEdit.onClick.AddListener(() => PopupManager.Instance.Show<EditInfoPopup>());
        }

        public override void Refresh()
        {
            txt_userName.text = UserData.UserName;
            txt_level.text = $"{UserData.Level}";
            txt_winRate.text = $"{UserData.WinRate}";
            txt_firstTryWin.text = $"{UserData.FirstTryWinRate}";
            txt_streakWinCount.text = $"{UserData.WinStreakCount}";
            txt_highestStreakWin.text = $"{UserData.HighestWinStreak}";
        }
    }
}
