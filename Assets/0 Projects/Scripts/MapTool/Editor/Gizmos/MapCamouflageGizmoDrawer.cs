using BallSort.GameData;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Preview của camo ball chỉ hiện MÀU GIẢ, nên vẽ thêm một gizmo hình khối theo màu thật bên dưới
    /// để designer kiểm tra được level (song song với MapHiddenGizmoDrawer).
    /// </summary>
    public static class MapCamouflageGizmoDrawer
    {
        private const float Size = 0.22f;
        private static readonly Vector3 Offset = -Vector3.forward;

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawCamouflageHints(MapAuthoringContext context, GizmoType gizmoType)
        {
            var colors = context.ColorConfigDb;
            if (colors == null) return;

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;

                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>(true))
                {
                    int i = preview.index;
                    if (i < 0 || i >= entry.movers.Count) continue;

                    var mover = entry.movers[i];
                    if (mover == null) continue;

                    bool camouflaged = false;
                    foreach (var mod in mover.AllModifiers())
                    {
                        if (mod is CamouflageConfig { camoColorId: >= 0 }) { camouflaged = true; break; }
                    }
                    if (!camouflaged) continue;
                    if (!HasColor(colors, mover.colorId)) continue;

                    // Khối vuông (khác hình cầu của Hidden) để phân biệt ngay bằng mắt.
                    Gizmos.color = colors.GetColor(mover.colorId);
                    Gizmos.DrawCube(preview.transform.position + Offset, Vector3.one * Size);
                }
            }
        }

        private static bool HasColor(ColorConfigDb colors, int colorId)
        {
            foreach (var config in colors.Configs)
            {
                if (config.colorId == colorId) return true;
            }
            return false;
        }
    }
}
