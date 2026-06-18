using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace VcGame.Gameplay
{
    public class FrozenView : MonoBehaviour
    {
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private GameObject iceVfxPrefab;

        public GameObject IceVfxPrefab => iceVfxPrefab;

        private readonly List<MoverView> _moverViews = new();
        private FrozenGroup _group;

        public void Bind(FrozenGroup group)
        {
            _group = group;

            if (_group != null)
            {
                _group.OnFrozenRemainingUpdate += HandleRemainingUpdate;
            }

            UpdateCurrentRemaining();
        }

        public void AddFrozenMover(MoverView view)
        {
            if (view == null) return;
            if (!_moverViews.Contains(view))
            {
                _moverViews.Add(view);
                UpdateView();
            }
        }

        public void UpdateView()
        {
            if (_moverViews == null || _moverViews.Count == 0) return;

            var firstMoverView = _moverViews[0];
            if (firstMoverView == null) return;

            var holderView = firstMoverView.GetComponentInParent<HolderView>();
            if (holderView == null) return;

            // Parent to the FrozenManager singleton
            transform.SetParent(FrozenManager.Instance.transform);
            transform.rotation = holderView.transform.rotation;

            Vector3 minWorldPos = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 maxWorldPos = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            int validCount = 0;
            foreach (var mv in _moverViews)
            {
                if (mv == null) continue;
                Vector3 worldPos = mv.transform.position;
                minWorldPos = Vector3.Min(minWorldPos, worldPos);
                maxWorldPos = Vector3.Max(maxWorldPos, worldPos);
                validCount++;
            }

            if (validCount == 0) return;

            transform.position = (minWorldPos + maxWorldPos) / 2f;
        }

        private void UpdateCurrentRemaining()
        {
            if (_group != null && remainingText != null)
            {
                remainingText.text = _group.remaining.ToString();
            }
        }

        private void HandleRemainingUpdate(int remaining)
        {
            UpdateCurrentRemaining();
        }

        private void OnDestroy()
        {
            if (_group != null)
            {
                _group.OnFrozenRemainingUpdate -= HandleRemainingUpdate;
            }
        }
    }
}