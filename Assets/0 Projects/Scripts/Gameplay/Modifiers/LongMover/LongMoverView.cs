using UnityEngine;

namespace BallSort.Gameplay
{
    // Visual capsule/connector that spans the two balls of a Long pair. It only follows the two
    // ball MoverView transforms (which are moved by the existing holder/spline systems) and never
    // drives them, so no gameplay-movement code needs to change.
    public class LongMoverView : MonoBehaviour
    {
        [SerializeField] private float zOffset;

        private Transform _front;
        private Transform _back;
        private MoverView _frontView;
        private MoverView _backView;
        private LongMoverSeamDetector _seamDetector;

        private LongMoverView _seamHalf;
        private Transform _halfAnchor;
        private bool _halfAnchorIsFront;
        private Vector3 _halfEdge;
        private bool _splitActive;

        // Capsule không phải con của ball nên không tự nhận layer của chúng. Booster Shuffle lúc chọn target
        // kéo riêng layer "InHolder" lên camera top-UI; không bám theo thì capsule chìm dưới lớp mờ và trông
        // như bị ẩn đi. Layer còn đổi khi ball ra Road/vào Park nên phải theo dõi liên tục, không set một lần.
        private int _layer = -1;

        public void Bind(MoverView front, MoverView back, LongMoverSeamDetector seamDetector = null)
        {
            _frontView = front;
            _backView = back;
            _seamDetector = seamDetector;
            _front = front != null ? front.transform : null;
            _back = back != null ? back.transform : null;
            _halfAnchor = null;
            _splitActive = false;
            _layer = -1;
            _seamHalf = null;
            UpdateTransform();
            SyncLayer();
        }

        public void AttachSeamHalf(LongMoverView half)
        {
            _seamHalf = half;
            if (_seamHalf != null) _seamHalf.gameObject.SetActive(false);
        }

        public void BindHalf(Transform anchor, bool anchorIsFront, Vector3 edgePoint)
        {
            _front = null;
            _back = null;
            _frontView = null;
            _backView = null;
            _seamDetector = null;
            _seamHalf = null;
            _halfAnchor = anchor;
            _halfAnchorIsFront = anchorIsFront;
            _halfEdge = edgePoint;
            _splitActive = false;
            _layer = -1;
            UpdateTransform();
            SyncLayer();
        }

        private void LateUpdate()
        {
            UpdateSeamState();
            UpdateTransform();
            SyncLayer();
        }

        private void UpdateSeamState()
        {
            if (_seamDetector == null || _front == null || _back == null || _seamHalf == null) return;

            if (_seamDetector.IsStraddlingSeam(_frontView, _backView))
            {
                if (!_splitActive) EnterSplit();
                return;
            }

            if (_splitActive) ExitSplit();
        }

        private void EnterSplit()
        {
            if (!_seamDetector.TryGetSeamBounds(out Vector3 wrapEntry, out Vector3 wrapExit)) return;

            _splitActive = true;
            _halfAnchor = _front;
            _halfAnchorIsFront = true;
            _halfEdge = wrapEntry;

            _seamHalf.gameObject.SetActive(true);
            _seamHalf.BindHalf(_back, false, wrapExit);
        }

        private void ExitSplit()
        {
            _splitActive = false;
            _halfAnchor = null;
            if (_seamHalf != null) _seamHalf.gameObject.SetActive(false);
        }

        private void SyncLayer()
        {
            var source = _halfAnchor != null ? _halfAnchor : (_front != null ? _front : _back);
            if (source == null) return;

            int layer = source.gameObject.layer;
            if (layer == _layer) return;

            _layer = layer;
            ApplyLayer(transform, layer);
        }

        private static void ApplyLayer(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++) ApplyLayer(root.GetChild(i), layer);
        }

        private void UpdateTransform()
        {
            if (!TryGetEnds(out Vector3 pFront, out Vector3 pBack)) return;

            Vector3 mid = (pFront + pBack) * 0.5f;
            mid.z += zOffset;
            transform.position = mid;

            Vector3 dir = pFront - pBack;
            dir.z = 0f;
            float dist = dir.magnitude;
            if (dist <= 0.0001f) return;

            // Length axis is local Z: aim it along the pair, then stretch Z to the ball-to-ball distance
            // so the capsule always spans exactly from the leader to the follower.
            transform.rotation = Quaternion.LookRotation(dir / dist, Vector3.forward);

            var scale = transform.localScale;
            scale.z = dist + 0.2f;
            transform.localScale = scale;
        }

        private bool TryGetEnds(out Vector3 pFront, out Vector3 pBack)
        {
            pFront = default;
            pBack = default;

            if (_halfAnchor != null)
            {
                Vector3 anchorPos = _halfAnchor.position;
                Vector3 edge = _halfEdge;
                edge.z = anchorPos.z;

                if (_halfAnchorIsFront)
                {
                    pFront = anchorPos;
                    pBack = edge;
                }
                else
                {
                    pBack = anchorPos;
                    pFront = edge;
                }

                return true;
            }

            if (_front == null || _back == null) return false;

            pFront = _front.position;
            pBack = _back.position;
            return true;
        }
    }
}
