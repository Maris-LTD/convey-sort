using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace VcGame.Gameplay
{
    public class FrozenView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer frozenSprite;
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private Transform mainPivot;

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
            LayoutCoverage(FrozenManager.Instance != null ? FrozenManager.Instance.transform : null);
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

        private void LayoutCoverage(Transform parentOverride)
        {
            if (_moverViews == null || _moverViews.Count == 0) return;

            var firstMoverView = _moverViews[0];
            if (firstMoverView == null) return;

            var holderView = firstMoverView.GetComponentInParent<HolderView>();
            if (holderView == null) return;

            if (parentOverride != null) transform.SetParent(parentOverride);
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

            Vector3 worldCenter = (minWorldPos + maxWorldPos) / 2f;
            transform.position = worldCenter;

            Vector3 minLocalPos = holderView.transform.InverseTransformPoint(minWorldPos);
            Vector3 maxLocalPos = holderView.transform.InverseTransformPoint(maxWorldPos);
            Vector3 sizeLocal = maxLocalPos - minLocalPos;
            float maxDiff = Mathf.Max(sizeLocal.x, Mathf.Max(sizeLocal.y, sizeLocal.z));

            if (mainPivot != null)
            {
                // Width/Length of one frozen mover block. Let's make it 1.0f by default.
                float unitLength = 1.0f;
                if (maxDiff > 0.01f)
                {
                    if (Mathf.Approximately(maxDiff, sizeLocal.x))
                    {
                        mainPivot.localScale = new Vector3(sizeLocal.x + unitLength, 1f, 1f);
                    }
                    else if (Mathf.Approximately(maxDiff, sizeLocal.y))
                    {
                        mainPivot.localScale = new Vector3(1f, sizeLocal.y + unitLength, 1f);
                    }
                    else
                    {
                        mainPivot.localScale = new Vector3(1f, 1f, sizeLocal.z + unitLength);
                    }
                }
                else
                {
                    mainPivot.localScale = Vector3.one;
                }
            }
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