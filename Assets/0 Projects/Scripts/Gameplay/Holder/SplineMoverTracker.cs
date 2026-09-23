using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;

namespace BallSort.Gameplay
{
    public class SplineMoverTracker : IDisposable
    {
        [Inject] private readonly IEventBus _eventBus;
        private readonly List<Mover> _allMovers = new();
        private int _totalMoversCount;
        private int _activeMoversOnSplinesCount;
        private int _maxMoversOnSplines;
        private readonly Func<List<Holder>> _getHolders;

        private readonly List<IDisposable> _subscriptions = new();

        public int ActiveMoversOnSplinesCount => _activeMoversOnSplinesCount;
        public int TotalMoversCount => _totalMoversCount;
        
        public int MaxMoversOnSplines
        {
            get => _maxMoversOnSplines;
            set
            {
                _maxMoversOnSplines = value;
                PublishCountChanged();
            }
        }

        public SplineMoverTracker(Func<List<Holder>> getHolders, int initialMax)
        {
            _getHolders = getHolders;
            _maxMoversOnSplines = initialMax;

            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(HandleMoverReleasedEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverArrivedInHolderEvent>(HandleMoverReceivedEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MaxSlotChangedEvent>(HandleMaxSlotCountChanged));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(HandleMoverRemovedFromGameEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverEnteredPlayEvent>(HandleMoverEnteredPlay));
        }

        private void HandleMoverEnteredPlay(MoverEnteredPlayEvent evt)
        {
            if (evt.Mover != null && !_allMovers.Contains(evt.Mover))
            {
                _allMovers.Add(evt.Mover);
                _totalMoversCount++;
                PublishCountChanged();
            }
        }

        public void AddMovers(IEnumerable<Mover> movers)
        {
            foreach (var mover in movers)
            {
                if (mover != null)
                {
                    _allMovers.Add(mover);
                    _totalMoversCount++;
                }
            }
            PublishCountChanged();
        }

        public void RemoveMovers(IEnumerable<Mover> movers)
        {
            foreach (var mover in movers)
            {
                if (mover != null && _allMovers.Remove(mover))
                {
                    _totalMoversCount--;
                }
            }
            PublishCountChanged();
        }

        public void RemoveOnSplineMover(Mover mover)
        {
            if (mover != null && _allMovers.Remove(mover))
            {
                _totalMoversCount--;
                if (_activeMoversOnSplinesCount > 0)
                {
                    _activeMoversOnSplinesCount--;
                }
                PublishCountChanged();
            }
        }

        public void Clear()
        {
            _allMovers.Clear();
            _totalMoversCount = 0;
            _activeMoversOnSplinesCount = 0;
        }

        public List<Mover> GetMoversOnSplines()
        {
            List<Mover> onSplines = new List<Mover>();
            var holders = _getHolders?.Invoke();
            if (holders == null) return onSplines;

            foreach (var mover in _allMovers)
            {
                if (!IsMoverInAnyHolder(mover, holders))
                {
                    onSplines.Add(mover);
                }
            }
            return onSplines;
        }

        private bool IsMoverInAnyHolder(Mover mover, List<Holder> holders)
        {
            foreach (var holder in holders)
            {
                if (holder != null && holder.Movers.Contains(mover))
                {
                    return true;
                }
            }
            return false;
        }

        private void HandleMoverReleasedEvent(MoverReleasedFromHolderEvent evt)
        {
            var holders = _getHolders?.Invoke();
            if (holders != null && holders.Contains(evt.Holder))
            {
                _activeMoversOnSplinesCount++;
                PublishCountChanged();
            }
        }

        private void HandleMoverReceivedEvent(MoverArrivedInHolderEvent evt)
        {
            var holders = _getHolders?.Invoke();
            if (holders != null && holders.Contains(evt.Holder))
            {
                _activeMoversOnSplinesCount--;
                PublishCountChanged();
            }
        }

        private void HandleMoverRemovedFromGameEvent(MoverRemovedFromGameEvent evt)
        {
            if (_allMovers.Remove(evt.Mover))
            {
                _totalMoversCount--;
            }
        }

        private void HandleMaxSlotCountChanged(MaxSlotChangedEvent evt)
        {
            _maxMoversOnSplines = evt.NewMaxCount;
            PublishCountChanged();
        }

        public void PublishCountChanged()
        {
            _eventBus.Publish(new MoversCountChangedEvent
            {
                ActiveCount = _activeMoversOnSplinesCount,
                MaxCount = _maxMoversOnSplines
            });
        }

        public void Dispose()
        {
            foreach (var sub in _subscriptions)
            {
                sub.Dispose();
            }
            _subscriptions.Clear();
        }
    }
}
