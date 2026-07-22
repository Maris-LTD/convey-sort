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

        public void Bind(MoverView front, MoverView back)
        {
            _front = front != null ? front.transform : null;
            _back = back != null ? back.transform : null;
            UpdateTransform();
        }

        private void LateUpdate()
        {
            UpdateTransform();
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
