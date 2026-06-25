using System;
using System.Collections.Generic;
using BallSort.GameData;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class LockHolderModifier : IHolderModifier, ILockableHolderModifier
    {
        [Inject] private readonly ILockManager _lockManager;

        private Holder _holder;

        public int LockColorId { get; }
        public bool IsUnlocked { get; private set; }

        public event Action OnUnlocked;

        public LockHolderModifier(string mechanicData)
        {
            if (int.TryParse(mechanicData, out int colorId))
            {
                LockColorId = colorId;
            }
            else
            {
                LockColorId = -1;
            }
        }

        public void Initialize(Holder holder)
        {
            _holder = holder;
            _lockManager?.RegisterLock(this);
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

        public void OnMoverReleased(int index) {}

        public void OnMoverReceived(int index, Mover mover) {}

        public void Dispose()
        {
            _lockManager?.UnregisterLock(this);
            _holder = null;
        }

        public bool OverrideInitialMovers(List<MoverData> rawMovers, List<Mover> targetMovers, Func<MoverData, Mover> instantiator)
        {
            return false;
        }

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick)
        {
            return IsUnlocked && currentCanClick;
        }

        public void Unlock()
        {
            if (IsUnlocked) return;
            IsUnlocked = true;

            _holder?.UpdateClickableMovers();
            _holder?.onLayerChanged?.Invoke();
            OnUnlocked?.Invoke();
        }
    }
}