using System;
using Electron.Eject;
using Games.Core.Ui;

namespace Games.Modules.BattlePass
{
    [Serializable]
    public class BattlePassKeyHoldOnBehaviour : IHoldOnResourceBehaviour
    {
        [Inject] private readonly BattlePassService _service;

        private int KeysAtRisk => _service?.KeysAtRisk ?? 0;

        public void OnShow()
        {
        }

        public void OnSetup(bool willShow)
        {
        }

        public bool ShouldShow() => KeysAtRisk > 0;

        public string GetQuantityText() => "-" + KeysAtRisk;
    }
}
