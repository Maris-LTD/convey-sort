using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [RequireComponent(typeof(RectTransform))]
    public class BattlePassSlicedFill : MonoBehaviour
    {
        [SerializeField] private bool fillFromTop = true;

        private RectTransform _rect;
        private Graphic _graphic;
        private float _fullHeight;
        private float _fixedEdgeY;
        private bool _cached;

        public void SetFill(float amount)
        {
            Cache();
            float height = _fullHeight * Mathf.Clamp01(amount);
            _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            _rect.anchoredPosition = new Vector2(_rect.anchoredPosition.x, _fixedEdgeY - EdgeOffset(height));

            if (_graphic != null)
                _graphic.enabled = height > 0f;
        }

        private void Cache()
        {
            if (_cached)
                return;

            _cached = true;
            _rect = (RectTransform)transform;
            _graphic = GetComponent<Graphic>();
            _fullHeight = _rect.rect.height;
            _fixedEdgeY = _rect.anchoredPosition.y + EdgeOffset(_fullHeight);
        }

        private float EdgeOffset(float height)
        {
            return fillFromTop ? (1f - _rect.pivot.y) * height : -_rect.pivot.y * height;
        }
    }
}
