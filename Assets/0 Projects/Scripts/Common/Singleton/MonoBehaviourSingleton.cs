using UnityEngine;

namespace VCGame.Common.Singleton
{
    /// <summary>
    /// Generic Singleton kế thừa từ MonoBehaviour.
    /// Tự động tìm kiếm instance trong Scene hoặc tạo mới nếu chưa tồn tại.
    /// </summary>
    /// <typeparam name="T">Lớp kế thừa MonoBehaviour.</typeparam>
    public abstract class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static bool _applicationIsQuitting = false;

        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    Debug.LogWarning($"[MonoBehaviourSingleton] Instance '{typeof(T)}' đã bị hủy khi thoát game. Trả về null.");
                    return null;
                }

                if (_instance == null)
                {
                    // Tìm kiếm instance đã có sẵn trong scene
                    _instance = FindObjectOfType<T>();

                    // Nếu chưa có, tiến hành tạo mới GameObject chứa component này
                    if (_instance == null)
                    {
                        GameObject singletonObject = new GameObject();
                        _instance = singletonObject.AddComponent<T>();
                        singletonObject.name = $"{typeof(T).Name} (Singleton)";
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
            }
            else if (_instance != this)
            {
                Debug.LogWarning($"[MonoBehaviourSingleton] Phát hiện nhiều hơn một instance của '{typeof(T)}' trên GameObject '{gameObject.name}'. Đang tự hủy bản trùng lặp này.");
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
