using System;
using UnityEngine;

namespace MNV
{
    public class SingletonDontDestroy<T> : MonoBehaviour where T : MonoBehaviour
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
                        Debug.Log($"Make {newGo.name} ({typeof(T)}) dont destroy by Instance called!", newGo);
                    }
                }
                return _instance;
            }
        }

        /*public static bool IsNull
        {
            get
            {
                if (_instance == null)
                    _instance = FindObjectOfType<T>(true);
                return _instance == null;
            }
        }*/
        public static bool IsNull => _instance == null;

        protected bool IsInstance => _instance == this;

        protected virtual bool OverrideOldInstance => false;

        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
            }
            else if (_instance != this)
            {
                if (!OverrideOldInstance)
                {
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    Destroy(_instance.gameObject);
                    _instance = this as T;
                }
            }

            if (_instance == this)
            {
                var go = gameObject;
                Debug.Log($"Make {go.name} ({typeof(T)}) dont destroy!", go);
                transform.SetParent(null);
                DontDestroyOnLoad(go);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
                Debug.Log($"Destroy old singleton dont destroy instance : {name}!");
            }
            else
            {
                if (!OverrideOldInstance)
                    Debug.Log($"Destroy duplicated singleton dont destroy: {name}!");
            }
        }
    }
}
