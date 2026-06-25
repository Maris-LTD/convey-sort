using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Manages the Scene preview of holder modifiers (spawned from <see cref="Modifiers.ModifierConfig"/>).
    /// Mover-modifier previews are produced by the mover preview pass, so only holders are handled here.
    /// </summary>
    public interface IModifierPreviewService
    {
        void RefreshHolder(MapAuthoringContext context, HolderView holder);

        void RefreshAll(MapAuthoringContext context);
    }
}
