using System.Collections.Generic;
using BallSort.GameData;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Vẽ dây nối các mắt xích của mỗi cụm Chained kèm nhãn "g{groupId}·{order}". Khung preview
    /// (<see cref="ChainedGroupPreviewBuilder"/>) cho thấy hình dạng cụm; gizmo này cho thấy THỨ TỰ mắt
    /// xích — thứ duy nhất không nhìn ra được từ hình, và cũng là thứ dễ gán sai nhất.
    /// </summary>
    public static class MapChainedGizmoDrawer
    {
        private static readonly Vector3 Offset = -Vector3.forward * 1.2f;

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawChainedGroups(MapAuthoringContext context, GizmoType gizmoType)
        {
            var centers = new Dictionary<int, SortedDictionary<int, List<Vector3>>>();
            var colors = new Dictionary<int, int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;

                var posByIndex = new Dictionary<int, Vector3>();
                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>(true))
                {
                    if (preview != null) posByIndex[preview.index] = preview.transform.position;
                }

                for (int i = 0; i < entry.movers.Count; i++)
                {
                    var mover = entry.movers[i];
                    if (mover == null) continue;

                    ChainedMoverConfig chained = null;
                    foreach (var modifier in mover.AllModifiers())
                    {
                        if (modifier is ChainedMoverConfig found) { chained = found; break; }
                    }
                    if (chained == null) continue;
                    if (!posByIndex.TryGetValue(i, out var position)) continue;

                    if (!centers.TryGetValue(chained.groupId, out var orders))
                    {
                        orders = new SortedDictionary<int, List<Vector3>>();
                        centers[chained.groupId] = orders;
                        colors[chained.groupId] = mover.colorId;
                    }

                    if (!orders.TryGetValue(chained.order, out var list))
                    {
                        list = new List<Vector3>();
                        orders[chained.order] = list;
                    }
                    list.Add(position);
                }
            }

            foreach (var pair in centers)
            {
                Gizmos.color = HasColor(context.ColorConfigDb, colors[pair.Key])
                    ? context.ColorConfigDb.GetColor(colors[pair.Key])
                    : Color.magenta;

                Vector3 previous = Vector3.zero;
                bool hasPrevious = false;

                foreach (var order in pair.Value)
                {
                    Vector3 center = Average(order.Value) + Offset;

                    Gizmos.DrawWireSphere(center, 0.16f);
                    Handles.Label(center, $"g{pair.Key}·{order.Key}");

                    if (hasPrevious) Gizmos.DrawLine(previous, center);
                    previous = center;
                    hasPrevious = true;
                }
            }
        }

        private static Vector3 Average(List<Vector3> points)
        {
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < points.Count; i++) sum += points[i];
            return points.Count > 0 ? sum / points.Count : sum;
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
