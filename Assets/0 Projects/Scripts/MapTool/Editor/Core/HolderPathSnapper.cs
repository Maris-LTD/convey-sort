using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Pure geometry for placing a holder on its linked track: projects a world point onto the spline and
    /// reports the tangent angle so the holder faces the flow. A flip flag adds 180° to drop the holder on
    /// the opposite side of the path. No UnityEditor/scene state — testable.
    /// </summary>
    public static class HolderPathSnapper
    {
        public readonly struct PathSnap
        {
            public readonly Vector3 Position;
            public readonly float RotationZ;
            public readonly bool Valid;

            public PathSnap(Vector3 position, float rotationZ)
            {
                Position = position;
                RotationZ = rotationZ;
                Valid = true;
            }

            public static PathSnap Invalid => default;
        }

        /// <summary>Snaps the holder onto the nearest point of the spline, facing the tangent (+180° when flipped).</summary>
        public static PathSnap Snap(SplineComputer spline, Vector3 worldPos, bool flip)
        {
            if (spline == null || spline.pointCount < 2) return PathSnap.Invalid;

            SplineSample sample = spline.Project(worldPos);
            Vector3 forward = sample.forward;
            forward.z = 0f;
            if (forward.sqrMagnitude < 1e-8f) return PathSnap.Invalid;

            forward.Normalize();
            Vector3 pos = sample.position;
            pos.z = worldPos.z;

            float rotationZ = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg + (flip ? 180f : 0f);
            return new PathSnap(pos, rotationZ);
        }
    }
}
