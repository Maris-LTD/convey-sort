using BallSort.GameData;
using BallSort.Gameplay;
using UnityEngine;

namespace BallSort.MapTool.Modifiers
{
    public enum LongPairRole
    {
        Leader = 0,   // front / top ball (drives the pair, lands on the front slot)
        Follower = 1, // back / bottom ball (directly below the leader)
    }

    /// <summary>Two same-color balls stacked vertically (same column, adjacent rows) that move, receive
    /// and shuffle as one unit. Author both balls with the same groupId; one Leader and one Follower.</summary>
    public sealed class LongMoverConfig : MoverModifierConfig
    {
        [Tooltip("Long pair group id — the two balls sharing this id are one long ball.")]
        public int groupId;

        [Tooltip("Role in the pair. Leader = front/top; Follower = back/bottom (directly below the leader).")]
        public LongPairRole role = LongPairRole.Leader;

        public override MechanicType Type => MechanicType.LongMover;

        // Inner format is Newtonsoft JSON at runtime; LongMoverMetaData is plain-field [Serializable],
        // so JsonUtility produces the same shape and round-trips through both serializers (mirrors FrozenConfig).
        public override string ToMechanicData() =>
            JsonUtility.ToJson(new LongMoverMetaData { groupId = groupId, role = (int)role });

        public override void FromMechanicData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            var meta = JsonUtility.FromJson<LongMoverMetaData>(data);
            if (meta == null) return;
            groupId = meta.groupId;
            role = (LongPairRole)meta.role;
        }

        // Grouped mechanic (one capsule spans two movers) and the art isn't authored yet, so there is no
        // per-mover spawned preview; the pairing is shown by MapLongMoverGizmoDrawer instead.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors) => null;
    }
}
