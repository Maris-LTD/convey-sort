using DG.Tweening;
using UnityEngine;

namespace Games.Core.Ui
{
    public abstract class PageBase : MonoBehaviour
    {
        protected RectTransform Rect;

        protected virtual void Awake()
        {
            Rect = GetComponent<RectTransform>();
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}