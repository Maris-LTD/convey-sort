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
    }
}
