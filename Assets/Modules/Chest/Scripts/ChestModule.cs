using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Chest
{
    public class ChestModule : ILiveOpsModule
    {
        private const string BubbleSlot = "gameplay.chest_bubble";
        private const string BubbleManagerPath = "Chest/ChestBubbleManager";

        [Inject] private readonly IModuleUiRegistry _ui;

        private GameObject _bubbleManager;

        public void Install()
        {
            _bubbleManager = Resources.Load<GameObject>(BubbleManagerPath);
            _ui.Provide(BubbleSlot, _bubbleManager);
        }

        public void Uninstall()
        {
            _ui?.Withdraw(BubbleSlot, _bubbleManager);
            _bubbleManager = null;
        }
    }
}
