namespace BallSort.Gameplay
{
    public interface IBoosterInventory
    {
        bool IsUnlocked(BoosterType type);
        int GetQuantity(BoosterType type);
        int GetDisplayQuantity(BoosterType type);
        int GetUnlockLevel(BoosterType type);
        void InitialBoosterData();
    }
}