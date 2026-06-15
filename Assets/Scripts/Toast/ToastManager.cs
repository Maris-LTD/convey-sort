using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public class ToastManager : Singleton<ToastManager>
    {
        [SerializeField] private ToastItem toastPrefab;
        [SerializeField] private Transform toastRoot;

        [SerializeField] private int preloadCount = 5;
        [SerializeField] private int maxVisibleToast = 5;

        private readonly Queue<ToastItem> _pool = new();
        private readonly List<ToastItem> _active = new();

        // chống spam cùng message
        private readonly Dictionary<string, ToastItem> _showingMessages = new();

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
            ToastItem item = Instantiate(toastPrefab, toastRoot);

            item.gameObject.SetActive(false);

            _pool.Enqueue(item);
        }

        public void Show(string message, float duration = 2f)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            // Toast đang hiện -> cộng stack
            if (_showingMessages.TryGetValue(message, out ToastItem existing))
            {
                existing.IncreaseStack(duration, ReleaseToast);
                return;
            }

            // Giới hạn số toast trên màn hình
            if (_active.Count >= maxVisibleToast)
            {
                ReleaseToast(_active[0]);
            }

            ToastItem toast = GetToast();

            toast.transform.SetAsLastSibling();

            toast.gameObject.SetActive(true);

            _active.Add(toast);

            _showingMessages.Add(message, toast);

            toast.Show(message, duration, ReleaseToast);
        }

        private ToastItem GetToast()
        {
            if (_pool.Count > 0)
                return _pool.Dequeue();

            CreatePoolItem();

            return _pool.Dequeue();
        }

        private void ReleaseToast(ToastItem toast)
        {
            if (toast == null)
                return;

            _active.Remove(toast);

            if (!string.IsNullOrEmpty(toast.Message))
            {
                _showingMessages.Remove(toast.Message);
            }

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