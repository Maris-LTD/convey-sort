using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MNV
{
    public class PopupManager : SingletonDontDestroy<PopupManager>
    {
        [SerializeField] private Transform popupRoot;
        [SerializeField] private Canvas canvas;

        private readonly Dictionary<Type, PopupBase> popupCache = new();
        private readonly Dictionary<Type, GameObject> prefabCache = new();

        private readonly Stack<PopupBase> popupStack = new();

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

            BallSort.Analytics.GameScreenAnalytics.Screen(type.Name);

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