using System.Collections.Generic;
using BallSort.GameData;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Draws a connector between the two balls of each Long pair (in the pair's color) so the author can see
    /// the pairing without a spawned capsule preview. The leader end is drawn slightly larger.
    /// </summary>
    public static class MapLongMoverGizmoDrawer
    {
        private static readonly Vector3 Offset = -Vector3.forward; // pull toward camera to avoid overlap

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawLongPairs(MapAuthoringContext context, GizmoType gizmoType)
        {
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;

                var posByIndex = new Dictionary<int, Vector3>();
                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>(true))
                {
                    if (preview != null) posByIndex[preview.index] = preview.transform.position;
                }

                var leaderIndex = new Dictionary<int, int>();
                var followerIndex = new Dictionary<int, int>();
                var groupColor = new Dictionary<int, int>();

                for (int i = 0; i < entry.movers.Count; i++)
                {
                    var m = entry.movers[i];
                    if (m == null) continue;
                    LongMoverConfig lm = null;
                    foreach (var mod in m.AllModifiers())
                    {
                        if (mod is LongMoverConfig found) { lm = found; break; }
                    }
                    if (lm == null) continue;

                    if (lm.role == LongPairRole.Leader) leaderIndex[lm.groupId] = i;
                    else followerIndex[lm.groupId] = i;
                    groupColor[lm.groupId] = m.colorId;
                }

                foreach (var kv in leaderIndex)
                {
                    if (!followerIndex.TryGetValue(kv.Key, out int fIdx)) continue;
                    if (!posByIndex.TryGetValue(kv.Value, out var pLeader)) continue;
                    if (!posByIndex.TryGetValue(fIdx, out var pFollower)) continue;

                    Gizmos.color = HasColor(context.ColorConfigDb, groupColor[kv.Key])
                        ? context.ColorConfigDb.GetColor(groupColor[kv.Key])
                        : Color.cyan;

                    Vector3 a = pLeader + Offset;
                    Vector3 b = pFollower + Offset;
                    Gizmos.DrawLine(a, b);
                    Gizmos.DrawWireSphere(a, 0.18f);
                    Gizmos.DrawWireSphere(b, 0.12f);
                }
            }
        }

        private static bool HasColor(ColorConfigDb colors, int colorId)
        {
            if (colors == null) return false;
            foreach (var config in colors.Configs)
            {
                if (config.colorId == colorId) return true;
            }
            return false;
        }
    }
}
