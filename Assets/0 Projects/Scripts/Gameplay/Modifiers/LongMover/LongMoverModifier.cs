using System;
using Electron.Eject;
using Newtonsoft.Json;

namespace BallSort.Gameplay
{
    [Serializable]
    public class LongMoverMetaData
    {
        public int groupId;
        public int role; // 0 = leader (front), 1 = follower (back)
    }

    // Marker + group-registration modifier. All behaviour (atomic release, paired reception,
    // rigid travel, block-locked shuffle) lives in the systems that detect membership via
    // mover.Modifiers.OfType<LongMoverModifier>() and read the shared LongMoverGroup.
    public class LongMoverModifier : IMoverModifier
    {
        [Inject] private readonly ILongMoverManager _longMoverManager;

        private readonly LongMoverGroup _group;
        private readonly int _role;
        private Mover _mover;

        public int GroupId => _group?.groupId ?? -1;
        public LongMoverGroup Group => _group;
        public bool IsLeader => _role == 0;

        public LongMoverModifier(string metaData)
        {
            var data = JsonConvert.DeserializeObject<LongMoverMetaData>(metaData);
            if (data != null)
            {
                _role = data.role;
                _group = _longMoverManager.GetGroup(data.groupId);
            }
        }

        public void Initialize(Mover mover)
        {
            _mover = mover;
            if (_group == null) return;

            if (IsLeader) _group.Leader = mover;
            else _group.Follower = mover;
        }

        public bool ModifyCanClick(bool currentCanClick) => currentCanClick;

        public int ModifyColorId(int currentColorId) => currentColorId;

        public bool ModifyCanShuffle(bool canShuffle) => canShuffle;

        public void Dispose()
        {
            _mover = null;
        }
    }
}
