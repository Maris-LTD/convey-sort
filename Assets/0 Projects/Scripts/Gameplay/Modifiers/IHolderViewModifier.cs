using VcGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public interface IHolderViewModifier
    {
        void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner);
        void Unbind();
    }
}
