using Games.Core.Ui;
using System.Collections;
using System.Collections.Generic;
using BallSort;
using BallSort.GameFlow;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace MNV.RewardFly
{
    public class RewardClaimFlyRunner : MonoBehaviour
    {
        private const float HomeSlideDelay = 0.35f;
        private const float StageGap = 0.12f;

        // Chốt cứng để một fly bị kill giữa đường không treo vĩnh viễn các flow đang chờ IsPlaying.
        private const float StageTimeout = 8f;

        private const string WaitMessage = "Please wait";

        private static RewardClaimFlyRunner _instance;

        private readonly Queue<RewardClaimPlan> _queue = new();

        private IGameCoinData _coinData;
        private bool _running;
        private bool _reserved;

        public static bool IsPlaying => _instance != null && (_instance._running || _instance._reserved);

        /// <summary>
        /// Đánh dấu "sắp có màn fly" ngay lúc user bấm nhận, trước khi popup đóng xong.
        /// Không có mốc này thì IsPlaying còn false trong lúc popup chạy anim đóng và các flow
        /// đang chờ (HomePage.EntrySequence) sẽ đi tiếp rồi chèn popup khác lên giữa màn fly.
        /// </summary>
        public static void Reserve()
        {
            RewardClaimFlyRunner runner = Runner;
            runner._reserved = true;
            runner.SetInputBlocked(true);
        }

        public static void Play(IReadOnlyList<RewardData> rewards, IReadOnlyList<RewardFlySource> sources,
            RewardSpriteConfig icons)
        {
            RewardClaimFlyRunner runner = _instance;
            if (runner != null)
                runner._reserved = false;

            if (rewards == null || rewards.Count == 0 || GameServices.RewardFly == null)
            {
                ReleaseIdleBlock(runner);
                return;
            }

            IGameContextService context = Eject.GetService<IGameContextService>();
            if (context != null && context.IsInGame)
            {
                ReleaseIdleBlock(runner);
                return;
            }

            IGameCoinData coinData = Eject.GetService<IGameCoinData>();
            RewardClaimPlan plan = RewardClaimPlan.Build(rewards, sources, icons,
                coinData != null ? coinData.CachedCoin : 0);
            if (plan.IsEmpty)
            {
                ReleaseIdleBlock(runner);
                return;
            }

            Runner.Enqueue(plan, coinData);
        }

        // Reserve() đã chặn input từ lúc bấm nút; nếu rốt cuộc không bay thì phải nhả ra.
        // Quà booster/life được grant dạng hoãn (addToCache) cũng phải cộng ngay tại đây,
        // không thì không có màn fly nào để nhả chúng ra.
        private static void ReleaseIdleBlock(RewardClaimFlyRunner runner)
        {
            FlushPendingRewards();

            if (runner != null && !runner._running)
                runner.SetInputBlocked(false);
        }

        private static void FlushPendingRewards()
        {
            Eject.GetService<IGameRewardCache>()?.FlushPending();
        }

        private static RewardClaimFlyRunner Runner
        {
            get
            {
                if (_instance == null)
                    _instance = new GameObject(nameof(RewardClaimFlyRunner)).AddComponent<RewardClaimFlyRunner>();

                return _instance;
            }
        }

        private void OnDestroy()
        {
            // Scene đổi giữa lúc đang bay: quà hoãn phải cộng ngay, không thì mất trắng.
            FlushPendingRewards();

            // Gate là static: scene đổi giữa lúc đang bay mà không nhả thì swipe chết luôn.
            PageSwipeGate.Unblock(this);

            if (_instance == this)
                _instance = null;
        }

        private void SetInputBlocked(bool blocked)
        {
            BallSort.OutGame.CoinFlyTapGuard.SetActive(blocked, WaitMessage);

            if (blocked)
                PageSwipeGate.Block(this);
            else
                PageSwipeGate.Unblock(this);
        }

        private void Enqueue(RewardClaimPlan plan, IGameCoinData coinData)
        {
            _coinData = coinData;
            _queue.Enqueue(plan);

            if (!_running)
                StartCoroutine(RunQueue());
        }

        private IEnumerator RunQueue()
        {
            _running = true;
            SetInputBlocked(true);

            while (_queue.Count > 0)
            {
                RewardClaimPlan plan = _queue.Dequeue();

                yield return GoHome();
                yield return PlayStage(plan.Coin);
                yield return PlayStage(plan.Items);
            }

            _running = false;

            // Chốt chặn: plan không có chặng item (quà bị lọc amount <= 0) thì pending vẫn phải cộng.
            FlushPendingRewards();

            // Reserve() của popup kế tiếp có thể đã chặn lại → đừng nhả đè lên nó.
            if (!_reserved)
                SetInputBlocked(false);
        }

        private IEnumerator GoHome()
        {
            if (PageManager.IsNullUnchecked)
                yield break;

            PageManager.Instance.Open(PageIds.Home, force: true);
            yield return new WaitForSeconds(HomeSlideDelay);
        }

        private IEnumerator PlayStage(List<RewardClaimStep> steps)
        {
            if (steps.Count == 0)
                yield break;

            int remaining = steps.Count;
            bool isCoinStage = false;
            bool isItemStage = false;
            float maxDelay = 0f;

            for (int i = 0; i < steps.Count; i++)
            {
                RewardClaimStep step = steps[i];
                bool isCoin = step.RewardId == RewardIds.Coin;
                isCoinStage |= isCoin;
                isItemStage |= !isCoin;
                maxDelay = Mathf.Max(maxDelay, step.Delay);

                GameServices.RewardFly.Fly(new RewardFlyRequest
                {
                    RewardId = step.RewardId,
                    TargetId = step.TargetId,
                    Amount = step.Amount,
                    FromSnapshot = step.From,
                    PresentFirst = step.Present,
                    IconOverride = step.Icon,
                    AmountText = step.AmountText,
                    StartAtSourceSize = step.StartAtSourceSize,
                    StartDelay = step.Delay,
                    OnItemArrived = isCoin ? ReleaseCoinShare : (System.Action<int>)null,
                    OnComplete = () => remaining--
                });
            }

            float deadline = Time.time + StageTimeout + maxDelay;
            yield return new WaitUntil(() => remaining <= 0 || Time.time >= deadline);

            if (isCoinStage && _coinData != null)
                _coinData.ReleaseCache(_coinData.CachedCoin);

            // Booster/life cộng thật khi icon đã tới đích (hoặc hết StageTimeout) → thanh life
            // và số booster nhảy đúng lúc item chạm nơi, không nhảy trước lúc popup vừa đóng.
            if (isItemStage)
                FlushPendingRewards();

            yield return new WaitForSeconds(StageGap);
        }

        private void ReleaseCoinShare(int share)
        {
            _coinData?.ReleaseCache(share);
        }
    }
}
