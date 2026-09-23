using System;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;

namespace BallSort.Gameplay
{
    public class ContainerHolderModifier : IHolderModifier, ILockableHolderModifier, IHolderCoverModifier
    {
        [Inject] private readonly IEventBus _eventBus;
        private Holder _holder;
        private IDisposable _completedSub;
        private IDisposable _setupSub;

        public bool IsUnlocked { get; private set; }
        public int RequiredColor { get; }
        public MoverCoverMode CoverMode => MoverCoverMode.Hide;

        public event Action<bool> OnUnlocked;

        public ContainerHolderModifier(string mechanicData)
        {
            RequiredColor = int.Parse(mechanicData);
        }

        public void Initialize(Holder holder)
        {
            _holder = holder;

            _completedSub = _eventBus.SubscribeAsDisposable<HolderCompletedEvent>(OnHolderCompleted);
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

            // If the completed holder has the required color, unlock this container
            if (evt.Holder != _holder)
            {
                int completedColor = evt.CompletedColor;
                if (completedColor == RequiredColor)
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
            _setupSub?.Dispose();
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