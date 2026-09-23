using Electron.Eject;
using UnityEngine;

namespace Games.Core.Ui
{
    public class HomeEntryStepExport : MonoBehaviour
    {
        [SerializeField] private string slotId;
        [SerializeField] private HomeEntryStepComponent step;

        [Inject] private readonly IModuleUiRegistry _registry;

        private void Awake()
        {
            _registry?.RegisterHomeEntryStep(slotId, step);
        }

        private void OnDestroy()
        {
            _registry?.UnregisterHomeEntryStep(slotId, step);
        }
    }
}
