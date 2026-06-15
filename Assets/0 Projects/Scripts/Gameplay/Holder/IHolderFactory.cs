using VcGame.GameData;

namespace VcGame.Gameplay
{
    public interface IHolderFactory
    {
        Holder CreateHolder(HolderData data, MoverMovementData movementData);
    }
}
