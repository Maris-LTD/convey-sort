using Games.Core.Economy;

namespace BallSort.Gameplay
{
    public static class BoosterItemMap
    {
        public static bool TryGet(ItemType boosterItem, out BoosterType boosterType)
        {
            switch (boosterItem)
            {
                case ItemType.Booster1:
                    boosterType = BoosterType.Undo;
                    return true;
                case ItemType.Booster2:
                    boosterType = BoosterType.Shuffle;
                    return true;
                case ItemType.Booster3:
                    boosterType = BoosterType.AddSlot;
                    return true;
                case ItemType.Booster4:
                    boosterType = BoosterType.RemoveColor;
                    return true;
                default:
                    boosterType = default;
                    return false;
            }
        }
    }
}
