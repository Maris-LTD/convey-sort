using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Games.Modules.GameFlow
{
    public class LevelChainScroller : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private float returnDuration = 0.3f;
        [SerializeField, Range(0f, 1f)] private float dragResistance = 0.5f;
        [SerializeField] private AnimationCurve returnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private float _homeY;
        private bool _hasHome;
        private float _rawOffset;
        private Tween _returnTween;

        public void SetHome(float homeY)
        {
            _homeY = homeY;
            _hasHome = true;
            _rawOffset = 0f;
            _returnTween?.Kill();
            if (content != null)
            {
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, _homeY);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (content == null) return;
            if (!_hasHome)
            {
                _homeY = content.anchoredPosition.y;
                _hasHome = true;
            }

            _returnTween?.Kill();
            _rawOffset = content.anchoredPosition.y - _homeY;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (content == null) return;
            _rawOffset += eventData.delta.y;
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, _homeY + _rawOffset * dragResistance);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (content == null) return;
            _returnTween?.Kill();
            _returnTween = content.DOAnchorPosY(_homeY, returnDuration).SetEase(returnCurve);
        }

        private void OnDisable()
        {
            _returnTween?.Kill();
        }
    }
}
