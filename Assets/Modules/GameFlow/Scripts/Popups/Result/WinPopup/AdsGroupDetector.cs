using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class AdsGroup
    {
        public RectTransform rectTrans;
        public float multiplier;
        public GameObject selected;
    }
    
    public class AdsGroupDetector : MonoBehaviour
    {
        [SerializeField] private Transform pointer;
        [SerializeField] private List<AdsGroup> adsGroups;

        [Header("Movement Settings")]
        [SerializeField] private bool autoMovePointer = true;
        [SerializeField] private float duration = 1f;
        [SerializeField] private Ease easeType = Ease.InOutQuad;

        public event Action<float> OnMultiplierChanged;
        
        private int _currentSelected = -1;
        private bool _isRunning;
        private Tween _pointerTween;
        
        private bool _isHorizontal = true;
        private float _minPos;
        private float _maxPos;

        public void Initialize()
        {
            _currentSelected = -1;
            
            if (adsGroups != null)
            {
                foreach (var adsGroup in adsGroups)
                {
                    if (adsGroup != null && adsGroup.selected != null)
                    {
                        adsGroup.selected.SetActive(false);
                    }
                }
            }
            
            SetupMovementRange();
        }
        
        public void StartRunning()
        {
            Initialize();
            _isRunning = true;
            
            if (autoMovePointer)
            {
                MovePointer();
            }
            
            // Trigger initial detection immediately
            DetectCurrentGroup();
        }

        public void ResetMoving()
        {
            var pointerRect = pointer as RectTransform;
            if (pointerRect == null) return;
            Vector2 pos = pointerRect.anchoredPosition;
            pos.x = _minPos;
            pointerRect.anchoredPosition = pos;
        }

        public float StopRunning()
        {
            _isRunning = false;
            _pointerTween?.Kill();
            return GetCurrentMultiplier();
        }

        public float GetCurrentMultiplier()
        {
            if (adsGroups != null && _currentSelected >= 0 && _currentSelected < adsGroups.Count)
            {
                return adsGroups[_currentSelected].multiplier;
            }
            return 1f;
        }

        private void Update()
        {
            if (!_isRunning) return;
            
            DetectCurrentGroup();
        }

        private void SetupMovementRange()
        {
            if (adsGroups == null || adsGroups.Count == 0) return;
            
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            
            foreach (var group in adsGroups)
            {
                if (group != null && group.rectTrans != null)
                {
                    Vector2 pos = group.rectTrans.anchoredPosition;
                    if (pos.x < minX) minX = pos.x;
                    if (pos.x > maxX) maxX = pos.x;
                    if (pos.y < minY) minY = pos.y;
                    if (pos.y > maxY) maxY = pos.y;
                }
            }
            
            _isHorizontal = Mathf.Abs(maxX - minX) >= Mathf.Abs(maxY - minY);
            if (_isHorizontal)
            {
                _minPos = minX;
                _maxPos = maxX;
            }
            else
            {
                _minPos = minY;
                _maxPos = maxY;
            }

            _minPos -= 80f;
            _maxPos += 80f;
        }

        private void MovePointer()
        {
            if (pointer == null) return;
            RectTransform pointerRect = pointer as RectTransform;
            if (pointerRect == null) return;
            
            _pointerTween?.Kill();
            
            if (_isHorizontal)
            {
                Vector2 pos = pointerRect.anchoredPosition;
                pos.x = _minPos;
                pointerRect.anchoredPosition = pos;
                
                _pointerTween = pointerRect.DOAnchorPosX(_maxPos, duration)
                    .SetEase(easeType)
                    .SetLoops(-1, LoopType.Yoyo);
            }
            else
            {
                Vector2 pos = pointerRect.anchoredPosition;
                pos.y = _minPos;
                pointerRect.anchoredPosition = pos;
                
                _pointerTween = pointerRect.DOAnchorPosY(_maxPos, duration)
                    .SetEase(easeType)
                    .SetLoops(-1, LoopType.Yoyo);
            }
        }

        private void DetectCurrentGroup()
        {
            if (adsGroups == null || adsGroups.Count == 0 || pointer == null) return;
            
            int closestIndex = -1;
            float minDistance = float.MaxValue;
            
            Vector3 pointerPos = pointer.position;
            
            for (int i = 0; i < adsGroups.Count; i++)
            {
                var group = adsGroups[i];
                if (group == null || group.rectTrans == null) continue;
                
                float dist = Vector3.Distance(pointerPos, group.rectTrans.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestIndex = i;
                }
            }
            
            if (closestIndex != -1 && closestIndex != _currentSelected)
            {
                // Deactivate the old one
                if (_currentSelected >= 0 && _currentSelected < adsGroups.Count)
                {
                    var oldGroup = adsGroups[_currentSelected];
                    if (oldGroup != null && oldGroup.selected != null)
                    {
                        oldGroup.selected.SetActive(false);
                    }
                }
                
                _currentSelected = closestIndex;
                
                // Activate the new one
                var currentGroup = adsGroups[_currentSelected];
                if (currentGroup != null && currentGroup.selected != null)
                {
                    currentGroup.selected.SetActive(true);
                }
                
                // Fire the event
                ChangeMultiplier();
            }
        }

        private void ChangeMultiplier()
        {
            if (adsGroups != null && _currentSelected >= 0 && _currentSelected < adsGroups.Count)
            {
                OnMultiplierChanged?.Invoke(adsGroups[_currentSelected].multiplier);
            }
        }

        private void OnDestroy()
        {
            _pointerTween?.Kill();
        }
    }
}