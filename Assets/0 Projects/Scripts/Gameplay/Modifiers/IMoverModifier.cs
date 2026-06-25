namespace BallSort.Gameplay
{
    public interface IMoverModifier
    {
        void Initialize(Mover mover);
        
        // Hooks to alter dynamic properties
        bool ModifyCanClick(bool currentCanClick);
        int ModifyColorId(int currentColorId);
        bool ModifyCanShuffle(bool canShuffle);
        
        void Dispose();
    }
}
