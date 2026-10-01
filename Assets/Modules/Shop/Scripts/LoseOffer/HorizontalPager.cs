using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Games.Modules.Shop
{
    public class HorizontalPager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private float snapDuration = 0.3f;
        [SerializeField] private float swipeThreshold = 0.2f;
        [SerializeField] private Ease snapEase = Ease.OutCubic;

        public event Action<int> OnPageChanged;

        public int CurrentPage { get; private set; }
        public int PageCount => _pageTargets.Count;

        private readonly List<float> _pageTargets = new();
        private float _canvasScale = 1f;
        private float _dragStartX;
        private Tween _snapTween;

        private void Awake()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
                _canvasScale = canvas.scaleFactor;
        }

        // Tính target content.x cho từng page dựa trên tâm thực tế của pack sau khi layout
        // (đã tính spacing + width của HorizontalLayoutGroup), thay vì giả định mỗi page = viewport width.
        public void Setup(IReadOnlyList<RectTransform> pages)
        {
            _snapTween?.Kill();
            _pageTargets.Clear();

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            float viewportCenter = viewport.rect.center.x;
            float baseX = content.anchoredPosition.x;

            for (int i = 0; i < pages.Count; i++)
            {
                Vector3 worldCenter = pages[i].TransformPoint(pages[i].rect.center);
                float localX = viewport.InverseTransformPoint(worldCenter).x;
                float offset = localX - baseX;
                _pageTargets.Add(viewportCenter - offset);
            }

            GoToPage(0, false);
        }

        public void GoToPage(int index, bool animate = true)
        {
            if (_pageTargets.Count == 0)
                return;

            index = Mathf.Clamp(index, 0, _pageTargets.Count - 1);
            CurrentPage = index;

            float targetX = _pageTargets[index];
            _snapTween?.Kill();

            if (animate)
                _snapTween = content.DOAnchorPosX(targetX, snapDuration).SetEase(snapEase);
            else
                content.anchoredPosition = new Vector2(targetX, content.anchoredPosition.y);

            OnPageChanged?.Invoke(index);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _snapTween?.Kill();
            _dragStartX = content.anchoredPosition.x;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_pageTargets.Count == 0)
                return;

            var pos = content.anchoredPosition;
            pos.x = Mathf.Clamp(
                pos.x + eventData.delta.x / _canvasScale,
                _pageTargets[_pageTargets.Count - 1],
                _pageTargets[0]);
            content.anchoredPosition = pos;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_pageTargets.Count == 0)
                return;

            float dragged = content.anchoredPosition.x - _dragStartX;
            float span = PageSpan();

            int target = CurrentPage;
            if (span > 0f && Mathf.Abs(dragged) > span * swipeThreshold)
                target += dragged < 0 ? 1 : -1;

            GoToPage(target);
        }

        private float PageSpan()
        {
            if (_pageTargets.Count < 2)
                return viewport.rect.width;

            return Mathf.Abs(_pageTargets[1] - _pageTargets[0]);
        }
    }
}
