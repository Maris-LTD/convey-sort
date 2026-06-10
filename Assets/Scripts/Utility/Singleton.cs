using UnityEngine;

namespace MNV
{
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<T>(FindObjectsInactive.Include);
                    if (_instance == null)
                    {
                        var newGo = new GameObject(typeof(T).ToString());
                        _instance = newGo.AddComponent<T>();
                        Debug.Log($"Make {newGo.name} ({typeof(T)}) singleton by Instance called!", newGo);
                    }
                }
                return _instance;
            }
        }

        public static bool IsNullUnchecked => _instance == null;

        protected bool IsInstance => _instance == this;

        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
                Debug.Log($"Make {name} ({typeof(T)}) singleton!", gameObject);
            }
            else if (_instance != this)
            {
                Debug.Log($"Destroy duplicated singleton {name} ({typeof(T)})");
                Destroy(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}