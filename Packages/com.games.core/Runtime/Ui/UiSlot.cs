using UnityEngine;

namespace Games.Core.Ui
{
    public class UiSlot : MonoBehaviour
    {
        [SerializeField] private string slotId;

        public string SlotId => slotId;
    }
}
