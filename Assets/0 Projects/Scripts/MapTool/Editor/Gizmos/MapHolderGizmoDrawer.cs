using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Scene visualization for holders: an index label and a dashed line to the track each holder
    /// feeds (linkedTrack), drawn red when the link is missing/invalid so routing gaps are obvious.
    /// </summary>
    public static class MapHolderGizmoDrawer
    {
        private static readonly Color LabelColor = new(0.7f, 1f, 0.7f);
        private static readonly Color LinkColor = new(0.4f, 1f, 0.6f);
        private static readonly Color InvalidColor = new(1f, 0.35f, 0.35f);

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawHolderGizmos(MapAuthoringContext context, GizmoType gizmoType)
        {
            var holders = context.Holders;
            if (holders == null) return;

            for (int i = 0; i < holders.Count; i++)
            {
                var entry = holders[i];
                if (entry?.view == null) continue;

                Vector3 pos = entry.view.transform.position;
                bool valid = entry.linkedTrack >= 0 && entry.linkedTrack < context.PathCount;

                DrawLabel(i, entry.isContinue, pos, valid);

                if (valid)
                {
                    DrawLink(pos, context.Paths[entry.linkedTrack]);
                }
                else
                {
                    DrawInvalidMarker(pos);
                }
            }
        }

        private static void DrawLabel(int index, bool isContinue, Vector3 pos, bool valid)
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = valid ? LabelColor : InvalidColor },
                fontSize = 12,
            };
            string suffix = isContinue ? " (continue)" : string.Empty;
            Handles.Label(pos + Vector3.up * 0.5f, $"H{index}{suffix}", style);
        }

        private static void DrawLink(Vector3 holderPos, PathTrack track)
        {
            if (track == null || track.SplineComputer == null) return;

            SplineSample sample = track.SplineComputer.Project(holderPos);
            Handles.color = LinkColor;
            Handles.DrawDottedLine(holderPos, sample.position, 3f);
            Handles.DrawWireDisc(sample.position, Vector3.forward, 0.12f);
        }

        private static void DrawInvalidMarker(Vector3 pos)
        {
            Handles.color = InvalidColor;
            float s = 0.18f;
            Handles.DrawLine(pos + new Vector3(-s, -s, 0), pos + new Vector3(s, s, 0));
            Handles.DrawLine(pos + new Vector3(-s, s, 0), pos + new Vector3(s, -s, 0));
        }
    }
}
