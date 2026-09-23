using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [RequireComponent(typeof(RectTransform))]
    public class AutoFitScreen : MonoBehaviour
    {
        [SerializeField] private Image image;

        private RectTransform _rectTransform;
        private RectTransform _canvasRect;

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
            if (image == null) image = GetComponent<Image>();
        }

        private void Start()
        {
            Fit();
        }

        public void Fit()
        {
            if (image == null || image.sprite == null) return;
            if (!TryGetCanvasSize(out var canvasW, out var canvasH)) return;

            Rect spriteRect = image.sprite.rect;
            float spriteAspect = spriteRect.width / spriteRect.height;
            float screenAspect = canvasW / canvasH;

            float width, height;
            if (screenAspect > spriteAspect)
            {
                width = canvasW;
                height = width / spriteAspect;
            }
            else
            {
                height = canvasH;
                width = height * spriteAspect;
            }

            _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            _rectTransform.pivot = new Vector2(0.5f, 0.5f);
            _rectTransform.anchoredPosition = Vector2.zero;
            _rectTransform.sizeDelta = new Vector2(width, height);
        }

        private bool TryGetCanvasSize(out float width, out float height)
        {
            width = height = 0f;
            if (_canvasRect == null)
            {
                Canvas canvas = GetComponentInParent<Canvas>();
                if (canvas == null) return false;
                _canvasRect = (RectTransform)canvas.rootCanvas.transform;
            }

            Rect rect = _canvasRect.rect;
            width = rect.width;
            height = rect.height;
            return width > 0f && height > 0f;
        }
    }
}
