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
        private bool seasonFlowRunning;
        private CanvasGroup contentBlocker;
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

            // link lifetime cua GameObject de destroy cung tu cancel
            loopCts = System.Threading.CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());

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
                RunSeasonFlow(loopCts.Token).Forget();
                StartSeasonCheckLoop(loopCts.Token).Forget();
            }
        }

        private void OnDisable()
        {
            loopCts?.Cancel();

            if (PopupManager.Instance != null)
            {
                if(PopupManager.Instance.IsShowing<FindOpponentPopup>())
                    PopupManager.Instance.Hide<FindOpponentPopup>();
                if(PopupManager.Instance.IsShowing<RewardPopup>())
                    PopupManager.Instance.Hide<RewardPopup>();
                if(PopupManager.Instance.IsShowing<Weekly.WeeklyRewardPopup>())
                    PopupManager.Instance.Hide<Weekly.WeeklyRewardPopup>();
            }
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
                        await RunSeasonFlow(cancellationToken);
                    }
                }
            }
        }

        private async UniTask RunSeasonFlow(System.Threading.CancellationToken ct)
        {
           
            if (seasonFlowRunning)
                return;

            seasonFlowRunning = true;
            try
            {
                SeasonIntro intro = await leaderboard.PrepareSeasonAsync().AttachExternalCancellation(ct);

                if (intro.IsNewSeason && intro.HasReward)
                {
                    await RunRewardSeasonFlow(intro, ct);
                    return;
                }


                bool opponentSearched = intro.IsNewSeason || !loaded;

                List<LeaderboardEntry> board = opponentSearched
                    ? await LoadWithPopupAsync(intro.IsNewSeason, ct)
                    : await leaderboard.LoadBoardAsync().AttachExternalCancellation(ct);

                loaded = true;

                if (loop != null)
                    loop.SetData(board);

                if (opponentSearched)
                    EnsureValidUsername();
            }
            finally
            {
                seasonFlowRunning = false;
            }
        }

    
        private async UniTask RunRewardSeasonFlow(SeasonIntro intro, System.Threading.CancellationToken ct)
        {
            SetInputBlocked(true);
            try
            {
                List<LeaderboardEntry> endedBoard = await leaderboard.LoadEndedBoardAsync().AttachExternalCancellation(ct);
                if (loop != null)
                    loop.SetData(endedBoard);
                
                await PlayRewardAsync(intro, ct);

                List<LeaderboardEntry> newBoard = await LoadWithPopupAsync(true, ct);
                if (loop != null)
                    loop.SetData(newBoard);

                loaded = true;
            }
            finally
            {
                SetInputBlocked(false);
            }

            EnsureValidUsername();
        }

        private void EnsureValidUsername()
        {
            if (UserData.Data == null || !UsernameValidator.IsDefaultName(UserData.Data.playerName))
                return;

            if (_gamePopup.IsShowing<EditInfoPopup>())
                return;

            _gamePopup.Show<EditInfoPopup>();
        }

        private void SetInputBlocked(bool blocked)
        {
            if (leaderboardContent != null)
            {
                if (contentBlocker == null)
                {
                    contentBlocker = leaderboardContent.GetComponent<CanvasGroup>();
                    if (contentBlocker == null)
                        contentBlocker = leaderboardContent.AddComponent<CanvasGroup>();
                }

                contentBlocker.blocksRaycasts = !blocked;
                contentBlocker.interactable = !blocked;
            }

            if (infoButton != null)
                infoButton.interactable = !blocked;
        }

        private async UniTask PlayRewardAsync(SeasonIntro intro, System.Threading.CancellationToken ctx)
        {
            if (weeklyRewardClaimer == null)
            {
                leaderboard.ClaimSeasonReward(intro.Rewards);
                return;
            }

            bool claimed = false;
            try
            {
                await weeklyRewardClaimer.ClaimWeeklyRewardAsync(intro).AttachExternalCancellation(ctx);
                claimed = true;
            }
            finally
            {
                if (!claimed)
                    leaderboard.ClaimSeasonReward(intro.Rewards);
            }
        }

        private async UniTask<List<LeaderboardEntry>> LoadWithPopupAsync(bool matchmaking,System.Threading.CancellationToken ct)
        {
            PopupManager.Instance.Show<FindOpponentPopup>().Setup(GameConfigAdapter.LeaderboardBotCount + 1, matchmaking);
            try
            {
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
            finally
            {
                if (PopupManager.Instance != null && PopupManager.Instance.IsShowing<FindOpponentPopup>())
                    PopupManager.Instance.Hide<FindOpponentPopup>();
            }
        }
    }
}