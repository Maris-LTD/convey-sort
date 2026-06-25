namespace BallSort.Gameplay
{
    public interface IMoverViewModifier
    {
        void Bind(MoverView view, Mover model);
        void Unbind();
    }
}
