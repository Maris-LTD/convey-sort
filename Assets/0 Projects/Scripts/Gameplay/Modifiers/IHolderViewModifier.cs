using VCGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public interface IHolderViewModifier
    {
        void Bind(HolderView view, Holder holder, ISpawner spawner);
        void Unbind();
    }
}
