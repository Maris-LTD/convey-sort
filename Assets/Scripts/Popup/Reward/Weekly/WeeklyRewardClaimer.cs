using Cysharp.Threading.Tasks;
using Electron.Eject;
using MNV.Weekly;
using UnityEngine;

namespace MNV
{
    public class WeeklyRewardClaimer : MonoBehaviour
    {
        [SerializeField] private LoopLeaderboard loopLeaderboard;
        [SerializeField] private Canvas leaderboardCanvas;

        [Header("Options")]
        [Tooltip("Scroll đến row của mình trước khi lấy vị trí chest")]
        [SerializeField] private bool scrollToMyRankFirst = true;

        [Inject] private readonly ILeaderboardService leaderboard;

        private ILeaderboardService Leaderboard =>
            leaderboard ?? Eject.GetService<ILeaderboardService>();
        
        public async UniTask ClaimWeeklyRewardAsync(SeasonIntro intro)
        {
            if (intro == null || !intro.HasReward)
                return;

            RewardData[] rewards = intro.Rewards;
            if (rewards == null || rewards.Length == 0)
                return;

            int rank = intro.RewardRank;

            Vector2 screenPos = GetChestScreenPos();
            
            bool granted = false;
            void GrantOnce()
            {
                if (granted) return;
                granted = true;
                Leaderboard?.ClaimSeasonReward(rewards);
            }

            WeeklyRewardPopup popup = PopupManager.Instance.Get<WeeklyRewardPopup>();
            popup.Setup(screenPos, rewards, rank, GrantOnce);
            PopupManager.Instance.Show<WeeklyRewardPopup>();

            await UniTask.WaitUntil(() => !PopupManager.Instance.IsShowing<WeeklyRewardPopup>());

            GrantOnce();
        }
        // chua lay duoc vi tri thuc cua chest nen no mac dinh day sang miidle screen

        private Vector2 GetChestScreenPos()
        {

            Vector2 fallback = new Vector2(Screen.width * 0.5f, Screen.height * 0.35f);

            if (loopLeaderboard == null)
                return fallback;
            
            if (scrollToMyRankFirst)
                loopLeaderboard.ScrollToMyRank();

            RectTransform chestRect = loopLeaderboard.GetMyChestRect();
            if (chestRect == null)
                return fallback;

            return RectTransformUtility.WorldToScreenPoint(GetUICamera(), chestRect.position);
        }

        private Camera GetUICamera()
        {
            if (leaderboardCanvas == null)
                return null;
            
            return leaderboardCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : leaderboardCanvas.worldCamera;
        }
    }
}
