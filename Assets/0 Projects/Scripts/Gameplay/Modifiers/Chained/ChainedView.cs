using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{

    public class ChainedView : MonoBehaviour
    {
        [Tooltip("Prefab một đoạn lò xo. Trục chiều dài là Z cục bộ, giống LongMover.")]
        [SerializeField] private ChainedLinkView springPrefab;

        [Tooltip("Node chứa các lò xo sinh ra. Để trống thì dùng chính transform này.")]
        [SerializeField] private Transform springRoot;

        [Tooltip("Độ lệch dùng chung cho mọi lò xo (đẩy về phía camera / hạ xuống cho khớp thân ball).")]
        [SerializeField] private Vector3 springOffset = Vector3.zero;

        private class Spring
        {
            public ChainedLinkView view;
            public Transform a;
            public Transform b;
        }

        private readonly List<List<Spring>> _rowSprings = new();  // theo mắt xích (ngang)
        private readonly List<List<Spring>> _linkSprings = new(); // theo link (dọc)
        private readonly List<ChainedLinkView> _spawned = new();


        private Transform _layerSource;
        private int _layer = -1;

        public void Bind(IReadOnlyList<IReadOnlyList<MoverView>> segments)
        {
            Clear();
            if (segments == null || segments.Count < 2 || springPrefab == null) return;

            for (int s = 0; s < segments.Count; s++)
            {
                var row = new List<Spring>();
                var segment = segments[s];

                if (segment != null)
                {
                    for (int c = 0; c + 1 < segment.Count; c++)
                    {
                        var spring = Create(segment[c], segment[c + 1]);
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

                if (upper != null && lower != null)
                {
                    int columns = Mathf.Min(upper.Count, lower.Count);
                    for (int c = 0; c < columns; c++)
                    {
                        var spring = Create(upper[c], lower[c]);
                        if (spring != null) link.Add(spring);
                    }
                }
                _linkSprings.Add(link);
            }

            _layerSource = FindLayerSource(segments);
            _layer = -1;

            UpdateSprings();
            SyncLayer();
        }

        /// <summary>Mắt xích mất ball: gỡ các lò xo ngang trong hàng đó.</summary>
        public void SetSegmentBroken(int order)
        {
            if (order < 0 || order >= _rowSprings.Count) return;
            Break(_rowSprings[order]);
        }

        /// <summary>Link đứt: gỡ các lò xo dọc giữa hai hàng.</summary>
        public void SetLinkBroken(int linkIndex)
        {
            if (linkIndex < 0 || linkIndex >= _linkSprings.Count) return;
            Break(_linkSprings[linkIndex]);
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
        }

        private static void ApplyLayer(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++) ApplyLayer(root.GetChild(i), layer);
        }

        private static void Break(List<Spring> springs)
        {
            for (int i = 0; i < springs.Count; i++) springs[i].view?.PlayBreak();
        }

        private Spring Create(MoverView a, MoverView b)
        {
            if (a == null || b == null) return null;

            var view = Instantiate(springPrefab, springRoot != null ? springRoot : transform);
            view.ResetState();
            _spawned.Add(view);

            return new Spring { view = view, a = a.transform, b = b.transform };
        }

        private void LateUpdate()
        {
            UpdateSprings();
            SyncLayer();
        }

        private void UpdateSprings()
        {
            Place(_rowSprings);
            Place(_linkSprings);
        }

        private void Place(List<List<Spring>> groups)
        {
            for (int g = 0; g < groups.Count; g++)
            {
                var springs = groups[g];
                for (int i = 0; i < springs.Count; i++)
                {
                    var spring = springs[i];
                    if (spring.view == null || !spring.view.gameObject.activeSelf) continue;
                    if (spring.a == null || spring.b == null) continue;

                    spring.view.Place(spring.a.position, spring.b.position, springOffset);
                }
            }
        }
    }
}
