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

        // Capsule không phải con của ball nên không tự nhận layer của chúng. Booster Shuffle lúc chọn target
        // kéo riêng layer "InHolder" lên camera top-UI; không bám theo thì capsule chìm dưới lớp mờ và trông
        // như bị ẩn đi. Layer còn đổi khi ball ra Road/vào Park nên phải theo dõi liên tục, không set một lần.
        private int _layer = -1;

        public void Bind(MoverView front, MoverView back)
        {
            _front = front != null ? front.transform : null;
            _back = back != null ? back.transform : null;
            _layer = -1;
            UpdateTransform();
            SyncLayer();
        }

        private void LateUpdate()
        {
            UpdateTransform();
            SyncLayer();
        }

        private void SyncLayer()
        {
            var source = _front != null ? _front : _back;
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
            if (_front == null || _back == null) return;

            Vector3 pFront = _front.position;
            Vector3 pBack = _back.position;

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
    }
}
