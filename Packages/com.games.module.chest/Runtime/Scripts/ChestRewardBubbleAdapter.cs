using Electron.Eject;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.Chest
{
    public class ChestRewardBubbleAdapter : MonoBehaviour, IChestRewardBubble, IEjectable
    {
        private ChestRewardBubbleManager manager;

        private void Awake()
        {
            manager = GetComponent<ChestRewardBubbleManager>();
        }

        public void Register(IScope scope)
        {
            scope.Register<IChestRewardBubble>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IChestRewardBubble>();
        }

        public void Show(List<RewardData> rewards, RectTransform sourceRect)
        {
            manager.Show(rewards, sourceRect);
        }
    }
}
