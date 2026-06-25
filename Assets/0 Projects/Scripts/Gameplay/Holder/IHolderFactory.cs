using BallSort.GameData;

namespace BallSort.Gameplay
{
    public interface IHolderFactory
    {
        Holder CreateHolder(HolderData data, MoverMovementData movementData);
    }
}
