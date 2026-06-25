using System;
using BallSort.Gameplay.Events;

namespace BallSort.Gameplay
{
    public class HiddenMoverModifier : IMoverModifier
    {
        private Mover _mover;
        private bool _isRevealed;

        private IDisposable _releaseCompletedSub;
        private IDisposable _setupSub;
        private IDisposable _spawnSub;
        private IDisposable _removedSub;

        public void Initialize(Mover mover)
        {
            _mover = mover;

            _releaseCompletedSub = GameplayEventBus.SubscribeAsDisposable<HolderReleaseCompletedEvent>(OnHolderReleaseCompleted);
            _setupSub = GameplayEventBus.SubscribeAsDisposable<LevelSetUpEvent>(OnLevelSetUp);
            _spawnSub = GameplayEventBus.SubscribeAsDisposable<HolderSpawnedEvent>(OnHolderSpawned);
            _removedSub = GameplayEventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(OnMoverRemoved);
        }

        public bool ModifyCanClick(bool currentCanClick)
        {
            return _isRevealed && currentCanClick;
        }

        public int ModifyColorId(int currentColorId)
        {
            return _isRevealed ? currentColorId : -1;
        }

        public bool ModifyCanShuffle(bool canShuffle)
        {
            return canShuffle;
        }

        private void OnLevelSetUp(LevelSetUpEvent evt)
        {
            CheckRevealState();
        }

        private void OnHolderSpawned(HolderSpawnedEvent evt)
        {
            if (evt.Holder.Movers.Contains(_mover))
            {
                CheckRevealState();
            }
        }

        private void OnHolderReleaseCompleted(HolderReleaseCompletedEvent evt)
        {
            if (_isRevealed) return;

            var holder = evt.Holder;
            if (holder.Movers.Contains(_mover))
            {
                CheckRevealState();
            }
        }

        private void CheckRevealState()
        {
            if (_isRevealed) return;

            var holder = FindMyHolder();
            if (holder == null) return;

            int myIndex = holder.Movers.IndexOf(_mover);
            if (myIndex == -1) return;

            if (myIndex < 2 || holder.Movers[myIndex - 2] == null)
            {
                Reveal();
            }
        }

        private Holder FindMyHolder()
        {
            return _mover?.GetHolder?.Invoke();
        }

        private void OnMoverRemoved(MoverRemovedFromGameEvent evt)
        {
            if (evt.Mover == _mover)
            {
                Reveal();
            }
        }

        private void Reveal()
        {
            if (_isRevealed) return;

            _isRevealed = true;
            _mover.NotifyStateChanged();
            _mover.SetClickable(true);
        }

        public void Dispose()
        {
            _releaseCompletedSub?.Dispose();
            _setupSub?.Dispose();
            _spawnSub?.Dispose();
            _removedSub?.Dispose();
        }
    }
}