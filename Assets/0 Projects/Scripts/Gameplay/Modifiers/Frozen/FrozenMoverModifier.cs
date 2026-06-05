using System;
using Newtonsoft.Json;

namespace VcGame.Gameplay
{
    [Serializable]
    public class FrozenMetaData
    {
        public int groupId;
        public int remaining;
    }
    
    public class FrozenMoverModifier : IMoverModifier
    {
        private FrozenGroup _frozenGroup;
        private int _frozenGroupId;
        private Mover _mover;

        public int GroupId => _frozenGroup != null ? _frozenGroup.groupId : _frozenGroupId;
        public FrozenGroup FrozenGroup => _frozenGroup;
        
        public FrozenMoverModifier(string metaData)
        {
            FrozenMetaData data = JsonConvert.DeserializeObject<FrozenMetaData>(metaData);
            _frozenGroupId = data.groupId;
            _frozenGroup = FrozenManager.Instance.GetFrozen(data.groupId);
            _frozenGroup.remaining = data.remaining;
        }
        
        public void Initialize(Mover mover)
        {
            _mover = mover;
            if (_frozenGroup != null)
            {
                _frozenGroup.OnFrozenMelted += HandleFrozenMelted;
            }
        }

        private void HandleFrozenMelted()
        {
            if (_mover != null)
            {
                _mover.NotifyStateChanged();
                var holder = _mover.GetHolder?.Invoke();
                holder?.UpdateClickableMovers();
            }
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