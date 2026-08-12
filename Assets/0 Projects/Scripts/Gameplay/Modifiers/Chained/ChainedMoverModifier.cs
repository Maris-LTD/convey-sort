using System;
using Electron.Eject;
using Newtonsoft.Json;

namespace BallSort.Gameplay
{
    [Serializable]
    public class ChainedMoverMetaData
    {
        public int groupId;

        // Mắt xích thứ mấy trong cụm: 0 = hàng gần miệng Park nhất. Mọi ball cùng một hàng dùng chung order.
        public int order;
    }

    // Marker + đăng ký nhóm. Mọi hành vi (ra Road nguyên cụm, đứt dây, shuffle theo khối, compact theo
    // khối) nằm ở các hệ thống nhận diện thành viên qua ChainedRelease.GetModifier và đọc ChainedGroup
    // dùng chung — cùng khuôn với LongMoverModifier.
    public class ChainedMoverModifier : IMoverModifier
    {
        [Inject] private readonly IChainedMoverManager _chainedMoverManager;

        private readonly ChainedGroup _group;
        private readonly int _order;
        private Mover _mover;

        public ChainedGroup Group => _group;
        public int Order => _order;
        public int GroupId => _group?.groupId ?? -1;

        public ChainedMoverModifier(string metaData)
        {
            if (string.IsNullOrWhiteSpace(metaData)) return;

            var data = JsonConvert.DeserializeObject<ChainedMoverMetaData>(metaData);
            if (data == null) return;

            _order = data.order;
            _group = _chainedMoverManager.GetGroup(data.groupId);
        }

        public void Initialize(Mover mover)
        {
            _mover = mover;
            _group?.Register(_order, mover);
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
