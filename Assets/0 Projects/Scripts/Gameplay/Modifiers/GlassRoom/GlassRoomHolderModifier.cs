using System;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;

namespace BallSort.Gameplay
{
    public class GlassRoomHolderModifier : IHolderModifier, ILockableHolderModifier
    {
        [Inject] private readonly IEventBus _eventBus;
        private Holder _holder;
        private IDisposable _completedSub;

        public bool IsUnlocked { get; private set; }
        public int RequiredCompletions { get; }
        public int RemainingCompletions { get; private set; }

        public event Action<bool> OnUnlocked;
        public event Action<int> OnCompletionsChanged;

        public GlassRoomHolderModifier(string mechanicData)
        {
            RequiredCompletions = int.Parse(mechanicData);
            RemainingCompletions = RequiredCompletions;
        }

        public void Initialize(Holder holder)
        {
            _holder = holder;

            _completedSub = _eventBus.SubscribeAsDisposable<HolderCompletedEvent>(OnHolderCompleted);

            if (RemainingCompletions <= 0)
            {
                Unlock(true);
            }
        }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive)
        {
            return IsUnlocked && currentCanReceive;
        }

        public bool ModifyIsCompleted(bool currentIsCompleted)
        {
            return IsUnlocked && currentIsCompleted;
        }

        public bool ModifyCanShuffle(bool currentCanShuffle)
        {
            return IsUnlocked && currentCanShuffle;
        }

        public string GetHolderLayer(string currentLayer)
        {
            return IsUnlocked ? currentLayer : "InHolderLock";
        }

        private void OnHolderCompleted(HolderCompletedEvent evt)
        {
            if (IsUnlocked) return;

            // Only decrement when a different holder is completed
            if (evt.Holder != _holder)
            {
                RemainingCompletions--;
                OnCompletionsChanged?.Invoke(RemainingCompletions);

                if (RemainingCompletions <= 0)
                {
                    Unlock(false);
                }
            }
        }
        
        private void Unlock(bool immediate)
        {
            if (IsUnlocked) return;
            IsUnlocked = true;

            _holder.NotifyUnlocked();
            _holder.RaiseLayerChanged();

            OnUnlocked?.Invoke(immediate);
        }

        public void OnMoverReleased(int index) {}

        public void OnMoverReceived(int index, Mover mover) {}

        public void Dispose()
        {
            _completedSub?.Dispose();
        }

        public bool OverrideInitialMovers(System.Collections.Generic.List<GameData.MoverData> rawMovers, System.Collections.Generic.List<Mover> targetMovers, System.Func<GameData.MoverData, Mover> instantiator)
        {
            return false;
        }

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick)
        {
            return IsUnlocked && currentCanClick;
        }
    }
}
