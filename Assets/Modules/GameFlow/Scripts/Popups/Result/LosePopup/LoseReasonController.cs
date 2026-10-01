using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class LoseReason
    {
        public string reasonId;
        public string reasonName;
        public RectTransform reasonRect;
    }

    public class LoseReasonController : MonoBehaviour
    {
        [SerializeField] private List<LoseReason> loseReasons = new();

        private readonly List<LoseReason> _activeReasons = new();
        private int _currentReasonIndex;

        public void Init(List<string> reasons)
        {
            _activeReasons.Clear();
            _currentReasonIndex = 0;

            foreach (var r in loseReasons)
            {
                bool isActive = reasons.Contains(r.reasonId);
                r.reasonRect.gameObject.SetActive(isActive);
                if (isActive)
                    _activeReasons.Add(r);
            }
        }

        public string GetCurrentReason()
        {
            if (_currentReasonIndex >= 0 && _currentReasonIndex < _activeReasons.Count)
                return _activeReasons[_currentReasonIndex].reasonId;
            return null;
        }

        public string GetCurrentReasonName()
        {
            if (_currentReasonIndex >= 0 && _currentReasonIndex < _activeReasons.Count)
                return _activeReasons[_currentReasonIndex].reasonName;
            return null;
        }

        public bool MoveToNextReason()
        {
            _currentReasonIndex++;
            return _currentReasonIndex < _activeReasons.Count;
        }

        public int GetActiveReasonsCount()
        {
            return _activeReasons.Count;
        }

        public int GetCurrentReasonIndex()
        {
            return _currentReasonIndex;
        }
    }
}