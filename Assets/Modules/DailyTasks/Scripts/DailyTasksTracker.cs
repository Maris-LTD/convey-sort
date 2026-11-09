using System;
using System.Collections.Generic;
using Games.Core.Events;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksTracker : IDisposable
    {
        private readonly IDailyTasksController _controller;
        private readonly IEventBus _eventBus;
        private readonly List<IDisposable> _subscriptions = new();

        public DailyTasksTracker(IDailyTasksController controller, IEventBus eventBus)
        {
            _controller = controller;
            _eventBus = eventBus;
            Bind();
        }

        public void Dispose()
        {
            Unbind();
        }

        private void Bind()
        {
            if (_eventBus == null || _controller == null)
                return;

            _subscriptions.Add(_eventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<BoosterUsedEvent>(OnBoosterUsed));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<BallSortedEvent>(OnBallSorted));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<RewardAdCompletedEvent>(OnRewardAdCompleted));
        }

        private void Unbind()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
                _subscriptions[i]?.Dispose();

            _subscriptions.Clear();
        }

        private void OnLevelCompleted(LevelCompletedEvent evt)
        {
            _controller.AddProgress(DailyTaskType.WinLevels, 1);
        }

        private void OnBoosterUsed(BoosterUsedEvent evt)
        {
            _controller.AddProgress(DailyTaskType.UseBoosters, 1);
        }

        private void OnBallSorted(BallSortedEvent evt)
        {
            int count = evt.Count > 0 ? evt.Count : 1;
            _controller.AddProgress(DailyTaskType.SortBalls, count);
        }

        private void OnRewardAdCompleted(RewardAdCompletedEvent evt)
        {
            _controller.AddProgress(DailyTaskType.WatchAd, 1);
        }
    }
}
