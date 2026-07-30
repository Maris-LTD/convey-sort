using System;
using Electron.Eject;
using Newtonsoft.Json;

namespace BallSort.Gameplay
{
    [Serializable]
    public class FrozenMetaData
    {
        public int groupId;
        public int remaining;
    }

    public class FrozenMoverModifier : IMoverModifier, IReceptionBlockingMoverModifier
    {
        [Inject] private readonly IFrozenManager _frozenManager;

        private FrozenGroup _frozenGroup;
        private readonly int _frozenGroupId;
        private Mover _mover;
        private bool _isMelted;

        public int GroupId => _frozenGroup?.groupId ?? _frozenGroupId;
        public FrozenGroup FrozenGroup => _frozenGroup;

        public bool IsFrozen => _frozenGroup != null && _frozenGroup.remaining > 0;

        public bool BlocksReception => IsFrozen;

        public FrozenMoverModifier(string metaData)
        {
            FrozenMetaData data = JsonConvert.DeserializeObject<FrozenMetaData>(metaData);
            _frozenGroupId = data.groupId;
            _frozenGroup = _frozenManager.GetFrozen(data.groupId);
            _frozenGroup.remaining = data.remaining;
        }
        
        public void Initialize(Mover mover)
        {
            _mover = mover;
            if (_frozenGroup != null)
            {
                _frozenGroup.OnFrozenMelted += HandleFrozenMelted;
            }
            _isMelted = false;
        }

        private void HandleFrozenMelted()
        {
            if (_mover != null)
            {
                _mover.NotifyStateChanged();
                var holder = _mover.GetHolder?.Invoke();
                holder?.UpdateClickableMovers();
            }
            
            _isMelted = true;
        }

        public bool ModifyCanClick(bool currentCanClick)
        {
            bool isMelted = _frozenGroup == null || _frozenGroup.remaining <= 0;
            return currentCanClick && isMelted;
        }

        public int ModifyColorId(int currentColorId)
        {
            return currentColorId;
        }

        public bool ModifyCanShuffle(bool canShuffle)
        {
            return canShuffle && _isMelted;
        }

        public void Dispose()
        {
            if (_frozenGroup != null)
            {
                _frozenGroup.OnFrozenMelted -= HandleFrozenMelted;
                _frozenGroup = null;
            }
            _mover = null;
        }
    }
}