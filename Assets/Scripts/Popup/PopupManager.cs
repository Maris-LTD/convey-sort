using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MNV
{
    public class PopupManager : MonoBehaviour
    {
        public static PopupManager Instance { get; private set; }

        [SerializeField] private Transform popupRoot;

        private readonly Dictionary<Type, PopupBase> popupCache = new();
        private readonly Dictionary<Type, GameObject> prefabCache = new();

        private readonly Stack<PopupBase> popupStack = new();

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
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