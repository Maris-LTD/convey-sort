using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class HoldOnResource
    {
        public string resourceId;
        public RectTransform resourceRect;
        public TMPro.TextMeshProUGUI quantityText;
    }

    public class HoldOnController : MonoBehaviour
    {
        [SerializeField] private List<HoldOnResource> resources = new();

        private readonly List<HoldOnResource> _activeResources = new();
        private int _currentResourceIndex;

        public void Init(List<string> resourceIds, Dictionary<string, int> quantities)
        {
            _activeResources.Clear();
            _currentResourceIndex = 0;

            foreach (var r in resources)
            {
                bool isActive = resourceIds.Contains(r.resourceId);
                r.resourceRect.gameObject.SetActive(isActive);
                if (isActive)
                {
                    _activeResources.Add(r);
                    if (quantities.TryGetValue(r.resourceId, out int quantity))
                    {
                        if (r.quantityText != null)
                            r.quantityText.text = $"x{quantity}";
                    }
                }
            }
        }

        public bool MoveToNextResource()
        {
            _currentResourceIndex++;
            return _currentResourceIndex < _activeResources.Count;
        }

        public int GetCurrentResourceIndex()
        {
            return _currentResourceIndex;
        }
    }
}