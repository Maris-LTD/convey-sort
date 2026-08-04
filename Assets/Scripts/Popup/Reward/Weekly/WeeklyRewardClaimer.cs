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

            Vector2 screenPos = GetChestScreenPos(rank);
            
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
        private Vector2 GetChestScreenPos(int rank)
        {
            Vector2 fallback = new Vector2(Screen.width * 0.5f, Screen.height * 0.35f);

            if (loopLeaderboard == null)
                return fallback;
            
            RectTransform chestRect = loopLeaderboard.GetMyChestRect();

            if (chestRect == null)
                chestRect = loopLeaderboard.GetChestRectForRank(rank);

            if (chestRect == null)
                return fallback;

            Canvas.ForceUpdateCanvases();
            return RectTransformUtility.WorldToScreenPoint(GetUICamera(), chestRect.position);
        }

        private Camera GetUICamera()
        {
            Canvas canvas = leaderboardCanvas;
            if (canvas == null && loopLeaderboard != null)
                canvas = loopLeaderboard.GetComponentInParent<Canvas>();

            if (canvas == null)
                return null;

            if (canvas.rootCanvas != null)
                canvas = canvas.rootCanvas;

            return canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;
        }
    }
}
