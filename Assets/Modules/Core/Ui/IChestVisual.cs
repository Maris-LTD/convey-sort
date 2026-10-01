using System;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;

namespace Games.Core.Ui
{
    public interface IChestVisual
    {
        void SetupRewards(int rank, params RewardData[] rewards);
        UniTask ClaimAsync(RewardData[] rewards, int rank, Action onGranted = null);
    }
}
