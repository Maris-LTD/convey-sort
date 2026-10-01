using Games.Core.Ui;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class HoldOnController : MonoBehaviour
    {
        private readonly List<HoldOnResourceItem> resources = new();
        private readonly List<HoldOnResourceItem> _activeResources = new();
        private int _currentResourceIndex;

        public void Init()
        {
            _activeResources.Clear();
            _currentResourceIndex = 0;
            GetComponentsInChildren(true, resources);

            foreach (var r in resources)
            {
                if (r == null) continue;

                bool isActive = r.Setup();
                if (isActive)
                {
                    _activeResources.Add(r);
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
        
        public void OnShowNextResource()
        {
            if (_currentResourceIndex < 0 || _currentResourceIndex >= _activeResources.Count)
                return;

            _activeResources[_currentResourceIndex].Behaviour.OnShow();
        }
    }
}