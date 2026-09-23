using System.Collections.Generic;
using Electron.Eject;
using UnityEngine;

namespace Games.Core.Ui
{
    public class UiSlot : MonoBehaviour
    {
        [SerializeField] private string slotId;
        [SerializeField] private int siblingIndex = -1;

        [Inject] private readonly IModuleUiRegistry _registry;

        private readonly Dictionary<GameObject, GameObject> _mounted = new();

        public string SlotId => slotId;
        public bool IsFilled { get; private set; }

        private void Awake()
        {
            IsFilled = true;
            _registry?.Fill(this);
        }

        public GameObject Mount(GameObject prefab)
        {
            if (prefab == null)
                return null;

            if (_mounted.TryGetValue(prefab, out GameObject existing) && existing != null)
                return existing;

            GameObject instance = Instantiate(prefab, transform, false);
            instance.name = prefab.name;
            if (siblingIndex >= 0)
                instance.transform.SetSiblingIndex(siblingIndex);
            _mounted[prefab] = instance;
            return instance;
        }

        public void Unmount(GameObject prefab)
        {
            if (prefab == null || !_mounted.TryGetValue(prefab, out GameObject instance))
                return;

            _mounted.Remove(prefab);
            if (instance != null)
                Destroy(instance);
        }
    }
}
