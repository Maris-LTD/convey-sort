using UnityEngine;

namespace Games.Core.Ui
{
    [RequireComponent(typeof(CanvasGroup))]
    public class SlotCompanionGroup : MonoBehaviour
    {
        [SerializeField] private string slotId;

        public string SlotId => slotId;

        public CanvasGroup Group => GetComponent<CanvasGroup>();
    }
}
