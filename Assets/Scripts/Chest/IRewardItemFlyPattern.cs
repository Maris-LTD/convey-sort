using UnityEngine;

namespace MNV
{
    public interface IRewardItemFlyPattern
    {
        Vector3[] CalculatePositions(int itemCount, Vector3 originPosition);
    }
}
