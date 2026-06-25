using BallSort.Common.Pooling;

namespace BallSort.Gameplay
{
    public interface IHolderViewModifier
    {
        void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner);
        void Unbind();
    }
}
