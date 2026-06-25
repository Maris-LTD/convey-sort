using BallSort.Gameplay.Board;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Editor-side operations that mutate the set of authoring paths in a scene.
    /// Windows depend on this abstraction (DIP) rather than the concrete service so the UI
    /// stays decoupled from how creation/Undo/selection are actually performed.
    /// </summary>
    public interface IPathAuthoringService
    {
        /// <summary>Creates a new path (prefab instance + default spline), registers and selects it.</summary>
        PathTrack CreatePath(MapAuthoringContext context);

        /// <summary>Removes a path from the context and destroys its GameObject.</summary>
        void DeletePath(MapAuthoringContext context, PathTrack path);

        /// <summary>Shifts a path within the ordered list by <paramref name="delta"/> (e.g. -1 = up).</summary>
        void MovePath(MapAuthoringContext context, PathTrack path, int delta);
    }
}
