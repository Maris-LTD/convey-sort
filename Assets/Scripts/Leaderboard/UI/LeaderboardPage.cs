using System;
using System.Collections.Generic;
using BallSort;
using BallSort.Adapter;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class LeaderboardPage : SlidePage
    {
        [SerializeField] private LoopLeaderboard loop;
        [SerializeField] private WeeklyRewardClaimer weeklyRewardClaimer;
        [SerializeField] private Button infoButton;
        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject leaderboardContent;
        [SerializeField] private TMP_Text openRankText;
        
        [Inject] private readonly ILeaderboardService leaderboard;
        [Inject] private readonly IGamePopup _gamePopup;

        private bool loaded;
        private System.Threading.CancellationTokenSource loopCts;

        protected override void Awake()
        {
            base.Awake();

            if (infoButton != null)
                infoButton.onClick.AddListener(ShowInfoPopup);
        }

        private void ShowInfoPopup()
        {
            _gamePopup.Show<LeaderboardInfoPopup>();
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            
            loopCts?.Cancel();
            loopCts = new System.Threading.CancellationTokenSource();

            var leaderboardUnlock = GameConfigAdapter.LeaderboardUnlockLevel;
            
            bool isUnlocked = UserData.Level >= leaderboardUnlock;

            if (openRankText != null)
                openRankText.text = $"Reach <color=yellow>Level {leaderboardUnlock}</color> to \njoin weekly contest";

            if (lockObject != null)
                lockObject.SetActive(!isUnlocked);

            if (leaderboardContent != null)
                leaderboardContent.SetActive(isUnlocked);

            if (isUnlocked)
            {
                RunSeasonFlow().Forget();
                StartSeasonCheckLoop(loopCts.Token).Forget();
            }
        }

        private void OnDisable()
        {
            loopCts?.Cancel();
        }

        private void OnDestroy()
        {
            loopCts?.Cancel();
            loopCts?.Dispose();

            if (infoButton != null)
                infoButton.onClick.RemoveAllListeners();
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
            // Ưu tiên popup weekly reward (chest bay + quà xòe quạt). Claimer tự cộng quà
            // qua ClaimSeasonReward khi người chơi bấm Claim.
            if (weeklyRewardClaimer != null)
            {
                await weeklyRewardClaimer.ClaimWeeklyRewardAsync(intro);
                return;
            }

            // Fallback: popup reward mặc định.
            PopupManager.Instance.Show<RewardPopup>().Setup("Season Reward!",intro.Rewards);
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
