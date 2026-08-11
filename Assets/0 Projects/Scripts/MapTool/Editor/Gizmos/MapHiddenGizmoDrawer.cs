using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Draws a small sphere gizmo in the real color of each hidden mover (whose preview is covered by the
    /// HiddenView), so the author can still tell what colour is underneath.
    /// </summary>
    public static class MapHiddenGizmoDrawer
    {
        private const float Radius = 0.15f;
        private static readonly Vector3 Offset = -Vector3.forward; // pull toward camera to avoid overlap

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawHiddenHints(MapAuthoringContext context, GizmoType gizmoType)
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
                    bool hidden = false;
                    bool covered = false;
                    foreach (var mod in mover.AllModifiers())
                    {
                        if (mod is HiddenConfig) hidden = true;
                        // Còn lớp che ngoài Hidden (Camouflage): ruột đã được MoverAuthoringService spawn
                        // thành ball thật thu nhỏ, gizmo chỉ chồng lên nó.
                        else if (mod.PreviewMaskLayer > MaskLayers.Hidden) covered = true;
                    }
                    if (!hidden || covered) continue;
                    if (!HasColor(colors, mover.colorId)) continue;

                    Gizmos.color = colors.GetColor(mover.colorId);
                    Gizmos.DrawSphere(preview.transform.position + Offset, Radius);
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
