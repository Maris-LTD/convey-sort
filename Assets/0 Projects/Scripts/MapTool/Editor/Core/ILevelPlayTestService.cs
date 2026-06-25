namespace BallSort.MapTool.Editor
{
    /// <summary>Launches the authored map in the real Play scene via TestSession (DIP for the window).</summary>
    public interface ILevelPlayTestService
    {
        /// <summary>Builds the level, hands it to TestSession, opens the Play scene and enters play mode.</summary>
        bool Play(MapAuthoringContext context);
    }
}
