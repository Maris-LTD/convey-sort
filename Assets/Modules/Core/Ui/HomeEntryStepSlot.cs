using System.Collections;
using Electron.Eject;
using UnityEngine;

namespace Games.Core.Ui
{
    public class HomeEntryStepSlot : HomeEntryStepComponent
    {
        [SerializeField] private string slotId;

        [Inject] private readonly IModuleUiRegistry _registry;

        private IHomeEntryStep _running;

        public override IEnumerator Run()
        {
            IHomeEntryStep step = _registry?.FindHomeEntryStep(slotId);
            if (step == null)
                yield break;

            _running = step;
            yield return step.Run();
            _running = null;
        }

        public override void Abort()
        {
            _running?.Abort();
            _running = null;
        }
    }
}
