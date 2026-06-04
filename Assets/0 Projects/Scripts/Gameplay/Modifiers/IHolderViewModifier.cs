namespace VcGame.Gameplay.Modifiers
{
    public interface IHolderViewModifier
    {
        void Bind(HolderView view, Holder holder);
        void Unbind();
    }
}
