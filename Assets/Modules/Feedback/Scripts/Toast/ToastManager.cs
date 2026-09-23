using System.Collections.Generic;
using Games.Core.Singletons;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class ToastManager : MonoSingleton<ToastManager>
    {
        [SerializeField] private ToastItem toastPrefab;
        [SerializeField] private Transform toastRoot;

        [SerializeField] private int preloadCount = 5;

        private readonly Queue<ToastItem> _pool = new();
        private readonly List<ToastItem> _active = new();

        protected override void Awake()
        {
            base.Awake();
            for (int i = 0; i < preloadCount; i++)
            {
                CreatePoolItem();
            }
        }

        private void CreatePoolItem()
        {
            _pool.Enqueue(NewToast());
        }

        private ToastItem NewToast()
        {
            ToastItem item = Instantiate(toastPrefab, toastRoot);

            item.gameObject.SetActive(false);

            return item;
        }

        public void Show(string message, float duration = 2f)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            DismissActiveToasts();

            ToastItem toast = GetToast();

            toast.transform.SetAsLastSibling();

            toast.gameObject.SetActive(true);

            _active.Add(toast);

            toast.Show(message, duration, ReleaseToast);
        }

        private ToastItem GetToast()
        {
            while (_pool.Count > 0)
            {
                ToastItem item = _pool.Dequeue();

                if (item != null && !item.IsBusy)
                    return item;
            }

            return NewToast();
        }

        private void DismissActiveToasts()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                ToastItem toast = _active[i];

                _active.RemoveAt(i);

                if (toast != null)
                    toast.DismissImmediately();
            }
        }

        private void ReleaseToast(ToastItem toast)
        {
            if (toast == null)
                return;

            _active.Remove(toast);

            toast.ResetItem();

            _pool.Enqueue(toast);
        }

        private readonly string[] _testMessages =
    {
    "Not enough gold",
    "Quest Complete",
    "Level Up",
    "Energy Full",
    "Connection Lost",
    "+100 Gold",
    "+1 Key",
    "Reward Claimed"
};

        private void Update()
        {
#if UNITY_EDITOR
            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.cKey.wasPressedThisFrame)
            {
                string message = _testMessages[Random.Range(0, _testMessages.Length)];

                ToastManager.Instance.Show(message);
            }
#endif
        }
    }

}
