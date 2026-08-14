using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    public interface IGlassConveyorAuthoringService
    {
        /// <summary>Spawns a tunnel with its two road handles and registers it on the context.</summary>
        GlassConveyorView Create(MapAuthoringContext context);

        void Delete(MapAuthoringContext context, GlassConveyorView view);

        /// <summary>Snaps both handles onto the road and rebuilds the tunnel mesh between them.</summary>
        void Refit(MapAuthoringContext context, GlassConveyorEntry entry);

        void RefitAll(MapAuthoringContext context);

        /// <summary>Arc distances of a tunnel's handles along the whole path loop. False when unmeasurable.</summary>
        bool TryGetWindow(MapAuthoringContext context, GlassConveyorEntry entry,
            out double startDistance, out double endDistance);
    }
}
