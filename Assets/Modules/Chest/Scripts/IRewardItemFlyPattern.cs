using UnityEngine;

namespace Games.Modules.Chest
{
    public interface IRewardItemFlyPattern
    {
        Vector3[] CalculatePositions(int itemCount, Vector3 originPosition);
    }
}
