using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MNV
{
    [PopupPath("UI/Popups/MoreLives")]
    public class MoreLivesPopup : PopupBase
    {
        [SerializeField] private Button btnGetMore;
        [SerializeField] private Button btnReFill;

        private void Start()
        {
            btnGetMore.onClick.AddListener(() => UserData.AddLife(1));
            btnReFill.onClick.AddListener(() => UserData.AddLife(5));
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.S))
            {
                UserData.UseLife();
            }
#endif
        }
    }

}