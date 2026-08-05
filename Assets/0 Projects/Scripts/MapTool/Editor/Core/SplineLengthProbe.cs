using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BallSort.MapTool.Editor
{
    // Measures the total spline length of a serialized level without opening it in the authoring scene:
    // real PathTrack instances are built off-screen (HideAndDontSave) and measured with the same
    // SplineComputer.CalculateLength() the runtime uses, then destroyed. Any cheaper approximation would
    // disagree with the runtime and make the check meaningless.
    public static class SplineLengthProbe
    {
        public const string DefaultPathTrackPrefab = "Assets/0 Projects/Prefabs/PathTrack.prefab";

        public static float TotalLength(List<TrackData> tracks, PathTrack prefab)
        {
            if (tracks == null || tracks.Count == 0 || prefab == null) return 0f;

            var root = new GameObject("~MapToolLengthProbe") { hideFlags = HideFlags.HideAndDontSave };
            float sum = 0f;

            try
            {
                foreach (var track in tracks)
                {
                    if (track?.nodes == null || track.nodes.Count < 2) continue;

                    var instance = Object.Instantiate(prefab, root.transform);
                    instance.gameObject.hideFlags = HideFlags.HideAndDontSave;
                    instance.Setup(track.nodes, track.isClosed);
                    sum += instance.Length();
                }
            }
            finally
            {
                Object.DestroyImmediate(root);
            }

            return sum;
        }
    }
}
