using BallSort.GameData;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>
    /// Cụm Chained Ball: 2..4 hàng liên tiếp trong CÙNG một Park, nối theo thứ tự. Author bằng cách cho
    /// mọi ball trong cụm chung một <see cref="groupId"/>, và <see cref="order"/> = chỉ số hàng trong cụm
    /// (0 = hàng gần miệng Park nhất) — các ball cùng một hàng dùng chung order.
    ///
    /// Dùng nút "Chain Selected Rows" trong cửa sổ Mover Data để gán tự động thay vì điền tay.
    /// </summary>
    public sealed class ChainedMoverConfig : MoverModifierConfig
    {
        [Tooltip("Chained group id — mọi ball chung id này thuộc cùng một cụm.")]
        public int groupId;

        [Tooltip("Mắt xích thứ mấy trong cụm (0 = hàng gần miệng Park nhất). Các ball cùng một hàng chung order.")]
        [MinValue(0)] public int order;

        public override MechanicType Type => MechanicType.Chained;

        // Inner format là Newtonsoft JSON lúc runtime; ChainedMoverMetaData là [Serializable] toàn field
        // phẳng nên JsonUtility sinh ra đúng shape đó và round-trip qua cả hai serializer (giống LongMoverConfig).
        public override string ToMechanicData() =>
            JsonUtility.ToJson(new ChainedMoverMetaData { groupId = groupId, order = order });

        public override void FromMechanicData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;

            var meta = JsonUtility.FromJson<ChainedMoverMetaData>(data);
            if (meta == null) return;

            groupId = meta.groupId;
            order = meta.order;
        }

        // Mechanic theo cụm (một khung phủ nhiều ball) nên không có preview riêng từng ball:
        // ChainedGroupPreviewBuilder dựng khung, MapChainedGizmoDrawer vẽ dây và số mắt xích.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors) => null;
    }
}
