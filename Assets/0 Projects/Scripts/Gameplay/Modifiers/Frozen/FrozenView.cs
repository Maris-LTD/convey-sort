using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class FrozenView : MonoBehaviour
    {
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private GameObject iceVfxPrefab;

        public GameObject IceVfxPrefab => iceVfxPrefab;

        private readonly List<MoverView> _moverViews = new();
        private FrozenGroup _group;
        private MoverView _rotationOwner;
        private Transform _rotationSource;

        public void Bind(FrozenGroup group)
        {
            if (_group != null)
            {
                _group.OnFrozenRemainingUpdate -= HandleRemainingUpdate;
            }

            _moverViews.Clear();
            _rotationOwner = null;
            _rotationSource = null;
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
            LayoutCoverage(null);
        }

#if UNITY_EDITOR
        /// <summary>Editor-only: lay one frozen view over a group of mover previews (no FrozenManager/group).</summary>
        public void SetUpPreview(List<MoverView> movers, int remaining)
        {
            _moverViews.Clear();
            if (movers != null) _moverViews.AddRange(movers);
            if (remainingText != null) remainingText.text = remaining.ToString();
            LayoutCoverage(null);
        }
#endif

        // Khung + text không nằm dưới MoverView nên phải tự bám: ball frozen vẫn bị dồn chỗ (compact sau
        // RemoveColor booster) và vị trí được tween, không có event nào để hook một lần. Giống ChainedView.
        private void LateUpdate()
        {
            LayoutCoverage(null);
        }

        private void LayoutCoverage(Transform parentOverride)
        {
            if (_moverViews == null || _moverViews.Count == 0) return;

            var firstMoverView = _moverViews[0];
            if (firstMoverView == null) return;

            if (_rotationSource == null || _rotationOwner != firstMoverView)
            {
                var holderView = firstMoverView.GetComponentInParent<HolderView>();
                if (holderView == null) return;

                _rotationOwner = firstMoverView;
                _rotationSource = holderView.transform;
            }

            if (parentOverride != null) transform.SetParent(parentOverride);
            transform.rotation = _rotationSource.rotation;

            float sumX = 0f;
            float sumY = 0f;
            int validCount = 0;
            foreach (var mv in _moverViews)
            {
                if (mv == null) continue;
                Vector3 worldPos = mv.transform.position;
                sumX += worldPos.x;
                sumY += worldPos.y;
                validCount++;
            }

            if (validCount == 0) return;

            Vector3 pos = transform.position;
            pos.x = sumX / validCount;
            pos.y = sumY / validCount;
            transform.position = pos;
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