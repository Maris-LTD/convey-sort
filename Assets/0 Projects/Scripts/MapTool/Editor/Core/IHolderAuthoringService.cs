using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Editor-side operations that mutate the set of authoring holders in a scene.
    /// Windows depend on this abstraction (DIP) rather than the concrete service.
    /// </summary>
    public interface IHolderAuthoringService
    {
        /// <summary>Creates a holder (prefab instance), registers a <see cref="HolderEntry"/> and selects it.</summary>
        HolderView CreateHolder(MapAuthoringContext context);

        /// <summary>Removes a holder from the context and destroys its GameObject.</summary>
        void DeleteHolder(MapAuthoringContext context, HolderView holder);

        /// <summary>
        /// Moves the holder onto the nearest point of its linked track and faces it along the tangent
        /// (flipped 180° when <see cref="HolderEntry.flipped"/> is set). No-op without a valid linked track.
        /// </summary>
        void SnapToPath(MapAuthoringContext context, HolderView holder);
    }
}
