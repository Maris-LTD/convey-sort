using System;
using System.Collections.Generic;
using BallSort;
using BallSort.Adapter;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using Games.Core.Utils;
using MNV.RewardFly;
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
        [Inject] private readonly IGameUserData _userProfile;
        private readonly LeaderboardSave save = new();

        private bool loaded;
        private bool seasonFlowRunning;
        private bool pendingOpponentSearch;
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

            bool isUnlocked = _userProfile.Level >= leaderboardUnlock;

            if (openRankText != null)
                openRankText.text = $"Reach <color=yellow>Level {leaderboardUnlock}</color> to \njoin weekly contest";

            if (lockObject != null)
                lockObject.SetActive(!isUnlocked);

            if (leaderboardContent != null)
                leaderboardContent.SetActive(isUnlocked);

            if (isUnlocked)
            {
                RunSeasonFlow(loopCts.Token, true).Forget();
                StartSeasonCheckLoop(loopCts.Token).Forget();
            }
        }

        private void OnDisable()
        {
            loopCts?.Cancel();

            if (_gamePopup != null)
            {
                if(_gamePopup.IsShowing<FindOpponentPopup>())
                    _gamePopup.Hide<FindOpponentPopup>();
                if(_gamePopup.IsShowing<RewardPopup>())
                    _gamePopup.Hide<RewardPopup>();
                if(_gamePopup.IsShowing<Weekly.WeeklyRewardPopup>())
                    _gamePopup.Hide<Weekly.WeeklyRewardPopup>();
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

                if (save.SeasonId != 0)
                {
                    long activeSeasonId = leaderboard.CurrentSeason.Id;
                    if (save.SeasonId != activeSeasonId)
                    {
                        await RunSeasonFlow(cancellationToken, false);
                    }
                }
            }
        }

        private async UniTask RunSeasonFlow(System.Threading.CancellationToken ct, bool fromPageEnter)
        {

            if (seasonFlowRunning)
                return;

            seasonFlowRunning = true;
            try
            {
                if (pendingOpponentSearch)
                {
                    if (!fromPageEnter)
                        return;

                    pendingOpponentSearch = false;
                    await WaitClaimFlyAsync(ct);
                    await LoadCurrentBoardAsync(ct);
                    return;
                }

                SeasonIntro intro = await leaderboard.PrepareSeasonAsync().AttachExternalCancellation(ct);

                if (intro.IsNewSeason && intro.HasReward)
                {
                    await RunRewardSeasonFlow(intro, ct);
                    return;
                }

                await LoadCurrentBoardAsync(ct);
            }
            finally
            {
                seasonFlowRunning = false;
            }
        }

        private async UniTask LoadCurrentBoardAsync(System.Threading.CancellationToken ct)
        {
            long seasonId = leaderboard.CurrentSeason.Id;
            bool matchmaking = seasonId == 0 || save.MatchmakingSeasonId != seasonId;
            bool showPopup = matchmaking || !loaded;

            List<LeaderboardEntry> board = showPopup
                ? await LoadWithPopupAsync(matchmaking, ct)
                : await leaderboard.LoadBoardAsync().AttachExternalCancellation(ct);

            loaded = true;

            if (matchmaking && seasonId != 0)
            {
                save.MatchmakingSeasonId = seasonId;
                save.Save();
            }

            if (loop != null)
                loop.SetData(board);

            if (showPopup)
                EnsureValidUsername();
        }

        private static async UniTask WaitClaimFlyAsync(System.Threading.CancellationToken ct)
        {
            if (!RewardClaimFlyRunner.IsPlaying)
                return;

            await UniTask.WaitUntil(() => !RewardClaimFlyRunner.IsPlaying, cancellationToken: ct);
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

                pendingOpponentSearch = true;
            }
            finally
            {
                SetInputBlocked(false);
            }
        }

        private void EnsureValidUsername()
        {
            if (_userProfile == null || !UsernameValidator.IsDefaultName(_userProfile.UserName))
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
            _gamePopup?.Show<FindOpponentPopup>().Setup(GameConfigAdapter.LeaderboardBotCount + 1, matchmaking);
            try
            {
                List<LeaderboardEntry> board = matchmaking
                    ? await leaderboard.FindOpponentsAsync()
                    : await leaderboard.LoadBoardAsync();
                if (matchmaking)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(2.5f));
                }

                _gamePopup?.Hide<FindOpponentPopup>();
                return board;
            }
            finally
            {
                if (_gamePopup != null && _gamePopup.IsShowing<FindOpponentPopup>())
                    _gamePopup.Hide<FindOpponentPopup>();
            }
        }
    }
}