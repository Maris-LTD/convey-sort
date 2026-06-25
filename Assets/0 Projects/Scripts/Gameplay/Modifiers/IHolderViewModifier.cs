using BallSort.Common.Pooling;

namespace BallSort.Gameplay
{
    public interface IHolderViewModifier
    {
        void Bind(HolderView view, IHolderModifier ownedModifier);
        void Unbind();
    }
}
