using VcGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public interface IMoverViewModifier
    {
        void Bind(MoverView view, Mover model, ISpawner spawner);
        void Unbind();
    }
}
