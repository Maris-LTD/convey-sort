using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Beside each run of consecutive same-color movers in a holder, draws "a/b":
    // a = movers in this group, b = movers in this group plus every group before it in the same holder.
    public static class MapHolderGroupGizmoDrawer
    {
        private const float SideOffset = 1f;
        private static readonly Color LabelColor = new(1f, 0.95f, 0.5f);

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawGroupLabels(MapAuthoringContext context, GizmoType gizmoType)
        {
            var holders = context.Holders;
            if (holders == null) return;

            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = LabelColor },
                fontSize = 12,
            };

            foreach (var entry in holders)
            {
                if (entry?.view != null && entry.movers != null) DrawHolder(entry, style);
            }
        }

        private static void DrawHolder(HolderEntry entry, GUIStyle style)
        {
            var view = entry.view;
            // Match the mover preview placement: custom-layout modifiers (Tunnel) lay every mover out by
            // computed position, otherwise movers are bottom-aligned in the prefab slots.
            var layout = entry.modifier?.MoverPreviewLayout(view, entry.movers.Count);
            int count = layout != null
                ? Mathf.Min(entry.movers.Count, layout.Count)
                : Mathf.Min(entry.movers.Count, view.SlotCount);
            if (count == 0) return;

            int offset = layout != null ? 0 : view.SlotCount - count;
            // Flipped holders sit on the opposite side of their track, so the labels go to the left to stay clear of the body.
            Vector3 side = (entry.flipped ? -view.transform.right : view.transform.right) * SideOffset;

            Vector3 MoverPos(int dataIndex) => layout != null
                ? view.transform.TransformPoint(layout[dataIndex])
                : SlotPos(view, offset + dataIndex);

            int cumulative = 0;
            int start = 0;

            for (int i = 1; i <= count; i++)
            {
                bool boundary = i == count || entry.movers[i].colorId != entry.movers[start].colorId;
                if (!boundary) continue;

                int groupCount = i - start;
                cumulative += groupCount;

                Vector3 center = (MoverPos(start) + MoverPos(i - 1)) * 0.5f + side;
                Handles.Label(center, $"{groupCount}/{cumulative}", style);

                start = i;
            }
        }

        private static Vector3 SlotPos(HolderView view, int slotIndex)
        {
            var slot = view.GetSlot(slotIndex);
            return slot != null ? slot.position : view.transform.position;
        }
    }
}
