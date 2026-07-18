using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public class JourneyController : SingletonDontDestroy<JourneyController>, IJourneyController, IEjectable
    {
        [SerializeField] private JourneyRewardData _data;
        [SerializeField] private JourneyRewardData _dataLoop;
        
        [Inject] private readonly IEventBus _eventBus;
        private List<IDisposable> _subscriptions = new();
        
        public JourneyRewardData RewardData => _data;
        public JourneyRewardData RewardDataLoop => _dataLoop;

        public bool PendingChapterReward { get; private set; }
        public bool PendingLevelReward { get; private set; }

        public RewardJourney GetRewardJourney(int index)
        {
            int nonLoopCount = _data.rewards.Length;

            if (index < nonLoopCount)
                return _data.rewards[index];

            // Loop mode: vượt quá level 300 → wrap từ đầu _dataLoop
            if (_dataLoop == null || _dataLoop.rewards.Length == 0)
                return null;

            int loopIndex = (index - nonLoopCount) % _dataLoop.rewards.Length;
            return _dataLoop.rewards[loopIndex];
        }

        public int GetLevelByIndex(int index)
        {
            int nonLoopCount = _data.rewards.Length;

            // Non-loop: trả về mốc level để đạt item (chapter dùng end, level dùng level)
            if (index < nonLoopCount)
            {
                return _data.rewards[index] switch
                {
                    ChapterRewardJourney chap => chap.end,
                    _ => _data.rewards[index].level
                };
            }

            // Loop: level tăng +10 liên tục kể từ level cuối của non-loop
            int lastNonLoopLevel = 0;
            for (int i = nonLoopCount - 1; i >= 0; i--)
            {
                if (_data.rewards[i] is LevelRewardJourney last)
                {
                    lastNonLoopLevel = last.level;
                    break;
                }
            }

            int loopIndex = index - nonLoopCount;  // 0, 1, 2, ...
            return lastNonLoopLevel + (loopIndex + 1) * 10;
        }
        
        private void Start()
        {
            Bind();
            RefreshPendingRewards();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnBind();
        }

        private void Bind()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnLevelCompleted));
        }

        private void UnBind()
        {
            if (_subscriptions == null)
                return;

            foreach (var subscription in _subscriptions)
            {
                subscription.Dispose();
            }
            _subscriptions.Clear();
            _subscriptions = null;
        }

        private void OnLevelCompleted(TrackLevelCompletedEvent e)
        {
            RefreshPendingRewards();
        }

        /// Quét các item chưa claim mà user đã đạt tới → set cờ pending theo từng loại reward.
        public void RefreshPendingRewards()
        {
            int userLevel = UserData.Data.level;
            int claimedIndex = UserData.Data.journeyRewardClaimed;

            bool pendingChapter = false;
            bool pendingLevel = false;

            // Duyệt từ item chưa claim tiếp theo, dừng khi gặp item chưa đạt.
            for (int index = claimedIndex; ; index++)
            {
                int itemLevel = GetLevelByIndex(index);
                if (userLevel < itemLevel)
                    break;

                var reward = GetRewardJourney(index);
                switch (reward)
                {
                    case ChapterRewardJourney:
                        pendingChapter = true;
                        break;
                    case LevelRewardJourney:
                        pendingLevel = true;
                        break;
                }

                // Cả 2 loại đã pending → không cần quét tiếp.
                if (pendingChapter && pendingLevel)
                    break;
            }

            PendingChapterReward = pendingChapter;
            PendingLevelReward = pendingLevel;
        }

        /// Tìm index của ChapterReward pending đầu tiên (chưa claim mà user đã đạt).
        /// Trả về -1 nếu không có.
        public int GetPendingChapterIndex()
        {
            int userLevel = UserData.Data.level;
            int claimedIndex = UserData.Data.journeyRewardClaimed;

            for (int index = claimedIndex; ; index++)
            {
                if (userLevel < GetLevelByIndex(index))
                    break;

                if (GetRewardJourney(index) is ChapterRewardJourney)
                    return index;
            }

            return -1;
        }

        /// Tổng hợp tất cả LevelReward chưa claim mà user đã đạt, cộng dồn theo ItemType.
        public List<RewardData> BuildLevelReward()
        {
            int userLevel = UserData.Data.level;
            int claimedIndex = UserData.Data.journeyRewardClaimed;

            // itemType → tổng amount
            var totals = new Dictionary<ItemType, int>();

            for (int index = claimedIndex; ; index++)
            {
                int itemLevel = GetLevelByIndex(index);
                if (userLevel < itemLevel)
                    break;

                if (GetRewardJourney(index) is LevelRewardJourney levelReward)
                {
                    foreach (var r in levelReward.rewardData)
                    {
                        totals.TryGetValue(r.itemType, out int cur);
                        totals[r.itemType] = cur + r.amount;
                    }
                }
            }

            var result = new List<RewardData>(totals.Count);
            foreach (var kvp in totals)
                result.Add(new RewardData(kvp.Key, kvp.Value));

            return result;
        }

        /// Đánh dấu đã claim tới reward có level lớn nhất mà vẫn <= level hiện tại của user.
        public void OnClaimReward()
        {
            int userLevel = UserData.Data.level;
            int claimedIndex = UserData.Data.journeyRewardClaimed;

            // Tìm index cuối cùng mà user đã đạt (level <= userLevel)
            int lastReachedIndex = -1;
            for (int index = claimedIndex; ; index++)
            {
                if (userLevel < GetLevelByIndex(index))
                    break;
                lastReachedIndex = index;
            }

            if (lastReachedIndex >= 0)
            {
                UserData.Data.journeyRewardClaimed = lastReachedIndex + 1;
                UserData.Save();
            }

            RefreshPendingRewards();
        }

        public void Register(IScope scope) => scope.Register<IJourneyController>(this);
        public void Unregister(IScope scope) => scope.Unregister<IJourneyController>();
    }
}