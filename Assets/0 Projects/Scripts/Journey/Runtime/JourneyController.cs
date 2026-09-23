using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Singletons;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public class JourneyController : SingletonDontDestroy<JourneyController>, IJourneyController, IEjectable
    {
        [SerializeField] private JourneyRewardData _data;
        [SerializeField] private JourneyRewardData _dataLoop;
        
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IUiAnalytics _uiAnalytics;
        private List<IDisposable> _subscriptions = new();
        
        public JourneyRewardData RewardData => _data;
        public JourneyRewardData RewardDataLoop => _dataLoop;

        private Sprite _image;

        public Sprite Image
        {
            get
            {
                if (_image == null)
                {
                    var index = UserData.Data.journeyImageIndex;
                    if (GetRewardJourney(index) is ChapterRewardJourney chapterReward) 
                        _image = chapterReward.Sprite;
                }

                return _image;
            }
        }


        public bool PendingChapterReward { get; private set; }
        public bool PendingLevelReward { get; private set; }

        // Progress của journey luôn tính tại level-1 (mốc = level hiện tại chưa được coi là đạt).
        private int ProgressLevel => Mathf.Max(0, (_userData?.Level ?? 0) - 1);

        public RewardJourney GetRewardJourney(int index)
        {
            if (index < 0 || _data == null || _data.rewards == null)
                return null;

            int nonLoopCount = _data.rewards.Length;

            if (index < nonLoopCount)
                return _data.rewards[index];

            // Loop mode: vượt quá level 300 → wrap từ đầu _dataLoop
            if (_dataLoop == null || _dataLoop.rewards.Length == 0)
                return null;

            int loopIndex = (index - nonLoopCount) % _dataLoop.rewards.Length;
            return _dataLoop.rewards[loopIndex];
        }

        public static Action OnImageChange;
        public static Action OnRewardClaimed;

        /// Duyệt tuần tự các reward chưa claim mà user đã đạt tới (level <= ProgressLevel),
        /// bắt đầu từ journeyRewardClaimed. Dừng khi hết data hoặc gặp item chưa đạt.
        /// Bỏ qua (skip) ChapterRewardJourney nếu thiếu sprite.
        private IEnumerable<(int index, RewardJourney reward)> GetReachedUnclaimedRewards()
        {
            int progressLevel = ProgressLevel;
            int claimedIndex = UserData.Data.journeyRewardClaimed;

            for (int index = claimedIndex >= 0 ? claimedIndex : 0;; index++)
            {
                var reward = GetRewardJourney(index);
                if (reward == null)
                    yield break;

                if (progressLevel < GetLevelByIndex(index))
                    yield break;

                if (!reward.IsValid())
                    continue;

                if (reward is ChapterRewardJourney { IsDefaultChapter: true })
                {
                    continue;
                }

                yield return (index, reward);
            }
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
            bool pendingChapter = false;
            bool pendingLevel = false;

            foreach (var (_, reward) in GetReachedUnclaimedRewards())
            {
                if (reward is ChapterRewardJourney) pendingChapter = true;
                else if (reward is LevelRewardJourney) pendingLevel = true;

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
            foreach (var (index, reward) in GetReachedUnclaimedRewards())
            {
                if (reward is ChapterRewardJourney)
                    return index;
            }

            return -1;
        }

        /// Tổng hợp tất cả LevelReward chưa claim mà user đã đạt, cộng dồn theo ItemType.
        public List<RewardData> BuildLevelReward()
        {
            var totals = new Dictionary<ItemType, int>();

            foreach (var (_, reward) in GetReachedUnclaimedRewards())
            {
                if (reward is not LevelRewardJourney levelReward)
                    continue;

                foreach (var r in levelReward.rewardData)
                {
                    totals.TryGetValue(r.itemType, out int cur);
                    totals[r.itemType] = cur + r.amount;
                }
            }

            var result = new List<RewardData>(totals.Count);
            foreach (var kvp in totals)
                result.Add(new RewardData(kvp.Key, kvp.Value));

            return result;
        }

        /// Đánh dấu đã claim tới reward có level lớn nhất mà vẫn <= progress hiện tại (level-1).
        public void OnClaimReward()
        {
            int lastReachedIndex = -1;
            foreach (var (index, _) in GetReachedUnclaimedRewards())
                lastReachedIndex = index;

            if (lastReachedIndex >= 0)
            {
                UserData.Data.journeyRewardClaimed = lastReachedIndex + 1;
                UserData.Save();
            }

            RefreshPendingRewards();
            OnRewardClaimed?.Invoke();
        }

        public void ChangeImage(int index)
        {
            if (GetRewardJourney(index) is ChapterRewardJourney chapterReward)
            {
                _image = chapterReward.Sprite;
                UserData.Data.journeyImageIndex = index;
                UserData.Save();
                OnImageChange?.Invoke();
                // User Activity: đổi background journey. element_id OPEN nên ghi nguyên văn.
                _uiAnalytics?.Click("btn_change_background");
            }
        }

        public void Register(IScope scope) => scope.Register<IJourneyController>(this);
        public void Unregister(IScope scope) => scope.Unregister<IJourneyController>();
    }
}