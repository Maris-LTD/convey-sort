using System.Collections.Generic;
using System.Linq;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Dựng lại các PathTrack trong scene từ TrackData. Dùng chung cho load level và copy layout.
    public static class LevelPathRebuilder
    {
        public static int Replace(MapAuthoringContext context, List<TrackData> tracks, string undoName)
        {
            DestroyAll(context);
            return Build(context, tracks, undoName);
        }

        public static void DestroyAll(MapAuthoringContext context)
        {
            if (context == null) return;

            foreach (var path in context.Paths.ToList())
            {
                if (path != null) Undo.DestroyObjectImmediate(path.gameObject);
            }
            context.PruneNullPaths();
        }

        public static int Build(MapAuthoringContext context, List<TrackData> tracks, string undoName)
        {
            if (context == null || tracks == null || context.PathTrackPrefab == null) return 0;

            int built = 0;
            foreach (var track in tracks.OrderBy(t => t.trackId))
            {
                if (track?.nodes == null || track.nodes.Count < 2) continue;

                var go = (GameObject)PrefabUtility.InstantiatePrefab(
                    context.PathTrackPrefab.gameObject, context.Root);
                Undo.RegisterCreatedObjectUndo(go, undoName);

                var path = go.GetComponent<PathTrack>();
                path.Setup(track.nodes, track.isClosed);
                context.RegisterPath(path);
                go.name = $"Path_{context.IndexOf(path)}";
                built++;
            }

            return built;
        }
    }
}
