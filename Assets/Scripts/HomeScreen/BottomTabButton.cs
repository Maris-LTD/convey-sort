using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class BottomTabButton : MonoBehaviour
    {
        [SerializeField]
        private PageType pageType;

        Button btn;

        void Awake()
        {
            btn = GetComponent<Button>();

            btn.onClick.AddListener(OnClick);
        }

        void OnClick()
        {
            PageManager.Instance.Open(pageType);
        }
    }
}