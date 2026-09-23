using UnityEngine;

namespace Games.Core.Economy
{
    public interface IRewardIconProvider
    {
        Sprite GetIcon(ItemType itemType);
    }
}
