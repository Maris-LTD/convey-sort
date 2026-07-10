using System;
using System.Collections.Generic;
using BallSort.Adapter;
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
        private System.Threading.CancellationTokenSource loopCts;

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            
            loopCts?.Cancel();
            loopCts = new System.Threading.CancellationTokenSource();

            RunSeasonFlow().Forget();
            StartSeasonCheckLoop(loopCts.Token).Forget();
        }

        private void OnDisable()
        {
            loopCts?.Cancel();
        }

        private void OnDestroy()
        {
            loopCts?.Cancel();
            loopCts?.Dispose();
        }

        private async UniTaskVoid StartSeasonCheckLoop(System.Threading.CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && gameObject.activeInHierarchy)
            {
                await UniTask.Delay(1000, cancellationToken: cancellationToken);

                if (UserData.Data != null && UserData.Data.leaderboardSeasonId != 0)
                {
                    long activeSeasonId = leaderboard.CurrentSeason.Id;
                    if (UserData.Data.leaderboardSeasonId != activeSeasonId)
                    {
                        await RunSeasonFlow();
                    }
                }
            }
        }

        private async UniTask RunSeasonFlow()
        {
            SeasonIntro intro = await leaderboard.PrepareSeasonAsync();

            if (intro.IsNewSeason && intro.HasReward)
                await PlayRewardAsync(intro);

            List<LeaderboardEntry> board;

            if (intro.IsNewSeason || !loaded)
            {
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
            PopupManager.Instance.Show<FindOpponentPopup>().Setup(GameConfigAdapter.LeaderboardBotCount, matchmaking);

            List<LeaderboardEntry> board = matchmaking
                ? await leaderboard.FindOpponentsAsync()
                : await leaderboard.LoadBoardAsync();
            if (matchmaking)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2.5f));
            }
            
            PopupManager.Instance.Hide<FindOpponentPopup>();
            return board;
        }
    }
}
