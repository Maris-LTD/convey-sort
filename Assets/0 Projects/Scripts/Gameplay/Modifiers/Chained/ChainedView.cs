using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{

    public class ChainedView : MonoBehaviour
    {
        [Tooltip("Prefab một đoạn lò xo ngang nối các ball trong cùng một hàng. Trục chiều dài là Z cục bộ.")]
        [SerializeField] private ChainedLinkView springPrefab;

        [Tooltip("Prefab dây dọc riêng nối giữa hai hàng. Để trống thì dùng chung springPrefab.")]
        [SerializeField] private ChainedLinkView verticalLinkPrefab;

        [Tooltip("Node chứa các lò xo sinh ra. Để trống thì dùng chính transform này.")]
        [SerializeField] private Transform springRoot;

        [Tooltip("Độ lệch dùng chung cho mọi lò xo (đẩy về phía camera / hạ xuống cho khớp thân ball).")]
        [SerializeField] private Vector3 springOffset = Vector3.zero;

        private class Spring
        {
            public ChainedLinkView view;
            public Transform a;
            public Transform b;
            public IReadOnlyList<MoverView> segmentA;
            public IReadOnlyList<MoverView> segmentB;
        }

        private readonly List<List<Spring>> _rowSprings = new();  // theo mắt xích (ngang)
        private readonly List<List<Spring>> _linkSprings = new(); // theo link (dọc)
        private readonly List<ChainedLinkView> _spawned = new();


        private Transform _layerSource;
        private int _layer = -1;

        public void Bind(IReadOnlyList<IReadOnlyList<MoverView>> segments)
        {
            Clear();
            if (segments == null || segments.Count < 1 || (springPrefab == null && verticalLinkPrefab == null)) return;

            for (int s = 0; s < segments.Count; s++)
            {
                var row = new List<Spring>();
                var segment = segments[s];

                if (segment != null)
                {
                    for (int c = 0; c + 1 < segment.Count; c++)
                    {
                        var spring = CreateRow(segment[c], segment[c + 1]);
                        if (spring != null) row.Add(spring);
                    }
                }
                _rowSprings.Add(row);
            }

            for (int i = 0; i + 1 < segments.Count; i++)
            {
                var link = new List<Spring>();
                var upper = segments[i];
                var lower = segments[i + 1];

                if (upper != null && lower != null && upper.Count > 0 && lower.Count > 0)
                {
                    var spring = CreateVertical(upper, lower);
                    if (spring != null) link.Add(spring);
                }
                _linkSprings.Add(link);
            }

            _layerSource = FindLayerSource(segments);
            _layer = -1;

            UpdateSprings();
            SyncLayer();
        }

        /// <summary>Mắt xích mất ball: gỡ các lò xo ngang trong hàng đó.</summary>
        public void SetSegmentBroken(int order) => SetSegmentBroken(order, true);

        public void SetSegmentBroken(int order, bool animate)
        {
            if (order < 0 || order >= _rowSprings.Count) return;
            Break(_rowSprings[order], animate);
        }

        /// <summary>Link đứt: gỡ các lò xo dọc giữa hai hàng.</summary>
        public void SetLinkBroken(int linkIndex) => SetLinkBroken(linkIndex, true);

        public void SetLinkBroken(int linkIndex, bool animate)
        {
            if (linkIndex < 0 || linkIndex >= _linkSprings.Count) return;
            Break(_linkSprings[linkIndex], animate);
        }

        public void Clear()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null) Destroy(_spawned[i].gameObject);
            }
            _spawned.Clear();
            _rowSprings.Clear();
            _linkSprings.Clear();
            _layerSource = null;
            _layer = -1;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private static Transform FindLayerSource(IReadOnlyList<IReadOnlyList<MoverView>> segments)
        {
            foreach (var segment in segments)
            {
                if (segment == null) continue;
                for (int i = 0; i < segment.Count; i++)
                {
                    if (segment[i] != null) return segment[i].transform;
                }
            }
            return null;
        }

        private void SyncLayer()
        {
            if (_layerSource == null) return;

            int layer = _layerSource.gameObject.layer;
            if (layer == _layer) return;

            _layer = layer;
            ApplyLayer(transform, layer);
            if (springRoot != null && springRoot != transform && !springRoot.IsChildOf(transform))
            {
                ApplyLayer(springRoot, layer);
            }
        }

        private static void ApplyLayer(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++) ApplyLayer(root.GetChild(i), layer);
        }

        private static void Break(List<Spring> springs, bool animate)
        {
            for (int i = 0; i < springs.Count; i++)
            {
                if (springs[i].view == null) continue;
                if (animate) springs[i].view.PlayBreak();
                else springs[i].view.BreakInstant();
            }
        }

        private Spring CreateRow(MoverView a, MoverView b)
        {
            if (a == null || b == null) return null;
            var prefabToUse = springPrefab != null ? springPrefab : verticalLinkPrefab;
            if (prefabToUse == null) return null;

            var view = Instantiate(prefabToUse, springRoot != null ? springRoot : transform);
            view.ResetState();
            _spawned.Add(view);

            return new Spring { view = view, a = a.transform, b = b.transform };
        }

        private Spring CreateVertical(IReadOnlyList<MoverView> upper, IReadOnlyList<MoverView> lower)
        {
            var prefabToUse = verticalLinkPrefab != null ? verticalLinkPrefab : springPrefab;
            if (prefabToUse == null) return null;

            var view = Instantiate(prefabToUse, springRoot != null ? springRoot : transform);
            view.ResetState();
            _spawned.Add(view);

            return new Spring { view = view, segmentA = upper, segmentB = lower };
        }

        private void LateUpdate()
        {
            UpdateSprings();
            SyncLayer();
        }

        private void UpdateSprings()
        {
            PlaceRowSprings();
            PlaceLinkSprings();
        }

        private void PlaceRowSprings()
        {
            for (int g = 0; g < _rowSprings.Count; g++)
            {
                var springs = _rowSprings[g];
                for (int i = 0; i < springs.Count; i++)
                {
                    var spring = springs[i];
                    if (spring.view == null || !spring.view.gameObject.activeSelf) continue;
                    if (spring.a == null || spring.b == null) continue;

                    spring.view.Place(spring.a.position, spring.b.position, springOffset);
                }
            }
        }

        private void PlaceLinkSprings()
        {
            for (int g = 0; g < _linkSprings.Count; g++)
            {
                var springs = _linkSprings[g];
                for (int i = 0; i < springs.Count; i++)
                {
                    var spring = springs[i];
                    if (spring.view == null || !spring.view.gameObject.activeSelf) continue;
                    if (spring.segmentA == null || spring.segmentB == null) continue;

                    Vector3 posA = GetSegmentCenter(spring.segmentA);
                    Vector3 posB = GetSegmentCenter(spring.segmentB);
                    if (posA == Vector3.zero && posB == Vector3.zero) continue;

                    spring.view.Place(posA, posB, springOffset);
                }
            }
        }

        private static Vector3 GetSegmentCenter(IReadOnlyList<MoverView> segment)
        {
            if (segment == null || segment.Count == 0) return Vector3.zero;

            Vector3 sum = Vector3.zero;
            int count = 0;
            for (int i = 0; i < segment.Count; i++)
            {
                if (segment[i] != null)
                {
                    sum += segment[i].transform.position;
                    count++;
                }
            }
            return count > 0 ? sum / count : Vector3.zero;
        }
    }
}
