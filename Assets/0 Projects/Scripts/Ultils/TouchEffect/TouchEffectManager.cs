using System;
using System.Collections.Generic;
using MNV;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace BallSort.Utils
{
    /// <summary>
    /// Bung hiệu ứng tại điểm chạm, bất cứ lúc nào chạm vào màn hình.
    /// Tự dựng 1 Canvas Overlay riêng nằm trên toàn bộ UI và KHÔNG có GraphicRaycaster,
    /// nên hiệu ứng không bao giờ ăn tranh touch của nút bên dưới.
    /// Đặt component này ở scene persistent (Loading) như HapticManager.
    /// </summary>
    public class TouchEffectManager : SingletonDontDestroy<TouchEffectManager>
    {
        [Header("Effect")]
        [SerializeField] private TouchEffectView effectPrefab;
        [SerializeField] private int preloadCount = 3;

        [Header("Canvas tự dựng")]
        [SerializeField] private int sortingOrder = 5000;
        [SerializeField] private Vector2 referenceResolution = new Vector2(1080f, 2160f);

        [Header("Input")]
        [SerializeField] private bool playOnMouse = true;
        [SerializeField] private bool multiTouch = true;

        private readonly Queue<TouchEffectView> _free = new();
        private Action<TouchEffectView> _release;
        private RectTransform _root;
        private bool _ready;
        
        public bool IsEnabled { get; set; } = true;

        protected override void Awake()
        {
            base.Awake();

            if (!IsInstance)
                return;

            if (effectPrefab == null)
            {
                Debug.LogWarning("[TouchEffectManager] Chưa gán effectPrefab -> không bung gì cả.", this);
                return;
            }

            _release = Release;
            BuildCanvas();

            for (int i = 0; i < preloadCount; i++)
                _free.Enqueue(CreateInstance());

            _ready = true;
        }

        private void BuildCanvas()
        {
            var go = new GameObject("TouchEffectCanvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = referenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            
            _root = (RectTransform)go.transform;
        }

        private TouchEffectView CreateInstance()
        {
            TouchEffectView view = Instantiate(effectPrefab, _root);

        
            if (view.transform is RectTransform rect)
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);

            view.gameObject.SetActive(false);
            return view;
        }

        private void Update()
        {
            if (!_ready || !IsEnabled)
                return;

            bool spawned = false;

            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                foreach (TouchControl touch in touchscreen.touches)
                {
                    if (!touch.press.wasPressedThisFrame)
                        continue;

                    Spawn(touch.position.ReadValue());
                    spawned = true;

                    if (!multiTouch)
                        break;
                }
            }

           
            if (spawned || !playOnMouse)
                return;

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                Spawn(mouse.position.ReadValue());
        }
        
        public void Spawn(Vector2 screenPosition)
        {
            if (!_ready)
                return;

            TouchEffectView view = _free.Count > 0 ? _free.Dequeue() : CreateInstance();

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _root, screenPosition, null, out Vector2 local))
            {
                _free.Enqueue(view);
                return;
            }

            view.gameObject.SetActive(true);

            if (view.transform is RectTransform rect)
                rect.anchoredPosition = local;
            else
                view.transform.position = screenPosition; 

            view.Play(_release);
        }

        private void Release(TouchEffectView view)
        {
            view.Stop();
            view.gameObject.SetActive(false);
            _free.Enqueue(view);
        }
    }
}