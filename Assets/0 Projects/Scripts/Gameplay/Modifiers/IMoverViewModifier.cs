using BallSort.Common.Pooling;

namespace BallSort.Gameplay
{
    public interface IMoverViewModifier
    {
        void Bind(MoverView view, Mover model, ISpawner spawner);
        void Unbind();
    }
}
