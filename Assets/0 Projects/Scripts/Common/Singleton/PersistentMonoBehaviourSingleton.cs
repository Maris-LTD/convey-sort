using UnityEngine;

namespace BallSort.Common.Singleton
{
    /// <summary>
    /// Generic Singleton kế thừa từ MonoBehaviour và được giữ lại khi chuyển Scene (DontDestroyOnLoad).
    /// </summary>
    /// <typeparam name="T">Lớp kế thừa MonoBehaviour.</typeparam>
    public abstract class PersistentMonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static bool _applicationIsQuitting = false;

        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    Debug.LogWarning($"[PersistentMonoBehaviourSingleton] Instance '{typeof(T)}' đã bị hủy khi thoát game. Trả về null.");
                    return null;
                }

                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<T>();

                    if (_instance == null)
                    {
                        GameObject singletonObject = new GameObject();
                        _instance = singletonObject.AddComponent<T>();
                        singletonObject.name = $"{typeof(T).Name} (Persistent Singleton)";
                    }
                }

                return _instance;
            }
        }

        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;

                // DontDestroyOnLoad chỉ hoạt động trên root GameObject.
                // Nếu GameObject này có parent, ta đưa nó ra root trước khi áp dụng DontDestroyOnLoad.
                if (transform.parent != null)
                {
                    transform.SetParent(null);
                }

                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Debug.LogWarning($"[PersistentMonoBehaviourSingleton] Phát hiện nhiều hơn một instance của '{typeof(T)}' trên GameObject '{gameObject.name}'. Đang tự hủy bản trùng lặp này.");
                Destroy(gameObject);
            }
        }

        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
