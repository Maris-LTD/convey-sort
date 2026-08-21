using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    public interface IHolderSwapService
    {
        bool Swap(MapAuthoringContext context, HolderView a, HolderView b);
    }
}
