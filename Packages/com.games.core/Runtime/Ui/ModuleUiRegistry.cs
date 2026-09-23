using UnityEngine;

namespace Games.Core.Ui
{
    public class ModuleUiRegistry : IModuleUiRegistry
    {
        public GameObject Mount(string slotId, GameObject prefab)
        {
            if (prefab == null || string.IsNullOrEmpty(slotId))
                return null;

            UiSlot slot = FindSlot(slotId);
            return slot != null ? Object.Instantiate(prefab, slot.transform, false) : null;
        }

        private static UiSlot FindSlot(string slotId)
        {
            UiSlot[] slots = Object.FindObjectsByType<UiSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].SlotId == slotId)
                    return slots[i];
            }

            return null;
        }
    }
}
