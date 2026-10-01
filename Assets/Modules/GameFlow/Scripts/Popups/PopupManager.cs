using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Singletons;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.Modules.GameFlow
{
    public class PopupManager : SingletonDontDestroy<PopupManager>
    {
        [SerializeField] private Transform popupRoot;
        [SerializeField] private Canvas canvas;

        private readonly Dictionary<Type, PopupBase> popupCache = new();
        private readonly Dictionary<Type, GameObject> prefabCache = new();

        private readonly Stack<PopupBase> popupStack = new();

        [Inject] private readonly IUiAnalytics _uiAnalytics;

        protected override void Awake()
        {
            base.Awake();

            if (!IsInstance)
                return;

            SceneManager.sceneLoaded += OnSceneLoaded;
            AssignUICamera();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            AssignUICamera();
        }

        private void AssignUICamera()
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
                if (canvas == null)
                {
                    canvas = GetComponentInChildren<Canvas>(true);
                }
            }

            if (canvas != null)
            {
                GameObject cameraGo = GameObject.FindWithTag("UICamera");
                if (cameraGo != null && cameraGo.TryGetComponent<Camera>(out var uiCamera))
                {
                    canvas.worldCamera = uiCamera;
                }
            }
        }



        public T Show<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (!popupCache.TryGetValue(type, out PopupBase popup))
            {
                popup = CreatePopup(type);
            }

            popup.transform.SetAsLastSibling();

            popup.Show();

            popupStack.Push(popup);

            _uiAnalytics?.Screen(type.Name);

            return popup as T;
        }

        public void Hide<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (!popupCache.TryGetValue(type, out PopupBase popup))
                return;

            popup.Hide();
        }

        public void Hide(PopupBase popup)
        {
            if (popup == null)
                return;

            popup.Hide();
        }

        public bool IsShowing<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (!popupCache.TryGetValue(type, out PopupBase popup))
                return false;

            return popup.IsShowing;
        }

        /// <summary>
        /// Như IsShowing nhưng tính cả lúc popup đang chạy tween đóng.
        /// </summary>
        public bool IsVisible<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (!popupCache.TryGetValue(type, out PopupBase popup))
                return false;

            return popup != null && popup.IsVisible;
        }

        /// <summary>
        /// Có bất kỳ popup nào đang chiếm màn hình (kể cả đang fade-out) hay không.
        /// Dùng trước khi show popup tự động (daily bonus, offer...) để không đè lên
        /// popup đang mở.
        /// </summary>
        public bool IsAnyVisible()
        {
            foreach (var popup in popupCache.Values)
            {
                if (popup != null && popup.IsVisible)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Giống <see cref="IsAnyVisible"/> nhưng bỏ qua chính popup kiểu T.
        /// </summary>
        public bool IsAnyVisibleExcept<T>() where T : PopupBase
        {
            foreach (var pair in popupCache)
            {
                if (pair.Key == typeof(T))
                    continue;

                if (pair.Value != null && pair.Value.IsVisible)
                    return true;
            }

            return false;
        }

        public void CloseTopPopup()
        {
            while (popupStack.Count > 0)
            {
                PopupBase popup = popupStack.Pop();

                if (popup != null && popup.IsShowing)
                {
                    popup.Hide();
                    return;
                }
            }
        }

        // screen_view lúc ĐÓNG popup. Không log thì _lastScreen dính lại popup vừa tắt và mọi
        // ui_click sau đó bị gán sai màn (vd btn_purchase ghi @ purchase_failed_popup).
        //
        // Phải kiểm theo frame chứ KHÔNG hook vào đường đóng: PopupBase.Awake wire nút close thẳng
        // vào Hide() của chính popup, 17 popup override Hide(), và một số (NoMovesPopup) không gọi
        // base.Hide(). Hook ở PopupManager.Hide() chỉ bắt được thiểu số. Peek + đọc bool mỗi frame
        // là đủ rẻ và không lọt đường nào.
        // Theo dõi popup đang ở ĐỈNH; đỉnh đổi = màn đang hiển thị đổi.
        // Không so "đỉnh có còn showing không" được, vì CloseTopPopup() pop TRƯỚC rồi mới Hide —
        // lúc đó đỉnh mới vẫn đang showing và thay đổi sẽ lọt.
        private PopupBase _lastTopPopup;

        private void Update()
        {
            PopupBase top = PeekShowing();
            if (ReferenceEquals(top, _lastTopPopup))
                return;

            _lastTopPopup = top;

            // null = không còn popup nào -> ScreenBack tự quay về màn nền.
            // Lúc MỞ popup thì đỉnh cũng đổi, nhưng Show() đã log rồi nên ScreenBack thấy trùng
            // _lastScreen và bỏ qua — không sinh log kép.
            _uiAnalytics?.ScreenBack(
                top != null ? top.GetType().Name : null);
        }

        // Bỏ các entry đã tắt ở đỉnh rồi trả popup đang thực sự hiển thị (null = hết popup).
        private PopupBase PeekShowing()
        {
            while (popupStack.Count > 0)
            {
                PopupBase top = popupStack.Peek();
                if (top != null && top.IsShowing)
                    return top;

                popupStack.Pop();
            }

            return null;
        }

        public void Preload<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (popupCache.ContainsKey(type))
                return;

            CreatePopup(type);
        }

        /// <summary>
        /// Returns the cached popup instance, creating it if needed, WITHOUT calling Show().
        /// Use this to configure the popup (e.g. call Setup()) before showing it.
        /// </summary>
        public T Get<T>() where T : PopupBase
        {
            Type type = typeof(T);

            if (!popupCache.TryGetValue(type, out PopupBase popup))
            {
                popup = CreatePopup(type);
            }

            return popup as T;
        }

        private PopupBase CreatePopup(Type type)
        {
            GameObject prefab = GetPrefab(type);

            if (prefab == null)
                return null;

            PopupBase popup =
                Instantiate(prefab, popupRoot)
                    .GetComponent<PopupBase>();

            popup.gameObject.SetActive(false);

            popupCache[type] = popup;

            return popup;
        }

        private GameObject GetPrefab(Type type)
        {
            if (prefabCache.TryGetValue(type, out GameObject prefab))
                return prefab;

            string path = PopupUtility.GetPopupPath(type);

            prefab = Resources.Load<GameObject>(path);

            if (prefab == null)
            {
                Debug.LogError(
                    $"Popup prefab not found\n" +
                    $"Type: {type.Name}\n" +
                    $"Path: {path}");

                return null;
            }

            prefabCache[type] = prefab;

            return prefab;
        }
    }
}