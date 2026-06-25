namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Map-wide spatial normalization. Windows depend on this abstraction (DIP).
    /// </summary>
    public interface IMapNormalizeService
    {
        /// <summary>
        /// Moves the map root to the X/Y origin and shifts all content so the bounding center of the
        /// authored paths + holders sits at (0,0). Returns false when there is nothing to normalize.
        /// </summary>
        bool CenterAtOrigin(MapAuthoringContext context);
    }
}
