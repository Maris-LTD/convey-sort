using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Editor-side management of the map's single light marker. Windows depend on this abstraction (DIP).
    /// </summary>
    public interface ILightAuthoringService
    {
        /// <summary>Spawns the light if none exists (otherwise selects the existing one) and returns it.</summary>
        LightView SpawnOrSelect(MapAuthoringContext context);

        void Remove(MapAuthoringContext context);

        /// <summary>Updates the light's child text to the "0/number" preview from the current light number.</summary>
        void RefreshLabel(MapAuthoringContext context);
    }
}
