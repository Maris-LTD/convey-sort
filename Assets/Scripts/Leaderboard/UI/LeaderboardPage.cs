using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    public class LeaderboardPage : SlidePage
    {
        [SerializeField] private LoopLeaderboard loop;

        [Inject] private readonly ILeaderboardService leaderboard;

        private bool loaded;

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            RunSeasonFlow().Forget();
        }

        private async UniTaskVoid RunSeasonFlow()
        {
            SeasonIntro intro = await leaderboard.PrepareSeasonAsync();

            if (intro.IsNewSeason && intro.HasReward)
                await PlayRewardAsync(intro);

            List<LeaderboardEntry> board;

            if (intro.IsNewSeason || !loaded)
            {
                // New season fetches opponents; first open uses the same popup as a loading cover.
                board = await LoadWithPopupAsync(intro.IsNewSeason);
            }
            else
            {
                board = await leaderboard.LoadBoardAsync();
            }

            loaded = true;

            if (loop != null)
                loop.SetData(board);
        }

        private async UniTask PlayRewardAsync(SeasonIntro intro)
        {
            PopupManager.Instance.Show<RewardPopup>().Setup(intro.Rewards);
            await UniTask.WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            leaderboard.ClaimSeasonReward(intro.Rewards);
        }

        private async UniTask<List<LeaderboardEntry>> LoadWithPopupAsync(bool matchmaking)
        {
            PopupManager.Instance.Show<FindOpponentPopup>();

            List<LeaderboardEntry> board = matchmaking
                ? await leaderboard.FindOpponentsAsync()
                : await leaderboard.LoadBoardAsync();

            PopupManager.Instance.Hide<FindOpponentPopup>();
            return board;
        }
    }
}
